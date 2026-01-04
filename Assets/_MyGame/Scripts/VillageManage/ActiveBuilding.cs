using UnityEngine;
using System.Collections.Generic;
using ArcadeBridge.ArcadeIdleEngine.Data.Variables; 

namespace IndianOceanAssets.Engine2_5D.VillageManage
{
    /// <summary>
    /// [TR] Köy seviyesini sürekli izler ve belirtilen seviyelerde objeyi açar.
    /// [TR] Düzeltme: Event erişim hatası giderildi, "Dirty Check" deseni uygulandı.
    /// </summary>
    public class ActiveBuilding : MonoBehaviour
    {
        [Header("🔗 Veri Kaynağı")]
        [Tooltip("Köyün seviyesini tutan IntVariable dosyası.")]
        [SerializeField] private IntVariable _villageLevelContext;

        [Header("🎯 Hedef Obje")]
        [Tooltip("Açılıp kapanacak olan görsel obje.")]
        [SerializeField] private GameObject _targetObject;

        [Header("⚙️ Ayarlar")]
        [Tooltip("Bu yapı hangi seviyelerde AÇIK kalmalı? (Örn: 2, 3, 4)")]
        [SerializeField] private List<int> _activeOnLevels;

        // Performans için: Değişikliği hatırlayan değişken
        private int _cachedLevel = -1;

        private void Start()
        {
            // Oyun başladığında durumu anında eşle
            CheckAndSetState();
        }

        private void Update()
        {
            if (_villageLevelContext == null) return;

            // [PERFORMANS OPTİMİZASYONU]
            // Her karede sadece iki sayıyı kıyaslıyoruz. Bu işlem işlemciyi yormaz.
            // Eğer değer aynıysa (ki %99.9 aynıdır), aşağıdaki kodlar çalışmaz.
            if (_villageLevelContext.RuntimeValue != _cachedLevel)
            {
                // Sadece değer değiştiği karede burası çalışır
                CheckAndSetState();
            }
        }

        /// <summary>
        /// [TR] Mantık kontrolü ve açma/kapama işlemi.
        /// </summary>
        public void CheckAndSetState()
        {
            if (_villageLevelContext == null || _targetObject == null) return;

            // 1. Güncel değeri al ve hafızaya kaydet
            int currentLevel = _villageLevelContext.RuntimeValue;
            _cachedLevel = currentLevel;

            // 2. Bu seviye listemizde var mı?
            bool shouldBeActive = _activeOnLevels.Contains(currentLevel);

            // 3. Durum değişikliği varsa uygula (Gereksiz SetActive'den kaçın)
            if (_targetObject.activeSelf != shouldBeActive)
            {
                _targetObject.SetActive(shouldBeActive);
            }
        }
        
        // Editörde sağ tıklayıp test etmek istersen
        [ContextMenu("Durumu Zorla Güncelle")]
        public void ForceUpdate()
        {
            CheckAndSetState();
        }
    }
}