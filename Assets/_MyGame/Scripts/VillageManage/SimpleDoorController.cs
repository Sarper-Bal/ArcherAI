using UnityEngine;
using DG.Tweening; // DOTween kütüphanesi şart

namespace IndianOceanAssets.Engine2_5D.Gameplay
{
    public class SimpleDoorController : MonoBehaviour
    {
        [Header("Hareket Ayarları")]
        [Tooltip("Dönecek olan kapı kanadı objesi.")]
        [SerializeField] private Transform _doorWing;

        [Tooltip("Kapalı haldeki açı (Genelde 0,0,0).")]
        [SerializeField] private Vector3 _closedAngle = Vector3.zero;

        [Tooltip("Açık haldeki açı (Örn: 0, 90, 0).")]
        [SerializeField] private Vector3 _openAngle = new Vector3(0, 90, 0);

        [Tooltip("Açılma/Kapanma süresi (Saniye).")]
        [SerializeField] private float _duration = 0.5f;

        [Header("Engel Ayarları (Opsiyonel)")]
        [Tooltip("Eğer kapının üzerinde collider yoksa ve ayrı bir engel collider'ı varsa buraya ata.")]
        [SerializeField] private Collider _staticBlocker;

        // Performans için animasyon referansını tutuyoruz
        private Tween _currentTween;

        public void OpenDoor()
        {
            // Varsa eski hareketi durdur (Çakışmayı önler)
            if (_currentTween != null) _currentTween.Kill();

            // Ekstra bir engel collider varsa kapat
            if (_staticBlocker != null) _staticBlocker.enabled = false;

            // DOTween ile döndür (Local Rotation kullanıyoruz ki kapıyı taşırsan bozulmasın)
            _currentTween = _doorWing.DOLocalRotate(_openAngle, _duration)
                .SetEase(Ease.OutQuad); // Yumuşak açılış
        }

        public void CloseDoor()
        {
            if (_currentTween != null) _currentTween.Kill();

            // Kapıyı kapat
            _currentTween = _doorWing.DOLocalRotate(_closedAngle, _duration)
                .SetEase(Ease.InQuad) // Yumuşak kapanış
                .OnComplete(() => 
                {
                    // Tamamen kapandığında engeli geri aç
                    if (_staticBlocker != null) _staticBlocker.enabled = true;
                });
        }
    }
}