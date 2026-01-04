using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using ArcadeBridge.ArcadeIdleEngine.Data.Variables;
using ArcadeBridge.ArcadeIdleEngine.Interactables;

namespace ArcadeBridge.MyGame.Village
{
    /// <summary>
    /// [TR] Merkez Bina (Town Hall) yöneticisi.
    /// DÜZELTME: Unlocker'ın kapanma zamanlaması için Coroutine eklendi.
    /// </summary>
    public class TownHallManager : MonoBehaviour
    {
        [System.Serializable]
        public struct TownHallStage
        {
            [Header("💰 Ekonomi")]
            [Tooltip("Bir sonraki seviyeye geçiş ücreti.")]
            public int UpgradeCost;

            [Header("🏗️ Görsel & Objeler")]
            [Tooltip("Bu seviyede AÇIK olacak objeler. Diğerleri otomatik kapanır.")]
            public List<GameObject> ActiveObjects;
        }

        [Header("🌍 Global Durum")]
        [Tooltip("Bu bina direkt olarak KÖY SEVİYESİNİ (Current Level) yönetir.")]
        [SerializeField] private IntVariable _globalLevelVariable;

        [Header("🔗 Bağlantılar")]
        [SerializeField] private Unlocker _upgradeZone;

        [Header("📊 Gelişim Aşamaları")]
        [SerializeField] private List<TownHallStage> _stages;

        [Header("🛠️ Debug")]
        [SerializeField] private int _debugCurrentLevelView;

        private int _currentIndex;

        private void Awake()
        {
            _currentIndex = _globalLevelVariable != null ? _globalLevelVariable.RuntimeValue : 0;
            
            if (_stages.Count > 0 && _currentIndex >= _stages.Count) 
            {
                _currentIndex = _stages.Count - 1;
            }

            _debugCurrentLevelView = _currentIndex;
        }

        private IEnumerator Start()
        {
            yield return null;
            InitializeBuilding();
        }

        private void InitializeBuilding()
        {
            ApplyVisuals();
            UpdateUnlockerState();
        }

        /// <summary>
        /// [TR] Unlocker.cs tarafından UnityEvent ile çağrılır.
        /// </summary>
        public void OnUpgradePaid()
        {
            // 1. Mantıksal Seviyeyi Arttır
            _currentIndex++;
            
            // 2. Global Değişkeni Kaydet
            if (_globalLevelVariable != null)
            {
                _globalLevelVariable.RuntimeValue = _currentIndex;
            }

            _debugCurrentLevelView = _currentIndex;

            // 3. Görselleri Yenile
            ApplyVisuals();

            // 4. [DÜZELTME] Unlocker'ı hemen değil, 1 kare sonra güncelle.
            // Bu sayede Unlocker'ın kendi kapanma döngüsüyle çakışmayız.
            StartCoroutine(RefreshUnlockerRoutine());

            // 5. Tüm köye "Seviye Arttı!" sinyali gönder
            if (VillageDirector.Instance != null)
            {
                VillageDirector.Instance.NotifyBuildings();
            }

            Debug.Log($"🏛️ TownHall Yükseltildi! Yeni Köy Seviyesi: {_currentIndex}");
        }

        // [YENİ] Unlocker'ı güvenli bir şekilde yenileyen zamanlayıcı
        private IEnumerator RefreshUnlockerRoutine()
        {
            // Önce Unlocker'ı tamamen kapalı duruma getiriyoruz (Garanti olsun)
            if (_upgradeZone != null) _upgradeZone.gameObject.SetActive(false);

            // Bir kare (frame) bekle. Unity'nin arka plan işlemleri bitsin.
            yield return null; 

            // Şimdi Unlocker'ı yeni fiyatıyla aç
            UpdateUnlockerState();
        }

        private void ApplyVisuals()
        {
            if (_stages == null || _stages.Count == 0) return;
            
            int safeIndex = Mathf.Clamp(_currentIndex, 0, _stages.Count - 1);

            HashSet<GameObject> toEnable = new HashSet<GameObject>();
            
            var targetStage = _stages[safeIndex];
            if (targetStage.ActiveObjects != null)
            {
                foreach (var obj in targetStage.ActiveObjects)
                    if (obj != null) toEnable.Add(obj);
            }

            foreach (var stage in _stages)
            {
                if (stage.ActiveObjects != null)
                {
                    foreach (var obj in stage.ActiveObjects)
                    {
                        if (obj == null) continue;
                        
                        bool shouldBeActive = toEnable.Contains(obj);
                        if (obj.activeSelf != shouldBeActive) 
                            obj.SetActive(shouldBeActive);
                    }
                }
            }
        }

        private void UpdateUnlockerState()
        {
            if (_upgradeZone == null) return;

            // Bir sonraki seviye var mı?
            int nextLevelIndex = _currentIndex + 1;

            if (nextLevelIndex < _stages.Count)
            {
                // Varsa Unlocker'ı aç
                if (!_upgradeZone.gameObject.activeSelf) 
                    _upgradeZone.gameObject.SetActive(true);
                
                // Fiyatı güncelle
                _upgradeZone.SetRequiredResource(_stages[nextLevelIndex].UpgradeCost);
            }
            else
            {
                // Yoksa (Max Level) kapat
                _upgradeZone.gameObject.SetActive(false);
            }
        }

        #region Editör Test Araçları
        
        [ContextMenu("🚀 Level Atla (Test)")]
        public void DebugLevelUp() => OnUpgradePaid();
        
        [ContextMenu("🔄 Sıfırla (Level 0)")]
        public void DebugReset()
        {
            _currentIndex = 0;
            if (_globalLevelVariable != null) _globalLevelVariable.RuntimeValue = 0;
            
            InitializeBuilding();
            Debug.Log("TownHall ve Köy Seviyesi Sıfırlandı.");
        }
        
        #endregion
    }
}