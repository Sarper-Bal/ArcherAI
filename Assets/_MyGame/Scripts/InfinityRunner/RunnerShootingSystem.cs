using UnityEngine;
using System.Collections.Generic;
using ArcadeBridge.ArcadeIdleEngine.Data.Variables; 
using IndianOceanAssets.Engine2_5D;                 
using ArcadeBridge.ArcadeIdleEngine.Actors;         

namespace IndianOceanAssets.Engine2_5D.InfinityRunner
{
    public class RunnerShootingSystem : MonoBehaviour
    {
        [Header("🎮 Kontrol Ayarları")]
        [Tooltip("Joystick verisini dinlemek için gerekli kanal.")]
        [SerializeField] private InputChannel _inputChannel;

        [Header("⚔️ Silah Verisi")]
        [Tooltip("Kullanılacak silahın verisi (Menzil, Hız, Pool vb.).")]
        [SerializeField] private WeaponDefinition _equippedWeapon;

        [Header("📏 Koridor Ayarları")]
        [Tooltip("Karakterin tam önünde ne kadar genişlikteki bir alanı (sağ/sol) hedef alacağı.")]
        [SerializeField] private float _corridorWidth = 3f;

        [Header("💎 Kaynak Tüketimi")]
        [Tooltip("Ateş etmek için harcanacak kaynak.")]
        [SerializeField] private IntVariable _ammoResource;
        [SerializeField] private int _costPerShot = 1;

        [Header("🎯 Bağlantılar")]
        [SerializeField] private Transform _firePoint;
        [SerializeField] private LayerMask _enemyLayer;

        // --- OPTİMİZASYON DEĞİŞKENLERİ ---
        private const float SEARCH_INTERVAL = 0.2f; 

        private Rigidbody _rb;
        private Transform _currentTarget;
        private float _nextAttackTime;
        private float _nextSearchTime;
        
        // RAM Dostu Buffer (Garbage Collection önler)
        private readonly Collider[] _hitBuffer = new Collider[20]; 
        
        private float _sqrRange;
        private bool _isInputActive = false; 

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        private void Start()
        {
            if (_equippedWeapon != null)
            {
                InitializePlayerHealth();
                _sqrRange = _equippedWeapon.Range * _equippedWeapon.Range;
            }
            else
            {
                Debug.LogError("❌ HATA: RunnerShootingSystem 'Equipped Weapon' boş!");
            }
        }

        private void OnEnable()
        {
            if (_inputChannel != null)
            {
                _inputChannel.PointerDown += OnInputStart;
                _inputChannel.PointerUp += OnInputStop;
            }
        }

        private void OnDisable()
        {
            if (_inputChannel != null)
            {
                _inputChannel.PointerDown -= OnInputStart;
                _inputChannel.PointerUp -= OnInputStop;
            }
        }

        private void OnInputStart() => _isInputActive = true;
        private void OnInputStop() => _isInputActive = false;

        private void InitializePlayerHealth()
        {
            var health = GetComponent<Health>();
            if (health != null) health.InitializeHealth(_equippedWeapon.PlayerMaxHealth);
        }

        private void Update()
        {
            if (_equippedWeapon == null) return;

            // Oyuncu hareket ediyorsa işlem yapma (Input aktifken dur)
            if (CheckIsInputActive()) 
            {
                _currentTarget = null; 
                return; 
            }

            // Hedef kontrolü ve arama
            if (_currentTarget == null || !_currentTarget.gameObject.activeInHierarchy)
            {
                if (Time.time >= _nextSearchTime)
                {
                    // DEĞİŞİKLİK: Artık sadece önündeki koridoru tarıyor
                    FindClosestEnemyInFront();
                    _nextSearchTime = Time.time + SEARCH_INTERVAL;
                }
            }
            else
            {
                // Mesafe kontrolü
                float distSqr = (transform.position - _currentTarget.position).sqrMagnitude;
                
                if (distSqr > _sqrRange)
                {
                    _currentTarget = null;
                    return;
                }

                // DÖNME DAVRANIŞI: Dokunulmadı, mevcut Slerp devam ediyor.
                RotateTowardsTarget();

                if (Time.time >= _nextAttackTime)
                {
                    TryAttack();
                }
            }
        }

