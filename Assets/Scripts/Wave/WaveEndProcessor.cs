
using System.Collections;
using System;
using UnityEngine;

public class WaveEndProcessor : MonoBehaviour
{
    public enum ProcessingStage
    {
        None,
        WaitingForResourceCollection,
        WaitingForExperienceProcessing,
        Completed
    }

    [Header("References")]
    [SerializeField] private WaveManager waveManager;

    private Coroutine processingCoroutine;

    private ProcessingStage currentStage = ProcessingStage.None;

    private bool isResourceCollectionCompleted;
    private bool isExperienceProcessingCompleted;

    public ProcessingStage CurrentStage => currentStage;

    // Các sự kiện để hệ thống khác đăng ký xử lý.
    public event Action OnResourceCollectionRequested;
    public event Action OnExperienceProcessingRequested;

    // =========================================
    // UNITY LIFECYCLE
    // =========================================

    private void OnEnable()
    {
        if (waveManager == null)
        {
            waveManager = FindFirstObjectByType<WaveManager>();
        }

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
        {
            waveManager.OnWaveEnded -= HandleWaveEnded;
        }

        if (processingCoroutine != null)
        {
            StopCoroutine(processingCoroutine);
            processingCoroutine = null;
        }
    }

    // =========================================
    // WAVE END EVENT
    // =========================================

    private void HandleWaveEnded(int waveNumber)
    {
        if (processingCoroutine != null)
        {
            Debug.LogWarning(
                "WaveEndProcessor đang xử lý một Wave khác!",
                this
            );

            return;
        }

        Debug.Log(
            $"WaveEndProcessor bắt đầu xử lý Wave {waveNumber}"
        );

        processingCoroutine = StartCoroutine(
            ProcessWaveEnd()
        );
    }

    // =========================================
    // MAIN PROCESS
    // =========================================

    private IEnumerator ProcessWaveEnd()
    {
        // Đợi một frame để Unity hoàn tất Destroy Enemy.
        yield return null;

        // -------------------------------------
        // STEP 1: RESOURCE COLLECTION
        // -------------------------------------

        currentStage = ProcessingStage.WaitingForResourceCollection;

        isResourceCollectionCompleted = false;

        Debug.Log("Bắt đầu thu gom tài nguyên cuối Wave!");

        if (OnResourceCollectionRequested != null)
        {
            OnResourceCollectionRequested.Invoke();

            // Chờ Resource System báo hoàn thành.
            yield return new WaitUntil(
                () => isResourceCollectionCompleted
            );
        }

        Debug.Log("Đã hoàn thành thu gom tài nguyên!");

        // -------------------------------------
        // STEP 2: EXPERIENCE PROCESSING
        // -------------------------------------

        currentStage = ProcessingStage.WaitingForExperienceProcessing;

        isExperienceProcessingCompleted = false;

        Debug.Log("Bắt đầu xử lý EXP và Level!");

        if (OnExperienceProcessingRequested != null)
        {
            OnExperienceProcessingRequested.Invoke();

            // Chờ Experience System báo hoàn thành.
            yield return new WaitUntil(
                () => isExperienceProcessingCompleted
            );
        }

        Debug.Log("Đã hoàn thành xử lý EXP và Level!");

        // -------------------------------------
        // STEP 3: COMPLETE WAVE PROCESSING
        // -------------------------------------

        currentStage = ProcessingStage.Completed;

        processingCoroutine = null;

        Debug.Log(
            "Toàn bộ quá trình cuối Wave đã hoàn tất!"
        );

        if (waveManager != null)
        {
            waveManager.CompleteWaveEndProcessing();
        }
    }

    // =========================================
    // RESOURCE COLLECTION CALLBACK
    // =========================================

    public void CompleteResourceCollection()
    {
        if (currentStage != ProcessingStage.WaitingForResourceCollection)
        {
            Debug.LogWarning(
                "Không thể xác nhận thu gom tài nguyên: " +
                "Processor không ở đúng giai đoạn!",
                this
            );

            return;
        }

        isResourceCollectionCompleted = true;
    }

    // =========================================
    // EXPERIENCE PROCESSING CALLBACK
    // =========================================

    public void CompleteExperienceProcessing()
    {
        if (currentStage != ProcessingStage.WaitingForExperienceProcessing)
        {
            Debug.LogWarning(
                "Không thể xác nhận xử lý EXP: " +
                "Processor không ở đúng giai đoạn!",
                this
            );

            return;
        }

        isExperienceProcessingCompleted = true;
    }
}
