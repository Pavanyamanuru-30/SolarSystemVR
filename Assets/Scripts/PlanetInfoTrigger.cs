using UnityEngine;
using TMPro;

public class PlanetInfoTrigger : MonoBehaviour
{
    public string planetName;
    public string planetInfo;

    public GameObject infoPanel;
    public TextMeshProUGUI infoText;

    void Update()
    {
        if (Input.GetMouseButtonDown(1)) // Right click
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform == transform)
                {
                    ShowInfo();
                }
            }
        }
    }

    void ShowInfo()
    {
        infoPanel.SetActive(true);
        infoText.text = planetName + "\n\n" + planetInfo;
    }
}