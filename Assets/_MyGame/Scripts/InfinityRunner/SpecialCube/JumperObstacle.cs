using UnityEngine;
using DG.Tweening; // DOTween Kütüphanesi

namespace IndianOceanAssets.Engine2_5D.InfinityRunner
{
    public class JumperObstacle : MonoBehaviour
    {
        [Header("🦘 Zıplama Ayarları")]
        [Tooltip("Küp ne kadar yükseğe zıplasın? (Metre)")]
        [SerializeField] private float _jumpHeight = 2.0f;

        [Tooltip("Bir zıplama (yukarı çıkış) ne kadar sürsün?")]
        [SerializeField] private float _jumpDuration = 0.5f;

        [Tooltip("Zıplama eğrisi. 'OutQuad' yerçekimi hissi verir.")]
        [SerializeField] private Ease _jumpEase = Ease.OutQuad;

        private Vector3 _initialLocalPos;

        private void Awake()
        {
            // Orijinal pozisyonu değil, Start anındaki durumu referans alacağız.
            // Ancak Pooling olduğu için asıl kayıt OnEnable'da yapılır.
        }

        private void OnEnable()
        {
            // 1. Havuzdan çıktığı anki yerel pozisyonunu kaydet (Zemin hizası)
            _initialLocalPos = transform.localPosition;

            // 2. DOTween ile Animasyonu Başlat
            // SetLoops(-1, LoopType.Yoyo) -> Sonsuza kadar git-gel yap demektir.
            transform.DOLocalMoveY(_initialLocalPos.y + _jumpHeight, _jumpDuration)
                .SetEase(_jumpEase)
                .SetLoops(-1, LoopType.Yoyo)
                .SetLink(gameObject); // Güvenlik: Obje yok olursa tween de ölür.
        }

        private void OnDisable()
        {
            // 3. Havuza geri dönerken Tween'i öldür ve pozisyonu sıfırla
            transform.DOKill(); // Bu obje üzerindeki tüm hareketleri durdur
            transform.localPosition = _initialLocalPos; // Yere geri bas
        }
    }
}