        private bool CheckIsInputActive()
        {
            if (_isInputActive) return true;
            #if UNITY_EDITOR
            if (Input.GetMouseButton(0)) return true;
            #endif
            return false;
        }

        /// <summary>
        /// [TR] Sadece karakterin önündeki dikdörtgen alanı (Koridoru) tarar.
        /// %100 Mobil optimize: OverlapBoxNonAlloc kullanılır.
        /// </summary>
        private void FindClosestEnemyInFront()
        {
            // Kutunun boyutlarını (HalfExtents) hesapla
            // Genişlik = _corridorWidth / 2
            // Yükseklik = 5f (Standart bir yükseklik, düşmanları kaçırmamak için)
            // Uzunluk = Menzil / 2
            Vector3 halfExtents = new Vector3(_corridorWidth / 2f, 5f, _equippedWeapon.Range / 2f);

            // Kutunun merkezini hesapla: Karakterin önünde, menzilin yarısı kadar ilerde
            Vector3 boxCenter = transform.position + transform.forward * (_equippedWeapon.Range / 2f);

            // [PERFORMANS] OverlapBoxNonAlloc: Bellek tahsisi yapmadan sadece kutu içindekileri bulur.
            int hitCount = Physics.OverlapBoxNonAlloc(boxCenter, halfExtents, _hitBuffer, transform.rotation, _enemyLayer);
            
            Transform closestEnemy = null;
            float closestDistanceSqr = Mathf.Infinity;
            Vector3 currentPos = transform.position;

            for (int i = 0; i < hitCount; i++)
            {
                Collider hit = _hitBuffer[i];
                if (hit != null && hit.gameObject.activeInHierarchy && hit.CompareTag("Enemy"))
                {
                    float dSqrToTarget = (hit.transform.position - currentPos).sqrMagnitude;
                    
                    if (dSqrToTarget < closestDistanceSqr)
                    {
                        closestDistanceSqr = dSqrToTarget;
                        closestEnemy = hit.transform;
                    }
                }
            }
            _currentTarget = closestEnemy;
        }

        private void RotateTowardsTarget()
        {
            if (_currentTarget == null) return;

            Vector3 direction = (_currentTarget.position - transform.position).normalized;
            direction.y = 0; 
            
            if (direction != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * _equippedWeapon.RotationSpeed);
            }
        }

        private void TryAttack()
        {
            if (_ammoResource != null)
            {
                if (_ammoResource.RuntimeValue < _costPerShot) return; 
            }

            if (_equippedWeapon.ProjectilePool == null) return;

            var projectileObject = _equippedWeapon.ProjectilePool.Get(); 
            BasicProjectile projectile = projectileObject.GetComponent<BasicProjectile>();

            if (projectile != null)
            {
                projectile.transform.position = _firePoint.position;
                projectile.transform.rotation = Quaternion.LookRotation(_currentTarget.position - _firePoint.position);
                
                projectile.Initialize(_currentTarget, _equippedWeapon.ProjectilePool, _equippedWeapon);

                if (_ammoResource != null)
                {
                    _ammoResource.RuntimeValue -= _costPerShot;
                }

                _nextAttackTime = Time.time + _equippedWeapon.AttackInterval;
            }
        }

        // [TR] Editörde tarama alanını (Kırmızı Kutu) görselleştirir.
        private void OnDrawGizmosSelected()
        {
            if (_equippedWeapon != null)
            {
                Gizmos.color = Color.red;
                // Kutunun görsel merkezi ve boyutu için aynı matrisi kullanıyoruz
                Matrix4x4 rotationMatrix = Matrix4x4.TRS(transform.position, transform.rotation, transform.localScale);
                Gizmos.matrix = rotationMatrix;

                // Gizmos.DrawWireCube merkezden çizdiği için offset veriyoruz
                Vector3 visualCenter = Vector3.forward * (_equippedWeapon.Range / 2f);
                Vector3 visualSize = new Vector3(_corridorWidth, 10f, _equippedWeapon.Range);
                
                Gizmos.DrawWireCube(visualCenter, visualSize);
            }
        }
    }
}