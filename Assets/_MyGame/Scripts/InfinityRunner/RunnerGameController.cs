using UnityEngine;
using System.Collections; 
using ArcadeBridge.ArcadeIdleEngine.Actors;
using IndianOceanAssets.Engine2_5D.Data; // Veri dosyasına erişim için

namespace IndianOceanAssets.Engine2_5D.Managers
{
    public class RunnerGameController : MonoBehaviour
    {
        [Header("📁 Bölüm Verisi (Hız buradan okunur)")]
        [Tooltip("Hız ve Yol ayarlarını içeren ScriptableObject.")]
        [SerializeField] private RoadLevelData _levelData;

        [Header("🎮 Kontrol Hassasiyeti")]
        [SerializeField] private float _sideMovementSensitivity = 15.0f;
        [SerializeField] private float _forwardMovementSensitivity = 10.0f;

        [Header("🛡️ Sınır Ayarları")]
        [SerializeField] private float _xBoundLimit = 4.5f;
        [SerializeField] private float _maxLagDistance = 8.0f;
        [SerializeField] private bool _limitForwardMovement = true;
        [SerializeField] private float _maxForwardDistance = 6.0f;

        [Header("🎥 ve 🎮 Bağlantılar")]
        [SerializeField] private Transform _dollyTransform;
        [SerializeField] private Transform _playerTransform;
        [SerializeField] private InputChannel _inputChannel; 
        [SerializeField] private string _animationParamName = "Speed"; 

        private Animator _playerAnimator;
        private int _animParamID;
        
        private ArcadeIdleMover _originalMover;
        private HumanoidAnimationManager _animManager;
        private Rigidbody _playerRb;
        
        private Vector2 _currentJoystickInput; 
        private bool _wasRootMotionEnabled = false;
        private bool _wasKinematic = false; 

        // --- HIZLANMA DEĞİŞKENLERİ ---
        private float _currentScrollSpeed;
        private float _runTimer;
        private bool _isMaxSpeedReached = false;

        private void Start()
        {
            InitializeSystem();
        }

        private void OnEnable()
        {
            if (_inputChannel != null)
            {
                _inputChannel.JoystickUpdate += OnJoystickUpdated;
                _inputChannel.PointerUp += OnPointerUp;
            }
        }

        private void OnDisable()
        {
            if (_inputChannel != null)
            {
                _inputChannel.JoystickUpdate -= OnJoystickUpdated;
                _inputChannel.PointerUp -= OnPointerUp;
            }
        }

        public void RestoreOriginalState()
        {
            StartCoroutine(SafeRestoreRoutine());
        }

        private IEnumerator SafeRestoreRoutine()
        {
            Debug.Log("🔄 Karakter Köy moduna hazırlanıyor...");

            if (_playerRb != null)
            {
                _playerRb.isKinematic = false; 
                _playerRb.interpolation = RigidbodyInterpolation.Interpolate;
            }

            yield return new WaitForFixedUpdate();

            if (_originalMover != null) _originalMover.enabled = true;
            if (_animManager != null) _animManager.enabled = true;
            
            if (_playerAnimator != null) _playerAnimator.applyRootMotion = _wasRootMotionEnabled;

            Debug.Log("✅ Karakter başarıyla Köy moduna döndü.");
        }

        private void OnJoystickUpdated(Vector2 value)
        {
            _currentJoystickInput = value;
        }

        private void OnPointerUp()
        {
            _currentJoystickInput = Vector2.zero;
        }

        private void InitializeSystem()
        {
            // Veri Kontrolü
            if (_levelData == null)
            {
                Debug.LogError("❌ RunnerGameController: Level Data atanmamış! Hız hesaplanamaz.");
                // Acil durum varsayılanları (Oyun çökmesin diye)
                _currentScrollSpeed = 10f; 
                return;
            }

            if (_playerTransform == null)
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null) _playerTransform = playerObj.transform;
                else return;
            }

            // Hız Değişkenlerini Veriden Başlat
            _currentScrollSpeed = _levelData.MinScrollSpeed; // Veriden oku
            _runTimer = 0f;
            _isMaxSpeedReached = false;

