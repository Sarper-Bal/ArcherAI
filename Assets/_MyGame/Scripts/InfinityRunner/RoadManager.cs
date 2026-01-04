using UnityEngine;
using System.Collections.Generic;
using IndianOceanAssets.Engine2_5D.World;
using IndianOceanAssets.Engine2_5D.Data; // Veri scriptini tanısın

namespace IndianOceanAssets.Engine2_5D.Managers
{
    public class RoadManager : MonoBehaviour
    {
        [Header("📁 Bölüm Verisi")]
        [Tooltip("Bu sahnenin yol ayarlarını içeren data dosyasını buraya sürükle.")]
        [SerializeField] private RoadLevelData _levelData;

        [Header("🔗 Bağlantılar")]
        [SerializeField] private Transform _dollyTransform;

        // Sahnedeki aktif yollar
        private List<RoadSegment> _activeSegments = new List<RoadSegment>();
        
        // Pasif Havuz (Multi-Dictionary Pooling)
        private Dictionary<string, Queue<RoadSegment>> _inactivePools = new Dictionary<string, Queue<RoadSegment>>();

        private Transform _transform;
        private int _totalSegmentsGenerated = 0; 
        private Vector3 _nextSpawnPosition;

        private void Start()
        {
            _transform = transform;
            InitializeRoad();
        }

        private void InitializeRoad()
        {
            // 1. Veri Kontrolü
            if (_levelData == null)
            {
                Debug.LogError("❌ RoadManager: Level Data atanmamış! Lütfen bir RoadLevelData dosyası oluşturup atayın.");
                return;
            }
            if (_levelData.RandomRoadPrefabs.Count == 0)
            {
                Debug.LogError("❌ RoadManager: Level Data içinde hiç rastgele yol prefabı yok!");
                return;
            }

            // 2. Temizlik ve Hazırlık
            _nextSpawnPosition = Vector3.zero;
            _activeSegments.Clear();
            _inactivePools.Clear();
            _totalSegmentsGenerated = 0;

            // 3. İlk Havuzlama
            for (int i = 0; i < _levelData.PoolSize; i++)
            {
                CreateNextSegment();
            }
        }

        private void Update()
        {
            if (_activeSegments.Count == 0 || _dollyTransform == null) return;

            RoadSegment firstSeg = _activeSegments[0];

            // Veriden gelen eşik değerini kullanıyoruz
            if (_dollyTransform.position.z > firstSeg.GetEndPosition().z + _levelData.RecycleThreshold)
            {
                RecycleSegment();
            }
        }

        private void CreateNextSegment()
        {
            // Veri dosyasından sıradaki prefabı istiyoruz (Logic orada)
            RoadSegment targetPrefab = _levelData.GetPrefabForIndex(_totalSegmentsGenerated);
            
            if (targetPrefab == null) return; // Güvenlik

            string prefabKey = targetPrefab.name;
            RoadSegment segmentToUse = null;

            // --- SMART POOLING ---
            // Havuzda bu isimde (Örn: ForestRoad) yatan bir parça var mı?
            if (_inactivePools.ContainsKey(prefabKey) && _inactivePools[prefabKey].Count > 0)
            {
                segmentToUse = _inactivePools[prefabKey].Dequeue();
                segmentToUse.gameObject.SetActive(true);
            }
            else
            {
                // Yoksa yeni üret
                segmentToUse = Instantiate(targetPrefab, _transform);
                segmentToUse.name = targetPrefab.name; // "(Clone)" yazısını engelle
            }

            // Yerleştir
            segmentToUse.transform.position = _nextSpawnPosition;
            segmentToUse.ResetObstacles(); // Karıştır

            // Listeye al
            _activeSegments.Add(segmentToUse);
            _nextSpawnPosition = segmentToUse.GetEndPosition();
            
            _totalSegmentsGenerated++;
        }

        private void RecycleSegment()
        {
            RoadSegment oldSegment = _activeSegments[0];
            _activeSegments.RemoveAt(0);

            // Eski parçayı pasif havuza kaldır (Destroy Etme!)
            string key = oldSegment.name;
            
            if (!_inactivePools.ContainsKey(key))
            {
                _inactivePools[key] = new Queue<RoadSegment>();
            }
            
            oldSegment.gameObject.SetActive(false);
            _inactivePools[key].Enqueue(oldSegment);

            // Yeni parçayı getir
            CreateNextSegment();
        }// Dışarıdan Level Data enjekte etmek için
public void SetLevelData(RoadLevelData data)
{
    _levelData = data;
}
    }
}