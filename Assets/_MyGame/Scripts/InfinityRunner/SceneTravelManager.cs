using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using DG.Tweening; 
using IndianOceanAssets.Engine2_5D.Data; // Data erişimi

namespace IndianOceanAssets.Engine2_5D.Managers
{
    public class SceneTravelManager : MonoBehaviour
    {
        public static SceneTravelManager Instance;

        // --- VERİ TAŞIYICI (STATİK) ---
        public static RoadLevelData PendingLevelData { get; private set; }

        [Header("📺 Görsel Ayarlar")]
        [SerializeField] private GameObject _loadingScreenObject; 
        [SerializeField] private float _minWaitDuration = 2.0f;

        [Header("🛠️ Test ve Data Ayarları")]
        [Tooltip("Gidilecek Sahne Adı (Örn: RunnerMap)")]
        [SerializeField] private string _testTargetSceneName = "RunnerMap";

        [Tooltip("BURAYA SÜRÜKLE: Test ederken kullanılacak Level Data.")]
        [SerializeField] private RoadLevelData _defaultRunnerData; // <-- İSTEDİĞİN ÖZELLİK

        private bool _isTraveling = false;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                if (_loadingScreenObject != null) _loadingScreenObject.SetActive(false);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        public static void InjectLevelData(RoadLevelData data)
        {
            PendingLevelData = data;
            Debug.Log($"💉 Data Enjekte Edildi: {data.name}");
        }

        // --- TEST BUTONU (Inspector'dan Sağ Tık -> Test Travel) ---
        [ContextMenu("🚀 Test Travel (Datayı Yükle ve Git)")]
        public void TestTravel()
        {
            if (string.IsNullOrEmpty(_testTargetSceneName))
            {
                Debug.LogError("❌ Hata: Sahne adı boş!");
                return;
            }

            // 1. Inspector'a koyduğun datayı statik cebe at
            if (_defaultRunnerData != null)
            {
                PendingLevelData = _defaultRunnerData;
                Debug.Log($"🎒 Default Data Yüklendi: {_defaultRunnerData.name}");
            }
            else
            {
                Debug.LogWarning("⚠️ Uyarı: Default Runner Data boş! Runner varsayılan ayarlarla açılacak.");
            }

            // 2. Yola Çık
            LoadScene(_testTargetSceneName);
        }

        // --- TEMİZLİK ---
        public static void ClearPendingData()
        {
            PendingLevelData = null;
        }

        // --- YÜKLEME MANTIĞI ---
        public void LoadScene(string sceneName)
        {
            if (_isTraveling) return;
            StartCoroutine(ProcessSceneTransition(sceneName));
        }

        private IEnumerator ProcessSceneTransition(string sceneName)
        {
            _isTraveling = true;
            Debug.Log($"🔄 Sahne geçişi başlıyor: {sceneName}");

            if (_loadingScreenObject != null) _loadingScreenObject.SetActive(true);
            yield return null; 

            DOTween.KillAll();
            System.GC.Collect();
            yield return Resources.UnloadUnusedAssets();

            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
            operation.allowSceneActivation = false;

            while (!operation.isDone)
            {
                if (operation.progress >= 0.9f)
                {
                    yield return new WaitForSeconds(_minWaitDuration);
                    DOTween.KillAll(); 
                    operation.allowSceneActivation = true;
                }
                yield return null;
            }

            if (_loadingScreenObject != null) _loadingScreenObject.SetActive(false);

            _isTraveling = false;
        }
    }
}