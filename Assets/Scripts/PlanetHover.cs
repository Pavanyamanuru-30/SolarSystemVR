using UnityEngine;
using TMPro;

public class PlanetHover : MonoBehaviour
{
    public string planetName;
    public GameObject labelUI;
    public TextMeshProUGUI labelText;

    void OnMouseEnter()
    {
        if (!SimulationController.isRunning)
        {
            labelUI.SetActive(true);
            labelText.text = planetName;
        }
    }

    void OnMouseExit()
    {
        labelUI.SetActive(false);
    }

    void Update()
    {
        // If simulation starts while hovering → hide label
        if (SimulationController.isRunning && labelUI.activeSelf)
        {
            labelUI.SetActive(false);
        }
    }
}