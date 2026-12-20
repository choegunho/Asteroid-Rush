using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    [SerializeField] private SpawnManager _spawn;
    public int CurrentStage { get; private set; } = 1;

    public event Action OnStageEnd;
    public event Action<int> OnStageStart;

    void OnEnable() => _spawn.OnAllCleared += HandleCleared;
    void OnDisable() => _spawn.OnAllCleared -= HandleCleared;

    public void HandleCleared()
    {
        StartCoroutine(NextStageRoutine());
    }

    IEnumerator NextStageRoutine()
    {
        yield return new WaitForSeconds(2f);
        NextStage();
    }

    public void StartFirstStage()
    {
        OnStageStart?.Invoke(CurrentStage);
        UpdateUI();
    }

    public void SetStage(int stage)
    {
        CurrentStage = stage;
        OnStageStart?.Invoke(CurrentStage);
        UpdateUI();
    }

    public void NextStage()
    {
        OnStageEnd?.Invoke();
        CurrentStage++;
        OnStageStart?.Invoke(CurrentStage);
        UpdateUI();
    }

    public void LoadStage(int stage)
    {
        CurrentStage = stage;
    }

    private void UpdateUI()
    {
        UIManager.Instance.UpdateStageUI(CurrentStage);
    }

    public void ResetToFirstStage()
    {
        StopAllCoroutines();
        OnStageEnd?.Invoke();
        CurrentStage = 1;
        OnStageStart?.Invoke(CurrentStage);
        UpdateUI();
    }
}
