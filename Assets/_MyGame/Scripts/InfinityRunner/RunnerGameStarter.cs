using UnityEngine;
using IndianOceanAssets.Engine2_5D.Data; // RoadLevelData verisi için
using IndianOceanAssets.Engine2_5D.Managers; // SceneTravelManager erişimi için
using ArcadeBridge.ArcadeIdleEngine.Data.Variables; // IntVariable erişimi için

#if UNITY_EDITOR
using UnityEditor; // Editör butonları için gerekli
#endif

namespace IndianOceanAssets.Engine2_5D.Gameplay
{
    /// <summary>
    /// [TR] Köy seviyesine (Level 0 tabanlı) göre uygun runner yolunu seçer ve sahne geçişini yönetir.
    /// [TR] MODÜLERLİK: Yeni levellar eklemek için sadece listedeki diziyi genişletmek yeterlidir.
    /// </summary>
    public class RunnerGameStarter : MonoBehaviour
    {
        [Header("🌍 Sahne Ayarları")]
        [Tooltip("Yüklenmek istenen runner sahnesinin adı (Örn: RunnerMap).")]
        [SerializeField] private string _runnerSceneName = "RunnerMap";

        [Header("🔗 Veri Kaynakları")]
        [Tooltip("Köyün seviyesini tutan IntVariable dosyası.")]
        [SerializeField] private IntVariable _villageLevelContext;

        [Header("📚 Level - Yol Eşleşmeleri")]
        [Tooltip("Element 0 = Level 0, Element 1 = Level 1...")]
        [SerializeField] private RoadLevelData[] _levelDataList;

        [Header("🧪 Test Ayarları")]
        [Tooltip("Aşağıdaki 'TEST' butonuyla zorunlu olarak başlatmak istediğin seviye.")]
        [SerializeField] private int _testLevel = 0;

        /// <summary>
        /// [TR] Oyunu köyün gerçek seviyesine göre başlatır. UI Butonuna burayı bağlayabilirsin.
        /// </summary>
        public void PlayGame()
        {
            if (_villageLevelContext == null)
            {
                Debug.LogError("RunnerGameStarter: Village Level Context atanmamış!");
                return;
            }
            
            // Köyün o anki değerini (Level 0, 1, 2...) gönderiyoruz.
            StartGameWithLevel(_villageLevelContext.RuntimeValue);
        }

        /// <summary>
        /// [TR] Editör üzerinden manuel girilen test seviyesini başlatır.
        /// </summary>
        public void PlayTestLevel()
        {
            StartGameWithLevel(_testLevel);
        }

        /// <summary>
        /// [TR] Temel sahne geçiş ve veri enjeksiyon mantığı.
        /// </summary>
        /// <param name="level">Hesaplanacak seviye indeksi.</param>
        private void StartGameWithLevel(int level)
        {
            // Liste boşsa işlemi durdur.
            if (_levelDataList == null || _levelDataList.Length == 0)
            {
                Debug.LogError("RunnerGameStarter: Level Data Listesi boş!");
                return;
            }

            // CHANGE START: [2025-11-02] Seviye Sınırlama (Clamp) Mantığı.
            // Bu kısım index'in listenin dışına çıkmasını engeller.
            // Eğer oyuncu level'ı liste uzunluğunu geçerse son eleman (en zor level) seçilir.
            int targetIndex = Mathf.Clamp(level, 0, _levelDataList.Length - 1);
            RoadLevelData selectedData = _levelDataList[targetIndex];
            // CHANGE END

            // [TR] Sahne değişmeden önce datayı enjekte et.
            // Bu sayede hedef sahne yüklendiğinde static değişken dolu olacaktır.
            SceneTravelManager.InjectLevelData(selectedData);

            Debug.Log($"🎮 [RunnerGameStarter] Hedef Level: {level} | Yüklenen Data: {selectedData.name}");

            // [TR] Singleton üzerinden sahne yüklemesini başlat.
            if (SceneTravelManager.Instance != null)
            {
                SceneTravelManager.Instance.LoadScene(_runnerSceneName);
            }
            else
            {
                Debug.LogError("RunnerGameStarter: SceneTravelManager.Instance bulunamadı!");
            }
        }
    }

    // ========================================================================
    // CUSTOM EDITOR SECTION (Sadece Editörde Gözükür)
    // ========================================================================
#if UNITY_EDITOR
    [CustomEditor(typeof(RunnerGameStarter))]
    public class RunnerGameStarterEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            // Bilgi kutusunu çiz.
            EditorGUILayout.HelpBox("SİSTEM BİLGİSİ:\n- İlk Seviye = Level 0 (Element 0)\n- Döngü Yoktur: Seviye sınırı aşılırsa son data kullanılır.", MessageType.Info);
            
            // Varsayılan değişken alanlarını çiz.
            DrawDefaultInspector();

            RunnerGameStarter script = (RunnerGameStarter)target;

            // Görsel boşluk.
            GUILayout.Space(15);

            // Başlat butonu.
            GUI.backgroundColor = Color.green;
            if (GUILayout.Button("🚀 OYUNU BAŞLAT (Gerçek Seviye)", GUILayout.Height(35)))
            {
                script.PlayGame();
            }

            // Test butonu.
            GUILayout.Space(5);
            GUI.backgroundColor = Color.cyan;
            if (GUILayout.Button("🧪 TEST: Seçili Seviyeyi Başlat", GUILayout.Height(30)))
            {
                script.PlayTestLevel();
            }
            
            // Renkleri sıfırla ki diğer scriptler etkilenmesin.
            GUI.backgroundColor = Color.white;
        }
    }
#endif
}