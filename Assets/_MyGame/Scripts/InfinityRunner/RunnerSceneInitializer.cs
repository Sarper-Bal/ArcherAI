using UnityEngine;
using IndianOceanAssets.Engine2_5D.Managers;
using IndianOceanAssets.Engine2_5D.Data;

namespace IndianOceanAssets.Engine2_5D.InfinityRunner
{
    // Bu script diğerlerinden ÖNCE çalışır (-100)
    [DefaultExecutionOrder(-100)] 
    public class RunnerSceneInitializer : MonoBehaviour
    {
        [SerializeField] private RunnerGameController _gameController;
        [SerializeField] private RoadManager _roadManager;

        private void Awake()
        {
            // 1. SceneTravelManager'ın cebindeki veriyi al
            RoadLevelData incomingData = SceneTravelManager.PendingLevelData;

            if (incomingData != null)
            {
                // 2. Veriyi Managerlara Dağıt
                if (_gameController != null) _gameController.SetLevelData(incomingData);
                if (_roadManager != null) _roadManager.SetLevelData(incomingData);
                
                // 3. Veriyi Temizle (Artık ihtiyacımız yok)
                SceneTravelManager.ClearPendingData();
            }
        }
    }
}