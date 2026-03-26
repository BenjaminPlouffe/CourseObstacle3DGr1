using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIGame : MonoBehaviour
{
    public static UIGame Instance;

    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private Button _continueButton;
    [SerializeField] private TextMeshProUGUI _txtTime;
    [SerializeField] private TextMeshProUGUI _txtCollisions;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Debug.LogError("Un 2e UIGame tente d'être crée");
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Player.OnPlayerPaused += Player_OnPlayerPaused;
        CollisionManager.OnCollisionOccured += CollisionManager_OnCollisionOccured;
        ChangeCollisionsUI();
    }

    private void Player_OnPlayerPaused(object sender, System.EventArgs e)
    {
       _pausePanel.SetActive(!_pausePanel.activeSelf);
        EventSystem.current.SetSelectedGameObject(_continueButton.gameObject);
    }

    private void OnDestroy()
    {
        Player.OnPlayerPaused -= Player_OnPlayerPaused;
        CollisionManager.OnCollisionOccured -= CollisionManager_OnCollisionOccured;
    }

    private void Update()
    {
        TimeDisplayUI();
    }

    private void TimeDisplayUI()
    {
        float elapsedTime = Time.time - GameManager.Instance.StartTime;
        _txtTime.text = $"Temps : {elapsedTime:f2}";
    }

    private void CollisionManager_OnCollisionOccured(object sender, CollisionManager.OnCollisionOccuredEventArgs e)
    {
        ChangeCollisionsUI();
    }

    private void ChangeCollisionsUI()
    {
        _txtCollisions.text = $"Collisions : {GameManager.Instance.NbCollisions}";
    }


    public void OnQuitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit(); // Quitter l'exécutable en cours
#endif
    }

    public void OnRestartClick()
    {
        SceneManager.LoadScene(0);
    }

    public void OnContinueClick()
    {
        Player.TriggerOnplayerPause(this);
    }
}
