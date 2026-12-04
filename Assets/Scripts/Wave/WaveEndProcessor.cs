
using System;
using System.Collections;
using UnityEngine;

public class WaveEndProcessor : MonoBehaviour
{
    public enum ProcessingStage
    {
        None,
        WaitingForResourceCollection,
        WaitingForExperienceProcessing,
        WaitingForCrateSelection,
        Completed
    }

    [Header("References")]
    [SerializeField] private WaveManager waveManager;

    private Coroutine processingCoroutine;
    private ProcessingStage currentStage = ProcessingStage.None;

    private bool isResourceCollectionCompleted;
    private bool isExperienceProcessingCompleted;
    private bool isCrateSelectionCompleted;

    public ProcessingStage CurrentStage => currentStage;

    public event Action OnResourceCollectionRequested;
    public event Action OnResourceCollectionCompleted;
    public event Action OnExperienceProcessingRequested;
    public event Action OnCrateSelectionRequested;

    private void OnEnable()
    {
        if (waveManager == null)
            waveManager = FindFirstObjectByType<WaveManager>();

        if (waveManager == null)
        {
            Debug.LogError(
                "WaveEndProcessor không tìm thấy WaveManager!",
                this
            );
            return;
        }

        waveManager.OnWaveEnded += HandleWaveEnded;
    }

    private void OnDisable()
    {
        if (waveManager != null)
            waveManager.OnWaveEnded -= HandleWaveEnded;

        if (processingCoroutine != null)
        {
            StopCoroutine(processingCoroutine);
            processingCoroutine = null;
        }
    }

    private void HandleWaveEnded(int waveNumber)
    {
        if (processingCoroutine != null)
            return;

        processingCoroutine = StartCoroutine(ProcessWaveEnd());
    }

    private IEnumerator ProcessWaveEnd()
    {
        yield return null;

        // =====================================
        // STAGE 1: RESOURCE COLLECTION
        // =====================================

        currentStage = ProcessingStage.WaitingForResourceCollection;
        isResourceCollectionCompleted = false;

        if (OnResourceCollectionRequested != null)
        {
            OnResourceCollectionRequested.Invoke();

            yield return new WaitUntil(
                () => isResourceCollectionCompleted
            );
        }

        // =====================================
        // STAGE 2: EXPERIENCE PROCESSING
        // =====================================

        currentStage = ProcessingStage.WaitingForExperienceProcessing;
        isExperienceProcessingCompleted = false;

        if (OnExperienceProcessingRequested != null)
        {
            OnExperienceProcessingRequested.Invoke();

            yield return new WaitUntil(
                () => isExperienceProcessingCompleted
            );
        }

        // =====================================
        // STAGE 3: CRATE SELECTION
        // =====================================

        currentStage = ProcessingStage.WaitingForCrateSelection;
        isCrateSelectionCompleted = false;

        if (OnCrateSelectionRequested != null)
        {
            OnCrateSelectionRequested.Invoke();

            yield return new WaitUntil(
                () => isCrateSelectionCompleted
            );
        }

        // =====================================
        // STAGE 4: COMPLETE WAVE END
        // =====================================

        currentStage = ProcessingStage.Completed;
        processingCoroutine = null;

        Debug.Log("Đã hoàn tất toàn bộ xử lý cuối Wave!", this);

        if (waveManager != null)
            waveManager.CompleteWaveEndProcessing();
    }

    public void CompleteResourceCollection()
    {
        if (currentStage != ProcessingStage.WaitingForResourceCollection)
        {
            Debug.LogWarning(
                "Processor không ở giai đoạn thu gom tài nguyên!",
                this
            );
            return;
        }

        isResourceCollectionCompleted = true;

        OnResourceCollectionCompleted?.Invoke();
    }

    public void CompleteExperienceProcessing()
    {
        if (currentStage != ProcessingStage.WaitingForExperienceProcessing)
            return;

        isExperienceProcessingCompleted = true;
    }

    public void CompleteCrateSelection()
    {
        if (currentStage != ProcessingStage.WaitingForCrateSelection)
        {
            Debug.LogWarning(
                "Processor không ở giai đoạn Crate Selection!",
                this
            );
            return;
        }

        isCrateSelectionCompleted = true;
    }
}
