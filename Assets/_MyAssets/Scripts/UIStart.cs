using UnityEngine;
using UnityEngine.SceneManagement;

public class UIStart : MonoBehaviour
{
    [SerializeField] GameObject _startPanel;
    [SerializeField] GameObject _instructionsPanel;
    
    public void OnStartClick()
    {
        SceneManager.LoadScene(1);
    }

    public void OnInstructionsClick()
    {
        _startPanel.SetActive(false);
        _instructionsPanel.SetActive(true);
    }

    public void OnCloseClick()
    {
        _startPanel.SetActive(true);
        _instructionsPanel.SetActive(false);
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
