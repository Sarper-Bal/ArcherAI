using UnityEngine;
using UnityEngine.Events;

public class SimpleTriggerEvent : MonoBehaviour
{
    [Header("Ayarlar")]
    [Tooltip("Sadece bu etikete sahip obje girerse çalışır (Genelde 'Player').")]
    [SerializeField] private string _targetTag = "Player";

    [Header("Olaylar")]
    [Tooltip("İçeri girildiğinde tetiklenecek olaylar.")]
    public UnityEvent OnEnterZone;
    public UnityEvent OnExit;

    private void OnTriggerEnter(Collider other)
    {
        // Giren obje bizim hedefimiz mi? (Oyuncu mu?)
        if (other.CompareTag(_targetTag))
        {
            // Olayı çalıştır!
            OnEnterZone?.Invoke();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(_targetTag))
        {
            OnExit?.Invoke(); // İşte burası kapıyı kapatacak!
        }
    }
}