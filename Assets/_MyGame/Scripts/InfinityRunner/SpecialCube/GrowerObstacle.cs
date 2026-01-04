using UnityEngine;
using DG.Tweening;

namespace IndianOceanAssets.Engine2_5D.InfinityRunner
{
    public class GrowerObstacle : MonoBehaviour
    {
        [Header("🎈 Büyüme Ayarları")]
        [Tooltip("Küp orijinal halinin kaç katına çıksın?")]
        [SerializeField] private float _targetScaleMultiplier = 3.0f;

        [Tooltip("Maksimum boyuta ulaşması kaç saniye sürsün?")]
        [SerializeField] private float _growthDuration = 5.0f;

        [Tooltip("Büyüme eğrisi. 'Linear' sabit hızda büyütür.")]
        [SerializeField] private Ease _growthEase = Ease.Linear;

        private Vector3 _initialScale;
        private bool _isInitialized = false;

        private void Awake()
        {
            // Orijinal boyutunu hafızaya al (Sadece oyun başında 1 kere)
            _initialScale = transform.localScale;
            _isInitialized = true;
        }

        private void OnEnable()
        {
            if (!_isInitialized) return;

            // 1. Önce boyutu orijinal haline döndür (Reset)
            transform.localScale = _initialScale;

            // 2. Büyüme animasyonunu başlat
            // Hedef Boyut = Orijinal * Çarpan
            transform.DOScale(_initialScale * _targetScaleMultiplier, _growthDuration)
                .SetEase(_growthEase)
                .SetLink(gameObject);
        }

        private void OnDisable()
        {
            // 3. Havuza dönerken durdur
            transform.DOKill();
            transform.localScale = _initialScale; // Garanti olsun diye tekrar sıfırla
        }
    }
}