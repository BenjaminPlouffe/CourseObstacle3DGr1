using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIEnd : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _txtTotalTime;
    [SerializeField] private TextMeshProUGUI _txtTotalCollisions;
    [SerializeField] private TextMeshProUGUI _txtFinalTime;
    [SerializeField] private Button _restartButton;

    private void Awake()
    {
        UIGame uigame = FindAnyObjectByType<UIGame>();
        if(uigame != null)
        {
            Destroy(uigame.gameObject);
        }
    }

    private void Start()
    {
        _txtTotalCollisions.text = $"Collisions : {GameManager.Instance.NbCollisions}";
        _txtTotalTime.text = $"Temps total :  {GameManager.Instance.EndTime:f2}";
        float final = GameManager.Instance.NbCollisions + GameManager.Instance.EndTime;
        _txtFinalTime.text = $"Temps final : {final:f2}";

        EventSystem.current.SetSelectedGameObject(_restartButton.gameObject);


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
}