            // Fizik Hazırlığı
            _playerRb = _playerTransform.GetComponent<Rigidbody>();
            if (_playerRb != null)
            {
                _wasKinematic = _playerRb.isKinematic; 
                _playerRb.isKinematic = true; 
                _playerRb.interpolation = RigidbodyInterpolation.None; 
            }

            // Script Susturma
            _originalMover = _playerTransform.GetComponent<ArcadeIdleMover>();
            if (_originalMover != null) _originalMover.enabled = false; 

            _animManager = _playerTransform.GetComponent<HumanoidAnimationManager>();
            if (_animManager != null) _animManager.enabled = false;

            // Animator
            _playerAnimator = _playerTransform.GetComponentInChildren<Animator>();
            if (_playerAnimator != null)
            {
                _animParamID = Animator.StringToHash(_animationParamName);
                _playerAnimator.SetFloat(_animParamID, 1.0f);

                _wasRootMotionEnabled = _playerAnimator.applyRootMotion;
                _playerAnimator.applyRootMotion = false; 
            }

            if (_dollyTransform == null) Debug.LogError("❌ Runner_Dolly atanmamış!");
        }

        private void LateUpdate()
        {
            if (_dollyTransform == null || _playerTransform == null || _levelData == null) return;

            float dt = Time.deltaTime;

            // Hız Hesaplama (Veri Odaklı)
            CalculateCurrentSpeed(dt);

            // Hareket
            _dollyTransform.Translate(Vector3.forward * _currentScrollSpeed * dt);
            HandlePlayerMovementAndBounds(dt);
        }

        private void CalculateCurrentSpeed(float dt)
        {
            if (_isMaxSpeedReached) return;

            _runTimer += dt;

            // Değerleri Data dosyasından okuyoruz
            float duration = _levelData.AccelerationDuration;
            
            float progress = 0f;
            if (duration > 0)
            {
                progress = _runTimer / duration;
            }
            else
            {
                progress = 1f;
            }

            if (progress >= 1.0f)
            {
                progress = 1.0f;
                _isMaxSpeedReached = true;
                _currentScrollSpeed = _levelData.MaxScrollSpeed; // Veriden
            }
            else
            {
                // Veriden Lerp yap
                _currentScrollSpeed = Mathf.Lerp(_levelData.MinScrollSpeed, _levelData.MaxScrollSpeed, progress);
            }
        }

        private void HandlePlayerMovementAndBounds(float dt)
        {
            float inputX = 0f;
            float inputZ = 0f; 

            if (_inputChannel != null)
            {
                inputX = _currentJoystickInput.x;
                inputZ = _currentJoystickInput.y; 
            }
            else
            {
                inputX = Input.GetAxis("Horizontal");
                inputZ = Input.GetAxis("Vertical");
            }

            Vector3 currentPos = _playerTransform.position;
            Vector3 dollyPos = _dollyTransform.position;

            currentPos.x += inputX * _sideMovementSensitivity * dt;
            currentPos.z += (_currentScrollSpeed + (inputZ * _forwardMovementSensitivity)) * dt;
            
            currentPos.x = Mathf.Clamp(currentPos.x, dollyPos.x - _xBoundLimit, dollyPos.x + _xBoundLimit);
            
            float minZ = dollyPos.z - _maxLagDistance;
            float maxZ = _limitForwardMovement ? (dollyPos.z + _maxForwardDistance) : Mathf.Infinity;
            currentPos.z = Mathf.Clamp(currentPos.z, minZ, maxZ);

            _playerTransform.position = currentPos;
            _playerTransform.rotation = Quaternion.identity; 
        }// Dışarıdan Level Data enjekte etmek için
public void SetLevelData(RoadLevelData data)
{
    _levelData = data;
    // Eğer oyun çoktan başladıysa (Start çalıştıysa) hızları hemen güncelle
    // Ama genelde Awake'te çağıracağımız için Start daha çalışmamış olacak.
}
    }
}