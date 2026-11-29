using UnityEngine;

public class MenuNavigation : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject findPanel;

    private void Start() => ShowMain();

    public void ShowMain()
    {
        mainPanel.SetActive(true);
        findPanel.SetActive(false);
    }

    public void ShowFind()
    {
        mainPanel.SetActive(false);
        findPanel.SetActive(true);
    }
}