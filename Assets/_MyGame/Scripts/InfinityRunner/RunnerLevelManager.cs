using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using ArcadeBridge.ArcadeIdleEngine.Data.Variables; // Kaynak (Gem) takibi için
using IndianOceanAssets.Engine2_5D.Managers;        // RunnerGameController'ı durdurmak için
using IndianOceanAssets.Engine2_5D;                 // Health scripti için (Namespace farklıysa düzeltiriz)

namespace IndianOceanAssets.Engine2_5D.InfinityRunner
{
    public class RunnerLevelManager : MonoBehaviour
    {
        [Header("🎯 Bitiş Şartları")]
        [Tooltip("Cephane olarak kullanılan kaynak (Örn: Blue Gem). 0 olunca oyun biter.")]
        [SerializeField] private IntVariable _ammoResource;

        [Tooltip("Oyuncunun Can Scripti (Otomatik bulur ama elle de verebilirsin).")]
        [SerializeField] private Health _playerHealth;

        [Header("🏠 Dönüş Ayarları")]
        [Tooltip("Oyun bitince dönülecek Sahne (Köy sahnesinin adı).")]
        [SerializeField] private string _villageSceneName = "Village"; 

        [Tooltip("Oyun bittikten sonra köye dönmeden önce kaç saniye beklesin?")]
        [SerializeField] private float _delayBeforeReturn = 2.0f;

        [Header("🎮 Sistem Bağlantıları")]
        [Tooltip("Oyun bitince durdurulacak Runner Kontrolcüsü.")]
        [SerializeField] private RunnerGameController _runnerController;

        // Oyunun bittiğini tekrar tekrar tetiklememek için bayrak
        private bool _isGameOver = false;

        private void Start()
        {
            // Eğer atanmadıysa otomatik bul
            if (_playerHealth == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) _playerHealth = player.GetComponent<Health>();
            }

            if (_runnerController == null)
            {
                _runnerController = FindObjectOfType<RunnerGameController>();
            }
        }

        private void Update()
        {
            if (_isGameOver) return; // Oyun zaten bittiyse işlem yapma

            CheckGameEndConditions();
        }

        private void CheckGameEndConditions()
        {
            // 1. ŞART: Cephane Bitti mi?
            // (RuntimeValue ArcadeIdleEngine standardıdır)
            if (_ammoResource != null && _ammoResource.RuntimeValue <= 0)
            {
                FinishGame("⚠️ Cephane Tükendi! Geri çekiliyoruz...");
            }

            // 2. ŞART: Oyuncu Öldü mü?
            if (_playerHealth != null && _playerHealth.IsDead)
            {
                FinishGame("💀 Oyuncu düştü! Operasyon başarısız.");
            }
        }

        private void FinishGame(string reason)
        {
            _isGameOver = true;
            Debug.Log($"🏁 OYUN BİTTİ: {reason}");

            // 1. Oyunu Durdur (Hareket Kesilir)
            if (_runnerController != null)
            {
                _runnerController.enabled = false; // Scripti kapatarak hareketi kes
            }

            // 2. Köye Dönüş Sürecini Başlat
            StartCoroutine(ReturnToVillageRoutine());
        }

        private IEnumerator ReturnToVillageRoutine()
        {
            // Biraz bekle (Oyuncu hatasını anlasın veya ölüm animasyonunu izlesin)
            yield return new WaitForSeconds(_delayBeforeReturn);

            if (_ammoResource != null)
            {
                Debug.Log("🧹 Köye dönülüyor, cephane kaynağı sıfırlanıyor...");
                _ammoResource.RuntimeValue = 0; // Kaynağın değerini 0'a eşitler.
            }

            // Sahneyi Yükle
            Debug.Log($"🔙 Sahne Yükleniyor: {_villageSceneName}");
            SceneManager.LoadScene(_villageSceneName);
        }
    }
}