using UnityEngine;
using UnityEngine.SceneManagement;
public class GameOver : MonoBehaviour
{
    // Vrai quand le joueur a été attrapé (partagé avec les autres scripts)
    public static bool isOver = false;

    // Combien de secondes avant de recommencer 
    public float delay = 3f;

    // le temps écoulé depuis l'attrape
    static float timer = 0f;

    void Start()
    {
        // TRES IMPORTANT : les variables "static" survivent au chargement de la scène. Sans ces lignes, la partie recommencerait déjà "perdu"
        isOver = false;
        timer = 0f;
    }

    // Appelée par Daisy quand elle attrape le joueur
    public static void Trigger()
    {
        if (isOver) return; // déjà attrapé : on ne recommence pas le compteur
        isOver = true;
        timer = 0f;
    }

    
    void Update()
    {
        if (!isOver) return;

        timer += Time.deltaTime;

        if (timer >= delay)
        {
            // On recharge la scène actuelle, donc tout revient au début.
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnGUI()
    {
        if (!isOver) return;

        // Fondu : l'opacité monte de 0 à 1 pendant la 1er seconde 
        // Clamp01 = on bloque la valeur entre 0 et 1
        float alpha = Mathf.Clamp01(timer);

        // Ecran noir de plus en plus opaque
        GUI.color = new Color(0f, 0f, 0f, alpha);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);

        //Le message, en rouge sombre, qui apparait avec le fondu
        GUI.color = new Color(0.6f, 0f, 0f, alpha);
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.alignment = TextAnchor.MiddleCenter;
        style.fontSize = Screen.height / 15;
        style.fontStyle = FontStyle.Bold;
        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "Elle t'a trouvé...", style);

        GUI.color = Color.white; // on remet la couleur normale
    }
}
