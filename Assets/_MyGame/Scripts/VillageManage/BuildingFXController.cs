using UnityEngine;
using IndianOceanAssets.Engine2_5D; 

namespace ArcadeBridge.MyGame.Visuals
{
    public class BuildingFXController : MonoBehaviour
    {
        [Header("💥 Havuz Bağlantısı")]
        [SerializeField] private ExplosionPool _existingVfxPool;

        [Header("⚙️ Ayarlar")]
        [SerializeField] private Vector3 _offset = new Vector3(0, 2f, 0);

        public void PlayLevelUpFX()
        {
            if (_existingVfxPool == null) return;

            // 1. Efekti havuzdan al
            var effect = _existingVfxPool.Get();

            // 2. Yerini ayarla
            effect.transform.position = transform.position + _offset;
            effect.transform.rotation = Quaternion.identity;

            // 3. [EKSİK OLAN KRİTİK SATIR]
            // Efekte havuz referansını veriyoruz. 
            // Bunu demezsen efekt kime geri döneceğini (Release) bilemez.
            effect.Initialize(_existingVfxPool);
        }
    }
}