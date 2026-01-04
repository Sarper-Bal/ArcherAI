using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using ArcadeBridge.ArcadeIdleEngine.Data.Variables;

namespace ArcadeBridge.MyGame.Tutorial
{
    public class TutorialDirector : MonoBehaviour
    {
        [System.Serializable]
        public struct TutorialStep
        {
            [Header("🎯 Hedef")]
            public Transform TargetObject;

            [Header("✅ Tamamlanma Koşulu")]
            public IntVariable ConditionVariable;
            public int RequiredValue;

            public string LogMessage;
        }

        [Header("🔗 Bağlantılar")]
        [SerializeField] private TutorialPointer _pointerPrefab;
        
        [Header("📝 Adımlar")]
        [SerializeField] private List<TutorialStep> _steps;

        private TutorialPointer _pointerInstance;
        private int _currentStepIndex = 0;
        private bool _isTutorialActive = false;

        private IEnumerator Start()
        {
            // 1. ÖNCE KONTROL: Tutorial daha önce bitmiş mi?
            // Eğer bitmişse bu objeyi hemen yok et, kaynak harcamasın.
            if (CheckIfTutorialAlreadyFinished())
            {
                Debug.Log("🎓 Tutorial zaten tamamlanmış. Sistem kendini yok ediyor (Optimizasyon).");
                Destroy(gameObject);
                yield break; // Coroutine'i durdur
            }

            // Oyunun yüklenmesi için kısa bir bekleme (Objelerin Awake'i çalışsın)
            yield return new WaitForSeconds(1.0f);

            // 2. Ok İşaretçisini Oluştur
            if (_pointerPrefab != null)
            {
                _pointerInstance = Instantiate(_pointerPrefab, transform);
                _pointerInstance.Hide();
            }

            // 3. Kaldığımız yeri bul
            FindStartingStep();

            // 4. Döngüyü başlat
            if (_isTutorialActive)
            {
                StartCoroutine(CheckLoop());
            }
        }

        private bool CheckIfTutorialAlreadyFinished()
        {
            // Tüm adımların şartı sağlanmışsa tutorial bitmiştir.
            foreach (var step in _steps)
            {
                if (!IsConditionMet(step)) return false; // En az biri yapılmamış
            }
            return true; // Hepsi yapılmış
        }

        private void FindStartingStep()
        {
            for (int i = 0; i < _steps.Count; i++)
            {
                if (!IsConditionMet(_steps[i]))
                {
                    _currentStepIndex = i;
                    _isTutorialActive = true;
                    ShowCurrentStep();
                    return;
                }
            }
            
            // Eğer buraya geldiysek hepsi bitmiş demektir.
            FinishTutorial();
        }

        private IEnumerator CheckLoop()
        {
            // Saniyede sadece 2 kere kontrol et (Maksimum Performans)
            // Update() kullanmıyoruz.
            WaitForSeconds wait = new WaitForSeconds(0.5f);

            while (_isTutorialActive && _currentStepIndex < _steps.Count)
            {
                TutorialStep currentStep = _steps[_currentStepIndex];

                // Hedef obje sahnede aktif mi?
                bool isTargetActive = currentStep.TargetObject != null && 
                                      currentStep.TargetObject.gameObject.activeInHierarchy;

                if (!isTargetActive)
                {
                    _pointerInstance.Hide();
                }
                else
                {
                    // Ok gizliyse göster
                    if (!_pointerInstance.gameObject.activeSelf) 
                        _pointerInstance.ShowAt(currentStep.TargetObject);
                }

                // Şart sağlandı mı?
                if (IsConditionMet(currentStep))
                {
                    CompleteStep();
                }

                yield return wait;
            }
        }

        private bool IsConditionMet(TutorialStep step)
        {
            if (step.ConditionVariable == null) return true;
            return step.ConditionVariable.RuntimeValue >= step.RequiredValue;
        }

        private void CompleteStep()
        {
            Debug.Log($"✅ Tutorial Adımı Tamamlandı: {_steps[_currentStepIndex].LogMessage}");
            
            _currentStepIndex++;

            if (_currentStepIndex < _steps.Count)
            {
                ShowCurrentStep();
            }
            else
            {
                FinishTutorial();
            }
        }

        private void ShowCurrentStep()
        {
            TutorialStep step = _steps[_currentStepIndex];
            
            if (step.TargetObject != null && step.TargetObject.gameObject.activeInHierarchy)
            {
                _pointerInstance.ShowAt(step.TargetObject);
            }
            else
            {
                _pointerInstance.Hide();
            }
        }

        private void FinishTutorial()
        {
            _isTutorialActive = false;
            
            // [OPTİMİZASYON]
            // Tutorial bitti. Artık bu scripte ve objeye ihtiyacımız yok.
            // Kendini yok ederek CPU ve RAM'den düşer.
            Debug.Log("🎉 TUTORIAL TAMAMLANDI! Sistem kapatılıyor.");
            
            if (_pointerInstance != null) Destroy(_pointerInstance.gameObject);
            Destroy(gameObject);
        }
    }
}