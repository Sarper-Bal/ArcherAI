using UnityEngine;
using System.Collections.Generic;

namespace IndianOceanAssets.Engine2_5D.World
{
    // --- SLOT (Küp Kutusu) ---
    [System.Serializable]
    public class ObstacleSlot
    {
        public SimpleObstacle ObstacleRef;

        [Tooltip("0 = Sabit (Yerinden kıpırdamaz)\n1, 2, 3... = Bu gruptakilerle yer değiştirir")]
        public int ShuffleGroupId = 0; 
    }

    // --- SATIR (Ve Yeni Kurallar) ---
    [System.Serializable]
    public class ObstacleRow
    {
        public string RowName = "Row"; // İsim (Sadece görüntü için)
        
        [Header("🎲 Doğuş Ayarları")]
        [Tooltip("Bu satırdan EN AZ kaç tane küp açılsın?")]
        [Min(0)] public int MinSpawnCount = 0;

        [Tooltip("Bu satırdan EN FAZLA kaç tane küp açılsın? (0 bırakırsan hepsi açılır)")]
        [Min(0)] public int MaxSpawnCount = 0; // 0 = Limitsiz (Hepsi)

        [Header("📦 Küpler")]
        public List<ObstacleSlot> Columns = new List<ObstacleSlot>();
    }

    public class RoadSegment : MonoBehaviour
    {
        [SerializeField] private Transform _connectPoint;
        
        [Header("🧩 Grid Ayarları")]
        [Tooltip("Küpleri ve kuralları buradan ayarla.")]
        [SerializeField] private List<ObstacleRow> _obstacleRows = new List<ObstacleRow>();

        // Cache (Hafıza)
        private Dictionary<int, List<SimpleObstacle>> _groupObjects = new Dictionary<int, List<SimpleObstacle>>();
        private Dictionary<int, List<Vector3>> _groupPositions = new Dictionary<int, List<Vector3>>();
        private bool _isInitialized = false;

        private void Awake()
        {
            if (!_isInitialized) InitializeCache();
        }

        private void Start()
        {
            ResetObstacles();
        }

        public Vector3 GetEndPosition()
        {
            if (_connectPoint == null) return transform.position + Vector3.forward * 20f;
            return _connectPoint.position;
        }

        public void ResetObstacles()
        {
            if (!_isInitialized) InitializeCache();

            // ADIM 1: KİM AÇILACAK? (Satır Bazlı Seçim)
            foreach (var row in _obstacleRows)
            {
                ApplyActivationLogic(row);
            }

            // ADIM 2: NEREYE GİDECEK? (Grup Bazlı Karıştırma)
            foreach (var groupID in _groupObjects.Keys)
            {
                ShufflePositionsForGroup(groupID);
            }
        }

        // --- 1. AŞAMA: AKTİVASYON (Maskeleme) ---
        private void ApplyActivationLogic(ObstacleRow row)
        {
            int totalItems = row.Columns.Count;
            if (totalItems == 0) return;

            // A. Kaç tane açılacağını belirle
            int min = Mathf.Clamp(row.MinSpawnCount, 0, totalItems);
            
            // Eğer Max 0 girildiyse, "Hepsi" demektir.
            int max = (row.MaxSpawnCount <= 0) ? totalItems : Mathf.Clamp(row.MaxSpawnCount, min, totalItems);

            int targetActiveCount = Random.Range(min, max + 1); // Random.Range int için (min, max+1) çalışır

            // B. Rastgele seçim için bir liste oluştur (0, 1, 2, 3...)
            List<int> indices = new List<int>();
            for (int i = 0; i < totalItems; i++) indices.Add(i);

            // C. Listeyi karıştır (Hangi indekslerin açılacağını seçmek için)
            ShuffleList(indices);

            // D. Uygula
            for (int i = 0; i < totalItems; i++)
            {
                int slotIndex = indices[i];
                ObstacleSlot slot = row.Columns[slotIndex];

                if (slot.ObstacleRef != null)
                {
                    // Listenin başındaki 'targetActiveCount' kadarını aç, gerisini kapat
                    bool shouldBeActive = i < targetActiveCount;
                    slot.ObstacleRef.gameObject.SetActive(shouldBeActive);
                }
            }
        }

        // --- 2. AŞAMA: POZİSYON KARIŞTIRMA (Sandalye Kapmaca) ---
        private void ShufflePositionsForGroup(int groupID)
        {
            List<SimpleObstacle> members = _groupObjects[groupID];
            List<Vector3> seats = _groupPositions[groupID];

            // Koltukların kopyasını al ve karıştır
            List<Vector3> shuffledSeats = new List<Vector3>(seats);
            ShuffleList(shuffledSeats);

            // Her üyeyi yeni bir koltuğa oturt
            for (int i = 0; i < members.Count; i++)
            {
                members[i].transform.localPosition = shuffledSeats[i];
            }
        }

        private void InitializeCache()
        {
            _groupObjects.Clear();
            _groupPositions.Clear();

            foreach (var row in _obstacleRows)
            {
                foreach (var slot in row.Columns)
                {
                    if (slot.ObstacleRef != null && slot.ShuffleGroupId > 0)
                    {
                        int id = slot.ShuffleGroupId;
                        if (!_groupObjects.ContainsKey(id))
                        {
                            _groupObjects[id] = new List<SimpleObstacle>();
                            _groupPositions[id] = new List<Vector3>();
                        }
                        _groupObjects[id].Add(slot.ObstacleRef);
                        _groupPositions[id].Add(slot.ObstacleRef.transform.localPosition);
                    }
                    else if (slot.ObstacleRef != null)
                    {
                        // Grup 0 (Sabit) olanlar için ekstra işlem yapmıyoruz, 
                        // sadece ApplyActivationLogic tarafından açılıp kapanırlar.
                        // Pozisyonları değişmez.
                    }
                }
            }
            _isInitialized = true;
        }

        // Fisher-Yates Karıştırma Algoritması
        private void ShuffleList<T>(List<T> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                T temp = list[i];
                int r = Random.Range(i, list.Count);
                list[i] = list[r];
                list[r] = temp;
            }
        }// RoadSegment.cs içine eklenecek:

// Manager'ın "Burada engel olmasın" demesi için:
public void DeactivateAllObstacles()
{
    // Eğer initialize edilmediyse (ilk açılışta) cache oluştur
    if (!_isInitialized) InitializeCache();

    // Tüm satır ve sütunları gez, hepsini KAPAT
    foreach (var row in _obstacleRows)
    {
        foreach (var slot in row.Columns)
        {
            if (slot.ObstacleRef != null) 
                slot.ObstacleRef.gameObject.SetActive(false);
        }
    }
}
    }
    
}