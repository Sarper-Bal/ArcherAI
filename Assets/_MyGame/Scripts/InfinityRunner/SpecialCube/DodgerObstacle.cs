using UnityEngine;
using DG.Tweening; // DOTween Şart

namespace IndianOceanAssets.Engine2_5D.InfinityRunner
{
    public class DodgerObstacle : MonoBehaviour
    {
        [Header("💃 Hareket Ayarları")]
        [Tooltip("Sağa ve Sola ne kadar kaysın? (Metre)")]
        [SerializeField] private float _moveDistance = 2.0f;

        [Tooltip("Bir uçtan diğer uca gitmesi kaç saniye sürsün?")]
        [SerializeField] private float _moveDuration = 1.0f;

        [Tooltip("Hareketin yumuşaklığı. 'InOutSine' en doğal salınımı verir.")]
        [SerializeField] private Ease _movementEase = Ease.InOutSine;

        // Küpün havuzdan çıktığı andaki orijinal pozisyonu
        private float _initialLocalX;

        private void OnEnable()
        {
            // 1. Başlangıç X pozisyonunu kaydet (Yolun ortasına göre)
            _initialLocalX = transform.localPosition.x;

            // 2. Hareketi Başlat
            // Önce sağa git, sonra Yoyo (git-gel) yap
            transform.DOLocalMoveX(_initialLocalX + _moveDistance, _moveDuration)
                .SetEase(_movementEase)
                .SetLoops(-1, LoopType.Yoyo) // Sonsuz döngü
                .SetLink(gameObject); // Obje yok olursa tween de silinsin
        }

        private void OnDisable()
        {
            // 3. Havuza dönerken temizlik yap
            transform.DOKill(); // Tüm hareketleri durdur
            
            // Pozisyonu sıfırla ki bir sonraki kullanımda kaymış başlamasın
            Vector3 resetPos = transform.localPosition;
            resetPos.x = _initialLocalX;
            transform.localPosition = resetPos;
        }
    }
}