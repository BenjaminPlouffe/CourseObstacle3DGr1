using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIStart : MonoBehaviour
{
    [SerializeField] GameObject _startPanel;
    [SerializeField] GameObject _instructionsPanel;

    [SerializeField] Button _startButton;
    [SerializeField] Button _closeButton;

    private void Awake()
    {
        GameManager gameManager = FindAnyObjectByType<GameManager>();
        if (gameManager != null)
        {
            Destroy(gameManager.gameObject);
        }

        UIGame uigame = FindAnyObjectByType<UIGame>();
        if (uigame != null)
        {
            Destroy(uigame.gameObject);
        }
    }
    private void Start()
    {
        //Sélectionner le bouton démarrer un lancement de la scène 
        EventSystem.current.SetSelectedGameObject(_startButton.gameObject);

    }

    public void OnStartClick()
    {
        SceneManager.LoadScene(1);
    }

    public void OnInstructionsClick()
    {
        _startPanel.SetActive(false);
        _instructionsPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(_closeButton.gameObject);
    }

    public void OnCloseClick()
    {
        _startPanel.SetActive(true);
        _instructionsPanel.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_startButton.gameObject);
    }

    public void OnQuitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit(); // Quitter l'exécutable en cours
#endif
    }
}
