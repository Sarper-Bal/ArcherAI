using UnityEngine;
using IndianOceanAssets.Engine2_5D; // Health scripti için

namespace IndianOceanAssets.Engine2_5D.InfinityRunner
{
    public class ExplosiveObstacle : MonoBehaviour
    {
        [Header("💥 Patlama Ayarları")]
        [SerializeField] private float _explosionRadius = 5.0f;
        [SerializeField] private float _explosionDamage = 100f;
        [SerializeField] private LayerMask _targetLayer; // Sadece 'Enemy' veya 'Obstacle' layerını seç!

        // [OPTİMİZASYON] Sabit bellek alanı (Buffer). 
        // Her patlamada yeni dizi yaratılmaz, RAM korunur.
        private readonly Collider[] _hitBuffer = new Collider[10];

        private Health _myHealth;

        private void Awake()
        {
            _myHealth = GetComponent<Health>();
        }

        private void OnEnable()
        {
            if (_myHealth != null) _myHealth.OnDeath += Explode;
        }

        private void OnDisable()
        {
            if (_myHealth != null) _myHealth.OnDeath -= Explode;
        }

        private void Explode()
        {
            // Physics.OverlapSphereNonAlloc kullanımı Çöp (Garbage) üretmez.
            int hitCount = Physics.OverlapSphereNonAlloc(transform.position, _explosionRadius, _hitBuffer, _targetLayer);

            for (int i = 0; i < hitCount; i++)
            {
                Collider hit = _hitBuffer[i];

                // Kendi kendini tekrar vurma
                if (hit.gameObject == gameObject) continue;

                // [GÜVENLİK] Player layer seçilse bile kodla koruma altına al
                if (hit.CompareTag("Player")) continue;

                // Can scriptini bul (Önce kendisinde, yoksa babasında)
                Health targetHealth = hit.GetComponent<Health>();
                if (targetHealth == null) targetHealth = hit.GetComponentInParent<Health>();

                // Sadece yaşayanlara hasar ver (Sonsuz döngüyü engeller)
                if (targetHealth != null && !targetHealth.IsDead)
                {
                    targetHealth.TakeDamage(_explosionDamage);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _explosionRadius);
        }
    }
}