using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using IndianOceanAssets.Engine2_5D;
using ArcadeBridge.ArcadeIdleEngine.Interactables;
using ArcadeBridge.ArcadeIdleEngine.Data.Variables;
using ArcadeBridge.MyGame.Village; // VillageDirector erişimi için

namespace ArcadeBridge.ArcadeIdleEngine.Tower
{
    [RequireComponent(typeof(TowerAttacker))]
    public class TowerManager : MonoBehaviour
    {
        [System.Serializable]
        public struct TowerLevelStage
        {
            [Header("💰 Ekonomi & Şartlar")]
            public int UpgradeCost;

            [Tooltip("Bu seviyenin kilidinin açılması için gereken Minimum Köy Seviyesi.")]
            public int RequiredVillageLevel;

            [Header("⚔️ Saldırı Gücü")]
            public WeaponDefinition WeaponConfig;

            [Header("🏗️ Görsel & Yapılar")]
            public List<GameObject> ActiveObjects;
            
            public Transform FirePointRef;
            public Transform RotatingPartRef;
        }

        [Header("💾 Kayıt & Durum")]
        [SerializeField] private IntVariable _levelVariable;
        
        [Header("🔗 Dış Bağlantılar")]
        [Tooltip("Köy seviyesini kontrol etmek için değişken (VillageDirector ile aynı olmalı).")]
        [SerializeField] private IntVariable _villageLevelVariable;
        
        [SerializeField] private Unlocker _upgradeZone;

        [Header("📊 Seviye Listesi")]
        [SerializeField] private List<TowerLevelStage> _towerLevels;

        [Header("🛠️ TEST")]
        [SerializeField] private int _debugCurrentLevelView;
        [SerializeField] private int _testLevelLimit = -1;

        private TowerAttacker _attacker;
        private int _currentLevelIndex;

        private void Awake()
        {
            _attacker = GetComponent<TowerAttacker>();
            _currentLevelIndex = _levelVariable != null ? _levelVariable.RuntimeValue : 0;
            if (_currentLevelIndex >= _towerLevels.Count) _currentLevelIndex = _towerLevels.Count - 1;
            
            _debugCurrentLevelView = _currentLevelIndex + 1;
        }

        private void OnEnable()
        {
            // DÜZELTME BURADA: Static event olduğu için 'Instance' SİLİNDİ.
            // Doğrudan sınıf ismi (VillageDirector) üzerinden abone oluyoruz.
            VillageDirector.OnVillageLevelChanged += OnVillageDataChanged;
        }

        private void OnDisable()
        {
            // DÜZELTME BURADA: Abonelikten çıkarken de sınıf ismi kullanılır.
            VillageDirector.OnVillageLevelChanged -= OnVillageDataChanged;
        }

        private IEnumerator Start()
        {
            yield return null; 
            InitializeTower();
        }

        private void InitializeTower()
        {
            ApplyLevelState(_currentLevelIndex);
            UpdateUnlockerState(); 
        }

        // Köy seviyesi değişince burası tetiklenir
        private void OnVillageDataChanged()
        {
            UpdateUnlockerState();
        }

        public void OnUpgradePaid()
        {
            _currentLevelIndex++;
            if (_levelVariable != null) _levelVariable.RuntimeValue = _currentLevelIndex;

            _debugCurrentLevelView = _currentLevelIndex + 1;
            ApplyLevelState(_currentLevelIndex);
            UpdateUnlockerState();
        }

        private void ApplyLevelState(int targetIndex)
        {
            if (targetIndex < 0 || targetIndex >= _towerLevels.Count) return;

            // Görsel Yönetimi (HashSet ile optimize)
            HashSet<GameObject> objectsToEnable = new HashSet<GameObject>();
            var targetStage = _towerLevels[targetIndex];
            
            if (targetStage.ActiveObjects != null)
            {
                foreach (var obj in targetStage.ActiveObjects)
                    if (obj != null) objectsToEnable.Add(obj);
            }

            foreach (var stage in _towerLevels)
            {
                if (stage.ActiveObjects != null)
                {
                    foreach (var obj in stage.ActiveObjects)
                    {
                        if (obj == null) continue;
                        bool shouldEnable = objectsToEnable.Contains(obj);
                        if (obj.activeSelf != shouldEnable) obj.SetActive(shouldEnable);
                    }
                }
            }

            // Silah ve Referans Güncelleme
            if (_attacker != null)
            {
                _attacker.SetWeapon(targetStage.WeaponConfig);
                if (targetStage.FirePointRef != null)
                    _attacker.UpdateVisualReferences(targetStage.FirePointRef, targetStage.RotatingPartRef);
            }
        }

        private void UpdateUnlockerState()
        {
            if (_upgradeZone == null) return;

            int nextLevelIndex = _currentLevelIndex + 1;
            
            // 1. Liste sonu kontrolü
            bool hasMoreLevels = nextLevelIndex < _towerLevels.Count;
            
            // 2. Test limiti kontrolü
            bool isLimitReached = (_testLevelLimit != -1 && (nextLevelIndex + 1) > _testLevelLimit);

            // 3. Köy Seviyesi Şartı Kontrolü
            bool isVillageRequirementMet = true;
            if (hasMoreLevels)
            {
                int requiredLvl = _towerLevels[nextLevelIndex].RequiredVillageLevel;
                int currentVillageLvl = _villageLevelVariable != null ? _villageLevelVariable.RuntimeValue : 0;
                
                if (currentVillageLvl < requiredLvl) isVillageRequirementMet = false;
            }

            // Karar Anı
            if (hasMoreLevels && !isLimitReached && isVillageRequirementMet)
            {
                if (!_upgradeZone.gameObject.activeSelf) _upgradeZone.gameObject.SetActive(true);
                _upgradeZone.SetRequiredResource(_towerLevels[nextLevelIndex].UpgradeCost);
            }
            else
            {
                if (_upgradeZone.gameObject.activeSelf) _upgradeZone.gameObject.SetActive(false);
            }
        }
        
        [ContextMenu("Level Atla (Test)")]
        public void DebugLevelUp() => OnUpgradePaid();

        [ContextMenu("Level Sıfırla (Test)")]
        public void DebugResetLevel()
        {
            _currentLevelIndex = 0;
            if (_levelVariable != null) _levelVariable.RuntimeValue = 0;
            InitializeTower();
        }
    }
}