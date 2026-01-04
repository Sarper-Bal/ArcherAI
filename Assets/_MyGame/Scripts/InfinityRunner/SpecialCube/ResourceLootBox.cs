using UnityEngine;
using IndianOceanAssets.Engine2_5D; // Health scriptine erişim için
using ArcadeBridge.ArcadeIdleEngine.Data.Variables; // Kaynak (IntVariable) erişimi için

namespace IndianOceanAssets.Engine2_5D.InfinityRunner
{
    public class ResourceLootBox : MonoBehaviour
    {
        [Header("💎 Ödül Ayarları")]
        [Tooltip("Bu kutu yok olunca oyuncuya hangi kaynak verilsin? (Örn: Blue Gem Variable)")]
        [SerializeField] private IntVariable _rewardResource;

        [Tooltip("Yok olunca kaç adet kaynak versin?")]
        [SerializeField] private int _rewardAmount = 5;

        [Header("🔊 Opsiyonel")]
        [Tooltip("Sadece Log görmek istersen açık tut.")]
        [SerializeField] private bool _showDebugLog = false;

        private Health _myHealth;

        private void Awake()
        {
            _myHealth = GetComponent<Health>();
        }

        private void OnEnable()
        {
            // Health scriptindeki 'OnDeath' olayına abone oluyoruz.
            // Update kullanmıyoruz, sadece olay olunca çalışır. (Max Performans)
            if (_myHealth != null)
            {
                _myHealth.OnDeath += GiveReward;
            }
        }

        private void OnDisable()
        {
            // Dinlemeyi bırak (Memory Leak önlemi)
            if (_myHealth != null)
            {
                _myHealth.OnDeath -= GiveReward;
            }
        }

        private void GiveReward()
        {
            if (_rewardResource != null)
            {
                // Arcade Idle Engine veri yapısını (RuntimeValue) kullanarak kaynağı artırıyoruz.
                _rewardResource.RuntimeValue += _rewardAmount;

                if (_showDebugLog) 
                    Debug.Log($"🎁 KUTU AÇILDI! +{_rewardAmount} {_rewardResource.name} kazanıldı.");
            }
        }
    }
}