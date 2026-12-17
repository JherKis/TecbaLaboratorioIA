using UnityEngine;

public class SimpleHUD : MonoBehaviour
{
    public PlayerVitals vitals;
    GUIStyle title, barText;
    void Start()
    {
        if (!vitals) vitals = FindObjectOfType<PlayerVitals>();
        title = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
        barText = new GUIStyle(GUI.skin.label) { fontSize = 13, normal = { textColor = Color.white } };
    }

    void OnGUI()
    {
        if (!vitals) return;
        DrawBar(18, 18, "VIDA", vitals.health, new Color(.15f,.85f,.4f));
        DrawBar(18, 48, "ESCUDO", vitals.shield, new Color(.15f,.65f,1f));
        DrawBar(18, 78, "ENERGÍA", vitals.energy, new Color(1f,.75f,.15f));
        if (vitals.IsDead) GUI.Label(new Rect(Screen.width/2-100, Screen.height/2-30, 250, 60), "HAS SIDO ELIMINADO", title);
    }

    void DrawBar(float x, float y, string label, float value, Color color)
    {
        GUI.Label(new Rect(x, y, 75, 22), label, barText);
        GUI.color = Color.black;
        GUI.Box(new Rect(x+78, y+3, 150, 14), GUIContent.none);
        GUI.color = color;
        GUI.Box(new Rect(x+80, y+5, 146 * value/100f, 10), GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(x+235, y, 45, 22), Mathf.CeilToInt(value)+"/100", barText);
    }
}
