using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Mise en place Singleton
    public static GameManager Instance;

    private void Awake()
    {
        if(Instance == null) 
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        CollisionManager.OnCollisionOccured += CollisionManager_OnCollisionOccured;
    }

    private int _nbCollisions;
    public int NbCollisions => _nbCollisions; // accesseur

    private float _startTime;
    public float StartTime => _startTime;

    private float _endTime;
    public float EndTime { get => _endTime; set => _endTime = value; }

    private bool _isPaused = false;


    private void Start()
    {
        Time.timeScale = 1.0f;
        _nbCollisions = 0;
        _startTime = Time.time;
        Player.OnPlayerPaused += Player_OnPlayerPaused;
    }

    private void OnDestroy()
    {
        CollisionManager.OnCollisionOccured -= CollisionManager_OnCollisionOccured;
        Player.OnPlayerPaused -= Player_OnPlayerPaused;
    }

    private void Player_OnPlayerPaused(object sender, System.EventArgs e)
    {
        if(_isPaused)
        {
            Time.timeScale = 1.0f;
            _isPaused = false;
        }
        else
        {
            Time.timeScale = 0.0f;
            _isPaused = true;
        }
    }

    private void CollisionManager_OnCollisionOccured(object sender, CollisionManager.OnCollisionOccuredEventArgs e)
    {
        _nbCollisions += e.CollisionValue; 
    }
}
