using UnityEngine;
using System.Collections.Generic;
using IndianOceanAssets.Engine2_5D.World;

namespace IndianOceanAssets.Engine2_5D.Data
{
    [System.Serializable]
    public struct ManualRoadEntry
    {
        public int SequenceIndex; 
        public RoadSegment Prefab;
    }

    [CreateAssetMenu(fileName = "NewRoadLevelData", menuName = "Indian Ocean/Runner/Road Level Data")]
    public class RoadLevelData : ScriptableObject
    {
        [Header("🚀 Hız ve Zorluk Ayarları")]
        [Tooltip("Bölümün başladığı ilk hız.")]
        public float MinScrollSpeed = 10.0f;

        [Tooltip("Bölümün zamanla ulaşacağı en yüksek hız.")]
        public float MaxScrollSpeed = 25.0f;

        [Tooltip("Maksimum hıza kaç saniyede çıkılacak?")]
        public float AccelerationDuration = 60.0f;

        [Header("⚙️ Havuz Ayarları")]
        public int PoolSize = 7;
        public float RecycleThreshold = 20f;

        [Header("🎲 Yol İçerikleri")]
        public List<RoadSegment> RandomRoadPrefabs = new List<RoadSegment>();
        public List<ManualRoadEntry> ManualSchedule = new List<ManualRoadEntry>();

        public RoadSegment GetPrefabForIndex(int index)
        {
            foreach (var entry in ManualSchedule)
            {
                if (entry.SequenceIndex == index) return entry.Prefab;
            }

            if (RandomRoadPrefabs.Count > 0)
            {
                return RandomRoadPrefabs[Random.Range(0, RandomRoadPrefabs.Count)];
            }
            return null;
        }
    }
}