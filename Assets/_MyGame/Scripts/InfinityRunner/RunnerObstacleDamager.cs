using UnityEngine;
using IndianOceanAssets.Engine2_5D; // Health scriptine erişim için

namespace IndianOceanAssets.Engine2_5D.InfinityRunner
{
    public class RunnerObstacleDamager : MonoBehaviour
    {
        [Header("🔥 Hasar Ayarları")]
        [Tooltip("Oyuncuya ne kadar hasar versin?")]
        [SerializeField] private float _damageAmount = 20f;

        [Header("💥 Çarpışma Ayarları")]
        [Tooltip("Oyuncu çarpınca bu engel yok olsun mu? (Genelde Evet)")]
        [SerializeField] private bool _destroyOnHit = true;

        [Tooltip("Sadece 'Player' etiketli objeye hasar verir.")]
        [SerializeField] private string _targetTag = "Player";

        // Unity'nin Fizik Motoru (PhysX) trigger olaylarını burada yakalar
        private void OnTriggerEnter(Collider other)
        {
            // 1. Etiket Kontrolü (Hız için önce buna bakarız)
            if (!other.CompareTag(_targetTag)) return;

            // 2. Can Scriptini Bul
            // Collider bazen karakterin kolunda/bacağında olabilir, bu yüzden 'GetComponentInParent' ile gövdeyi de ararız.
            Health targetHealth = other.GetComponent<Health>();
            if (targetHealth == null) targetHealth = other.GetComponentInParent<Health>();

            // 3. Hasar Ver
            if (targetHealth != null && !targetHealth.IsDead)
            {
                Debug.Log($"💥 Engel Çarptı! Verilen Hasar: {_damageAmount}");
                
                targetHealth.TakeDamage(_damageAmount);

                // 4. Görsel Temizlik
                if (_destroyOnHit)
                {
                    // Efekt patlatmak istersen buraya ekleyebiliriz.
                    // Şimdilik sadece objeyi gizliyoruz (Pooling kullandığımız için Destroy etmiyoruz)
                    gameObject.SetActive(false);
                }
            }
        }
    }
}