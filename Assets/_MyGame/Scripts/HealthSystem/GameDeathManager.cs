using UnityEngine;
using System.Collections;
using IndianOceanAssets.Engine2_5D; // Health scripti için
using ArcadeBridge.ArcadeIdleEngine.Data.Variables; // IntVariable için
using ArcadeBridge.ArcadeIdleEngine.Storage; // Inventory sistemi için
using ArcadeBridge.ArcadeIdleEngine.Actors; // Hareket sistemi için
using ArcadeBridge.ArcadeIdleEngine.Items; // Item sınıfı için
using DG.Tweening; // [EKLENDI] DOTween komutlarını kullanmak için şart!

public class GameDeathManager : MonoBehaviour
{
    [Header("Hedef Ayarları")]
    [Tooltip("Öldüğünü takip edeceğimiz oyuncu.")]
    [SerializeField] private GameObject _playerObject;
    
    [Tooltip("Oyuncunun yeniden doğacağı konum.")]
    [SerializeField] private Transform _spawnPoint;

    [Header("Ceza Ayarları")]
    [Tooltip("Ölünce sıfırlanacak global kaynak (Örn: Blue Gem).")]
    [SerializeField] private IntVariable _resourceToReset;

    [Header("Zamanlama")]
    [Tooltip("Öldükten kaç saniye sonra yeniden doğsun?")]
    [SerializeField] private float _respawnDelay = 2.0f;

    private Health _playerHealth;
    private CharacterController _characterController;
    private ArcadeIdleMover _playerMover;
    private Inventory _playerInventory;
    private Rigidbody _playerRigidbody;

    private void Awake()
    {
        if (_playerObject != null)
        {
            _playerHealth = _playerObject.GetComponent<Health>();
            _characterController = _playerObject.GetComponent<CharacterController>();
            _playerMover = _playerObject.GetComponent<ArcadeIdleMover>();
            _playerInventory = _playerObject.GetComponent<Inventory>();
            _playerRigidbody = _playerObject.GetComponent<Rigidbody>();
        }
        else
        {
            Debug.LogError("GameDeathManager: Player Object atanmamış!");
        }
    }

    private void OnEnable()
    {
        if (_playerHealth != null)
        {
            _playerHealth.OnDeath += HandlePlayerDeath;
        }
    }

    private void OnDisable()
    {
        if (_playerHealth != null)
        {
            _playerHealth.OnDeath -= HandlePlayerDeath;
        }
    }

    private void HandlePlayerDeath()
    {
        StartCoroutine(RespawnSequence());
    }

    private IEnumerator RespawnSequence()
    {
        // 1. HER ŞEYİ DURDUR
        if (_playerMover != null) _playerMover.enabled = false;
        if (_characterController != null) _characterController.enabled = false;
        
        if (_playerRigidbody != null)
        {
            _playerRigidbody.linearVelocity = Vector3.zero;
            _playerRigidbody.angularVelocity = Vector3.zero;
            _playerRigidbody.isKinematic = true;
        }

        // 2. BEKLEME SÜRESİ
        yield return new WaitForSeconds(_respawnDelay);

        // 3. ENVANTERİ TEMİZLE (DOTween Hata Düzeltmesi burada yapıldı)
        if (_playerInventory != null)
        {
            ClearInventory();
        }

        // 4. GLOBAL KAYNAĞI SIFIRLA
        if (_resourceToReset != null)
        {
            _resourceToReset.RuntimeValue = 0;
        }

        // 5. IŞINLAMA (TELEPORT)
        if (_spawnPoint != null)
        {
            _playerObject.transform.position = _spawnPoint.position;
            _playerObject.transform.rotation = _spawnPoint.rotation;
            Physics.SyncTransforms(); 
        }

        // 6. CANI FULLE VE GÖRÜNÜR YAP
        if (_playerHealth != null)
        {
            _playerHealth.ResetHealth();
            _playerObject.SetActive(true);
        }

        // 7. SİSTEMLERİ GERİ AÇ
        yield return new WaitForEndOfFrame();

        if (_resourceToReset != null && _resourceToReset.RuntimeValue < 0)
        {
            _resourceToReset.RuntimeValue = 0;
        }

        if (_characterController != null) _characterController.enabled = true;
        
        if (_playerRigidbody != null)
        {
            _playerRigidbody.isKinematic = false;
        }

        yield return null; 
        
        if (_playerMover != null)
        {
            _playerMover.enabled = true;
        }
        
        Debug.Log("Respawn tamamlandı.");
    }

    private void ClearInventory()
    {
        Item tempItem;

        // Görünür Eşyalar
        while (!_playerInventory.IsVisibleEmpty)
        {
            if (_playerInventory.TryRemoveLastVisibleItem(out tempItem))
            {
                if(tempItem != null)
                {
                    // [ÖNEMLİ DOTWEEN DÜZELTMESİ]
                    // Objeyi yok etmeden önce üzerindeki veya çocuklarındaki tüm animasyonları öldür.
                    tempItem.transform.DOKill(); 
                    
                    Destroy(tempItem.gameObject);
                }
            }
            else break;
        }

        // Görünmez Eşyalar
        while (!_playerInventory.IsInvisibleEmpty)
        {
            if (_playerInventory.TryRemoveLastInvisibleItem(out tempItem))
            {
                if(tempItem != null)
                {
                    // [ÖNEMLİ DOTWEEN DÜZELTMESİ]
                    tempItem.transform.DOKill();
                    
                    Destroy(tempItem.gameObject);
                }
            }
            else break;
        }
    }
}