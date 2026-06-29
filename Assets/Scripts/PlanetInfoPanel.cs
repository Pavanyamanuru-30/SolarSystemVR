using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class PlanetInfoPanel : MonoBehaviour
{
    private static PlanetInfoPanel instance;
    private Canvas canvas;
    private Text infoText;
    private Transform targetPlanet;
    
    // NASA Data
    private Dictionary<string, string> planetData = new Dictionary<string, string>()
    {
        { "Sun", "Star Type: Yellow Dwarf\nSurface Temp: 5,500°C\nMass: 333,000x Earth" },
        { "Mercury", "Gravity: 3.7 m/s²\nAvg Temp: 167°C\nOrbit Speed: 47.9 km/s" },
        { "Venus", "Gravity: 8.87 m/s²\nAvg Temp: 464°C\nOrbit Speed: 35.0 km/s" },
        { "Earth", "Gravity: 9.8 m/s²\nAvg Temp: 15°C\nOrbit Speed: 29.8 km/s" },
        { "Mars", "Gravity: 3.72 m/s²\nAvg Temp: -65°C\nOrbit Speed: 24.1 km/s\n\n[PRESS ENTER TO LAND]" },
        { "Jupiter", "Gravity: 24.79 m/s²\nAvg Temp: -110°C\nOrbit Speed: 13.1 km/s" },
        { "Saturn", "Gravity: 10.44 m/s²\nAvg Temp: -140°C\nOrbit Speed: 9.7 km/s" },
        { "Uranus", "Gravity: 8.69 m/s²\nAvg Temp: -195°C\nOrbit Speed: 6.8 km/s" },
        { "Neptune", "Gravity: 11.15 m/s²\nAvg Temp: -200°C\nOrbit Speed: 5.4 km/s" },
        { "Moon", "Gravity: 1.62 m/s²\nAvg Temp: -20°C\nOrbit Speed: 1.0 km/s" },
        { "Phobos", "Gravity: 0.005 m/s²\nAvg Temp: -40°C\nOrbit Speed: 2.1 km/s" }
    };

    public static void Show(Transform planet)
    {
        if (instance == null)
        {
            GameObject go = new GameObject("PlanetHologram");
            instance = go.AddComponent<PlanetInfoPanel>();
            instance.SetupUI();
        }
        
        instance.targetPlanet = planet;
        instance.UpdateData();
        instance.gameObject.SetActive(true);
    }

    public static void Hide()
    {
        if (instance != null) instance.gameObject.SetActive(false);
    }

    void SetupUI()
    {
        canvas = gameObject.AddComponent<Canvas>();
        // Use ScreenSpaceOverlay so it's always perfectly readable and fixed to the screen!
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100; // Render on top
        
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(transform, false);
        
        RectTransform textRt = textObj.AddComponent<RectTransform>();
        // Anchor to Top-Right corner
        textRt.anchorMin = new Vector2(1, 1);
        textRt.anchorMax = new Vector2(1, 1);
        textRt.pivot = new Vector2(1, 1);
        // 50 pixels of padding from the top right edge
        textRt.anchoredPosition = new Vector2(-50, -50); 
        textRt.sizeDelta = new Vector2(600, 400); // Plenty of room
        
        infoText = textObj.AddComponent<Text>();
        infoText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (infoText.font == null) infoText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        
        infoText.fontSize = 32; // Normal screen font size
        infoText.alignment = TextAnchor.UpperRight; // Align text to the right
        
        // Clean, simple, stylish white text
        infoText.color = Color.white; 
        
        // Add a crisp dark shadow/outline for readability against bright planets
        Outline outline = textObj.AddComponent<Outline>();
        outline.effectColor = new Color(0, 0, 0, 0.9f);
        outline.effectDistance = new Vector2(2, -2);
    }

    void UpdateData()
    {
        if (targetPlanet == null) return;
        
        string pName = targetPlanet.name.Trim();
        string stats = planetData.ContainsKey(pName) ? planetData[pName] : "Scanning planetary data...";
        
        infoText.text = $"<b><size=48>{pName.ToUpper()}</size></b>\n\n{stats}";
    }

    void LateUpdate()
    {
        // No longer need to manually position it in 3D space since it is a Screen Overlay!
    }
}
