using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int _stage;

    public int Stage
    {
        get
        {
            return _stage;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        _stage = 1;
        SpawnManager.Instance.ChangeStage(_stage);
        SpawnManager.Instance.Spawn();
    }
}
