using UnityEngine;
using IndianOceanAssets.Engine2_5D;

namespace ArcadeBridge.ArcadeIdleEngine.Experimental
{
    /// <summary>
    /// [TR] Stalker Hareket Sistemi + Animasyon Desteği
    /// Düşman fizik kullanarak oyuncuyu takip eder ve hıza göre animasyon oynatır.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(EnemyStats))]
    public class StalkerEnemyAnimator : MonoBehaviour
    {
        private enum StalkerState 
        { 
            Idle,           // Bekliyor
            Searching,      // Hedef arıyor
            MovingToLastPos // Hareket halinde
        }

        [Header("🎥 Animasyon Ayarları")]
        [Tooltip("Humanoid modelin üzerindeki Animator bileşeni.")]
        [SerializeField] private Animator _animator;
        [Tooltip("Animatördeki hız parametresinin adı (Genelde 'Speed').")]
        [SerializeField] private string _speedParameterName = "Speed";

        [Header("🎯 Hedef ve Alan Ayarları")]
        [SerializeField] private string _targetTag = "Player";
        [SerializeField] private float _detectionRadius = 8f;
        [SerializeField] private float _loseRadius = 12f;

        [Header("⚙️ Hareket Ayarları")]
        [SerializeField] private float _rotationSpeed = 8f;
        [SerializeField] private float _arrivalDistance = 0.5f;

        [Header("👀 Debug")]
        [SerializeField] private bool _showDebugGizmos = true;

        // --- Referanslar ---
        private Rigidbody _rb;
        private EnemyStats _stats;
        private Transform _cachedTarget;

        // --- Durum Değişkenleri ---
        private StalkerState _currentState;
        private Vector3 _lastKnownPosition;
        
        // --- Optimizasyon ---
        private float _arrivalDistanceSqr;
        private float _detectionRadiusSqr;
        private float _loseRadiusSqr;
        private float _nextScanTime;
        private int _animSpeedHash; // String yerine Hash ID kullanmak daha performanslıdır

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _stats = GetComponent<EnemyStats>();

            // Eğer Animator inspector'dan atanmadıysa, çocuk objelerde ara
            if (_animator == null) _animator = GetComponentInChildren<Animator>();
            
            // Parametre ismini ID'ye çevir (Performans için)
            _animSpeedHash = Animator.StringToHash(_speedParameterName);

            SetupRigidbody();
            UpdateSqrDistances();
        }

        private void SetupRigidbody()
        {
            _rb.useGravity = true;
            _rb.isKinematic = false;
            // Düşmanın devrilmemesi için rotasyonu kilitliyoruz
            _rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void OnEnable()
        {
            _currentState = StalkerState.Idle;
            _nextScanTime = Time.time + Random.Range(0f, 0.5f);
            ResetPhysics();
            if (_cachedTarget == null) FindTargetInScene();
        }

        private void Update()
        {
            // Durum Makinesi
            switch (_currentState)
            {
                case StalkerState.Idle:
                    HandleIdleState();
                    break;
                case StalkerState.Searching: 
                    HandleSearchingState(); 
                    break;
                case StalkerState.MovingToLastPos: 
                    CheckArrivalAndDistance(); 
                    break;
            }

            // --- ANIMASYON GÜNCELLEME ---
            UpdateAnimation();
        }

        private void FixedUpdate()
        {
            if (_currentState == StalkerState.MovingToLastPos) 
            {
                MoveToPosition(_lastKnownPosition);
            }
        }

        /// <summary>
        /// Rigidbody hızına göre animatörü günceller.
        /// </summary>
        private void UpdateAnimation()
        {
            if (_animator == null) return;

            // Rigidbody'nin yatay düzlemdeki hızı (Yükseklik hariç)
            Vector3 horizontalVelocity = _rb.linearVelocity;
            horizontalVelocity.y = 0;
            
            // Hızın büyüklüğünü (magnitude) alıyoruz
            float speed = horizontalVelocity.magnitude;

            // Maksimum hıza bölerek 0 ile 1 arasında normalize edebiliriz (Opsiyonel)
            // Ama şimdilik direkt hızı veriyoruz, Actor.controller bunu algılar.
            _animator.SetFloat(_animSpeedHash, speed);
        }

        // --- HAREKET MANTIKLARI (Önceki kodun aynısı) ---

        private void HandleIdleState()
        {
            if (Time.time < _nextScanTime) return;
            _nextScanTime = Time.time + 0.5f;

            if (!IsTargetValid()) { FindTargetInScene(); return; }

            float distSqr = (transform.position - _cachedTarget.position).sqrMagnitude;
            if (distSqr < _detectionRadiusSqr)
            {
                LockNewDestination();
            }
        }

        private void HandleSearchingState()
        {
            if (IsTargetValid()) { LockNewDestination(); return; }
            
            if (Time.time > _nextScanTime)
            {
                FindTargetInScene();
                _nextScanTime = Time.time + 0.5f;
            }
        }

        private void CheckArrivalAndDistance()
        {
            if (Time.time >= _nextScanTime)
            {
                _nextScanTime = Time.time + 0.2f;
                if (IsTargetValid())
                {
                    float distToRealTargetSqr = (transform.position - _cachedTarget.position).sqrMagnitude;
                    if (distToRealTargetSqr > _loseRadiusSqr) { StopMovingAndIdle(); return; }
                }
            }

            float distToDestSqr = (transform.position - _lastKnownPosition).sqrMagnitude;
            if (distToDestSqr <= _arrivalDistanceSqr)
            {
                ResetPhysics();
                _currentState = StalkerState.Searching;
            }
        }

        private void LockNewDestination()
        {
            if (_cachedTarget != null)
            {
                _lastKnownPosition = _cachedTarget.position;
                _currentState = StalkerState.MovingToLastPos;
            }
        }

        private void StopMovingAndIdle()
        {
            ResetPhysics();
            _currentState = StalkerState.Idle;
        }

        private bool IsTargetValid() => _cachedTarget != null && _cachedTarget.gameObject.activeInHierarchy;

        private void FindTargetInScene()
        {
            GameObject targetObj = GameObject.FindGameObjectWithTag(_targetTag);
            if (targetObj != null) _cachedTarget = targetObj.transform;
        }

        private void MoveToPosition(Vector3 destination)
        {
            if (_stats.Definition == null) return;

            Vector3 direction = (destination - transform.position).normalized;
            direction.y = 0; 

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                if (Quaternion.Angle(_rb.rotation, lookRotation) > 0.5f)
                {
                    _rb.MoveRotation(Quaternion.Slerp(_rb.rotation, lookRotation, _rotationSpeed * Time.fixedDeltaTime));
                }

                Vector3 moveVelocity = direction * _stats.Definition.MoveSpeed;
                moveVelocity.y = _rb.linearVelocity.y;
                _rb.linearVelocity = moveVelocity;
            }
        }

        private void ResetPhysics()
        {
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
        }

        private void UpdateSqrDistances()
        {
            _arrivalDistanceSqr = _arrivalDistance * _arrivalDistance;
            _detectionRadiusSqr = _detectionRadius * _detectionRadius;
            _loseRadiusSqr = _loseRadius * _loseRadius;
        }

        private void OnDrawGizmosSelected()
        {
            if (!_showDebugGizmos) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _detectionRadius);
            Gizmos.color = new Color(1, 0.5f, 0, 0.5f);
            Gizmos.DrawWireSphere(transform.position, _loseRadius);
        }
        
        private void OnValidate()
        {
            if (_loseRadius < _detectionRadius) _loseRadius = _detectionRadius + 2f;
            UpdateSqrDistances();
        }
    }
}