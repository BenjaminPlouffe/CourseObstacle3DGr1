using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIEnd : UI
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
}
