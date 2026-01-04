using UnityEngine;
using System.Collections;
using IndianOceanAssets.Engine2_5D; // Health scripti erişimi için
using ArcadeBridge.ArcadeIdleEngine.Storage; // Inventory sistemi için
using ArcadeBridge.ArcadeIdleEngine.Items; // [DÜZELTME] ItemDefinition bu kütüphane içinde

namespace IndianOceanAssets.Engine2_5D.Gameplay
{
    /// <summary>
    /// [TR] Küp veya benzeri yok edilebilir objelerden ganimet düşmesini sağlayan sistem.
    /// [TR] OPTİMİZASYON: Update yerine Health scriptindeki eventleri dinler.
    /// </summary>
    public class DestructibleLootDrop : MonoBehaviour
    {
        [Header("📦 Loot Settings")]
        [Tooltip("[TR] Düşecek olan eşya verisi (ItemDefinition).")]
        [SerializeField] private ItemDefinition _dropItem; 
        
        [Tooltip("[TR] Obje tamamen yok olduğunda kaç adet eşya düşecek?")]
        [SerializeField] private int _dropCount = 1;

        [Tooltip("[TR] Her hasar alışta (ölmeden önce) eşya düşsün mü?")]
        [SerializeField] private bool _dropOnHit = false;

        [Header("🎒 References")]
        private Inventory _playerInventory;
        private Health _health;
        private bool _isDestroyed = false;

        private void Awake()
        {
            // [TR] Aynı objedeki Health bileşenini önbelleğe alıyoruz.
            _health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            if (_health != null)
            {
                // [TR] Health.cs dosyasındaki event isimlerine göre abone oluyoruz.
                _health.OnDeath += HandleDeath;
                
                // [TR] Hasar alma eventi Health.cs'de 'OnDamageTaken' olarak tanımlı.
                if (_dropOnHit) _health.OnDamageTaken += HandleHit; 
            }

            // [TR] Başlangıçta oyuncu envanterini bulmayı dener.
            FindInventory();
        }

        private void OnDisable()
        {
            // [TR] Bellek sızıntısını önlemek için abonelikten çıkıyoruz.
            if (_health != null)
            {
                _health.OnDeath -= HandleDeath;
                if (_dropOnHit) _health.OnDamageTaken -= HandleHit;
            }
        }

        /// <summary>
        /// [TR] Sahnede oyuncuyu (Player tag'li) bulur ve envanterini önbelleğe alır.
        /// </summary>
        private void FindInventory()
        {
            if (_playerInventory != null) return;

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                _playerInventory = player.GetComponentInChildren<Inventory>();
            }
        }

        private void HandleHit()
        {
            // [TR] Sadece her vuruşta item düşürme aktifse çalışır.
            if (_isDestroyed || (_health != null && _health.IsDead)) return;
            DropLoot();
        }

        private void HandleDeath()
        {
            // [TR] Obje öldüğünde tek seferlik tetiklenir.
            if (_isDestroyed) return;
            _isDestroyed = true;

            for (int i = 0; i < _dropCount; i++)
            {
                DropLoot();
            }
        }

        private void DropLoot()
        {
            // [TR] Güvenlik kontrolleri: Eşya tanımı ve envanter var mı?
            if (_dropItem == null) return;
            
            if (_playerInventory == null) FindInventory();
            if (_playerInventory == null) return;

            // [TR] Inventory.cs içindeki 'CanAdd' metodunu kullanarak yer kontrolü yapıyoruz.
            if (!_playerInventory.CanAdd(_dropItem)) return;

            // [TR] Eşyayı kendi havuzundan (Pool) çeker.
            // [NOT] ItemDefinition içinde 'Pool' değişkeni olduğundan emin olun.
            var item = _dropItem.Pool.Get();
            if (item != null)
            {
                // [TR] Eşyayı küpün pozisyonuna yerleştirir.
                item.transform.position = transform.position + (Vector3.up * 0.5f);
                item.gameObject.SetActive(true);
                
                // [TR] Eşyayı envantere ekler. Bu, sırtına uçma animasyonunu başlatır.
                _playerInventory.Add(item);
            }
        }
    }
}