using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using ArcadeBridge.ArcadeIdleEngine.Interactables;
using ArcadeBridge.ArcadeIdleEngine.Data.Variables;

namespace ArcadeBridge.MyGame.Village
{
    /// <summary>
    /// [TR] Kule olmayan binalar (Ev, Maden, Dekor) için otonom yönetici.
    /// Kendi seviyesini ve Unlocker'ını yönetir.
    /// </summary>
    public class SmartBuilding : MonoBehaviour
    {
        [System.Serializable]
        public struct BuildingStage
        {
            [Header("💰 Ekonomi")]
            public int UpgradeCost;

            [Tooltip("Bu seviyenin kilidinin açılması için gereken Minimum Köy Seviyesi.")]
            public int RequiredVillageLevel;

            [Header("🏗️ Görsel & Objeler")]
            [Tooltip("Bu seviyede AÇIK olacak objeler listesi.")]
            public List<GameObject> ActiveObjects;
        }

        [Header("💾 Kayıt & Durum")]
        [SerializeField] private IntVariable _myLevelVariable; // Binanın kendi leveli
        
        [Header("🔗 Dış Bağlantılar")]
        [Tooltip("Köy seviyesi kontrolü için değişken.")]
        [SerializeField] private IntVariable _villageLevelVariable;
        
        [SerializeField] private Unlocker _upgradeZone;

        [Header("📊 Gelişim Aşamaları")]
        [SerializeField] private List<BuildingStage> _stages;

        [Header("🛠️ TEST")]
        [SerializeField] private int _debugCurrentLevelView;

        private int _currentIndex;

        private void Awake()
        {
            _currentIndex = _myLevelVariable != null ? _myLevelVariable.RuntimeValue : 0;
            if (_currentIndex >= _stages.Count) _currentIndex = _stages.Count - 1;
            
            _debugCurrentLevelView = _currentIndex + 1;
        }

        private void OnEnable()
        {
            // Köy seviyesi değişince haberdar ol
            VillageDirector.OnVillageLevelChanged += CheckPermissions;
        }

        private void OnDisable()
        {
            VillageDirector.OnVillageLevelChanged -= CheckPermissions;
        }

        private IEnumerator Start()
        {
            yield return null; 
            InitializeBuilding();
        }

        private void InitializeBuilding()
        {
            ApplyVisuals();
            CheckPermissions(); 
        }

        // [EVENT] Unlocker'dan (UnityEvent) çağrılır
        public void OnUpgradePaid()
        {
            _currentIndex++;
            if (_myLevelVariable != null) _myLevelVariable.RuntimeValue = _currentIndex;

            _debugCurrentLevelView = _currentIndex + 1;
            ApplyVisuals();
            CheckPermissions();
        }

        private void ApplyVisuals()
        {
            if (_currentIndex < 0 || _currentIndex >= _stages.Count) return;

            // 1. Açık Kalacakları Belirle (Ortak obje koruması için HashSet)
            HashSet<GameObject> toEnable = new HashSet<GameObject>();
            var targetStage = _stages[_currentIndex];
            
            if (targetStage.ActiveObjects != null)
            {
                foreach (var obj in targetStage.ActiveObjects)
                    if (obj != null) toEnable.Add(obj);
            }

            // 2. Tüm sahneyi gez ve uygula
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

        // İzin kontrolü ve Unlocker yönetimi
        private void CheckPermissions()
        {
            if (_upgradeZone == null) return;

            int nextLevel = _currentIndex + 1;
            
            // 1. Liste sonu kontrolü
            bool hasMoreLevels = nextLevel < _stages.Count;
            
            // 2. Köy Seviyesi Şartı
            bool isVillageRequirementMet = true;
            if (hasMoreLevels)
            {
                int requiredLvl = _stages[nextLevel].RequiredVillageLevel;
                int currentVillageLvl = _villageLevelVariable != null ? _villageLevelVariable.RuntimeValue : 0;
                
                if (currentVillageLvl < requiredLvl) isVillageRequirementMet = false;
            }

            // KARAR
            if (hasMoreLevels && isVillageRequirementMet)
            {
                if (!_upgradeZone.gameObject.activeSelf) _upgradeZone.gameObject.SetActive(true);
                _upgradeZone.SetRequiredResource(_stages[nextLevel].UpgradeCost);
            }
            else
            {
                if (_upgradeZone.gameObject.activeSelf) _upgradeZone.gameObject.SetActive(false);
            }
        }
        
        [ContextMenu("Level Atla (Test)")]
        public void DebugLevelUp() => OnUpgradePaid();

        [ContextMenu("Level Sıfırla (Test)")]
        public void DebugReset()
        {
            _currentIndex = 0;
            if (_myLevelVariable != null) _myLevelVariable.RuntimeValue = 0;
            InitializeBuilding();
        }
    }
}