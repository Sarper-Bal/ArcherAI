using UnityEngine;
using System;
using ArcadeBridge.ArcadeIdleEngine.Data.Variables;

namespace ArcadeBridge.MyGame.Village
{
    /// <summary>
    /// [TR] Köy seviyesini takip eden ve değişince haber veren basit yönetici.
    /// Artık "Progression Data" kullanmaz. Sadece sinyal gönderir.
    /// </summary>
    public class VillageDirector : MonoBehaviour
    {
        public static VillageDirector Instance { get; private set; }

        [Header("🔗 Bağlantılar")]
        [Tooltip("Köyün mevcut seviyesini tutan değişken.")]
        [SerializeField] private IntVariable _villageLevelVariable;

        // [EVENT] Seviye değişince tetiklenir. Binalar buna abone olur.
        public static event Action OnVillageLevelChanged;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        private void Start()
        {
            // Oyun başında bir kere güncelleme gönder
            NotifyBuildings();
        }

        /// <summary>
        /// [TR] Tüm binalara "Seviye değişti, durumunuzu kontrol edin" sinyali gönderir.
        /// </summary>
        [ContextMenu("📢 Sinyal Gönder (Notify)")]
        public void NotifyBuildings()
        {
            OnVillageLevelChanged?.Invoke();
            
            #if UNITY_EDITOR
            if (_villageLevelVariable != null)
                Debug.Log($"📢 VillageDirector: Köy Level {_villageLevelVariable.RuntimeValue} sinyali gönderildi.");
            #endif
        }

        #region TEST TOOLS
        [ContextMenu("🚀 Level Arttır (+1)")]
        public void DebugLevelUp()
        {
            if (_villageLevelVariable != null)
            {
                _villageLevelVariable.RuntimeValue++;
                NotifyBuildings();
            }
        }
        
        [ContextMenu("🔄 Level Sıfırla (0)")]
        public void DebugReset()
        {
            if (_villageLevelVariable != null)
            {
                _villageLevelVariable.RuntimeValue = 0;
                NotifyBuildings();
            }
        }
        #endregion
    }
}