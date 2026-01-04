using UnityEngine;

namespace ArcadeBridge.MyGame.Tutorial
{
    /// <summary>
    /// [TR] Tutorial okunun animasyonunu ve konumunu yöneten script.
    /// Hedefin üzerinde "bounce" (zıplama) efekti yapar.
    /// </summary>
    public class TutorialPointer : MonoBehaviour
    {
        [Header("🎥 Animasyon Ayarları")]
        [SerializeField] private float _floatSpeed = 2.0f; // Zıplama hızı
        [SerializeField] private float _floatHeight = 0.5f; // Zıplama yüksekliği
        [SerializeField] private float _rotationSpeed = 50.0f; // Dönme hızı
        
        [Header("📏 Konum Ayarı")]
        [Tooltip("Hedefin ne kadar üzerinde duracak?")]
        [SerializeField] private Vector3 _offset = new Vector3(0, 2f, 0);

        private Transform _currentTarget;
        private Vector3 _startPos;

        private void Update()
        {
            if (_currentTarget == null) return;

            // 1. Hedefin pozisyonunu takip et
            Vector3 targetPos = _currentTarget.position + _offset;

            // 2. Animasyon (Yukarı-Aşağı süzülme)
            float newY = targetPos.y + (Mathf.Sin(Time.time * _floatSpeed) * _floatHeight);
            
            // 3. Konumu uygula
            transform.position = new Vector3(targetPos.x, newY, targetPos.z);

            // 4. Kendi etrafında dön (Opsiyonel - Daha dikkat çekici yapar)
            transform.Rotate(Vector3.up, _rotationSpeed * Time.deltaTime);
        }

        /// <summary>
        /// [TR] Oku belirli bir hedefin üzerinde gösterir.
        /// </summary>
        public void ShowAt(Transform target)
        {
            _currentTarget = target;
            gameObject.SetActive(true);
        }

        /// <summary>
        /// [TR] Oku gizler.
        /// </summary>
        public void Hide()
        {
            _currentTarget = null;
            gameObject.SetActive(false);
        }
    }
}