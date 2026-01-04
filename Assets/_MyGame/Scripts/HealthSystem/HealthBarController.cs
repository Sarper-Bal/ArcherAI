using UnityEngine;
using UnityEngine.UI; // Image ve UI islemleri icin gerekli
using IndianOceanAssets.Engine2_5D; // Health scriptine erismek icin

public class HealthBarController : MonoBehaviour
{
    [Header("Target Settings")]
    [Tooltip("Canini takip etmek istedigimiz oyuncu veya nesne.")]
    [SerializeField] private Health _targetHealth;

    [Header("UI Settings")]
    [Tooltip("Image Type 'Filled' olarak ayarlanmis UI resmi.")]
    [SerializeField] private Image _healthFillImage;

    private void OnEnable()
    {
        // Script aktif oldugunda event'e abone ol
        if (_targetHealth != null)
        {
            _targetHealth.OnHealthUpdatedForUI += UpdateHealthUI;
            
            // Oyun baslar baslamaz bari guncelle (senkronizasyon icin)
            // Maksimum cani bilmiyorsak gecici olarak current gonderip 1.0 (full) yapariz
            UpdateHealthUI(_targetHealth.CurrentHealth, _targetHealth.CurrentHealth > 0 ? _targetHealth.CurrentHealth : 100);
        }
        else
        {
            Debug.LogWarning("HealthBarController: Target Health atanmamis! Lutfen Inspector'dan Player'i surukleyin.");
        }
    }

    private void OnDisable()
    {
        // Script kapandiginda abonelikten cik (Hata almamak icin sart)
        if (_targetHealth != null)
        {
            _targetHealth.OnHealthUpdatedForUI -= UpdateHealthUI;
        }
    }

    // Health scripti "Can degisti" dediginde bu calisacak
    private void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        if (_healthFillImage != null)
        {
            // 0 ile 1 arasinda bir oran hesapla (Ornek: 75 / 100 = 0.75)
            float fillRatio = currentHealth / maxHealth;

            // Image bileseninin doluluk oranini guncelle
            _healthFillImage.fillAmount = fillRatio;
        }
    }
}