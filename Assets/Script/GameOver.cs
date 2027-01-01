using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
public class GameOver : MonoBehaviour
{
    public static bool isOver = false;

    [Header("Ecran de game over")]
    public CanvasGroup ecranGameOver; // Panneau_GamerOver (avec un canva group)
    public GameObject premierBouton; //Btn_Recommencer
    public float dureeFondu = 1.5f; // durée de fondu au noir, en secondes
    public string sceneMenu = "MenuPrincipal";

    //le temps écoulé depuis l'attrape
    static float timer = 0f;
    bool boutonsActifs = false;

    void Start()
    {
        // TRES IMPORTANT : les variables " static" survivent au chargement de la scène
        // Sans ces lignes, la partie recommencerait déjà "perdu"
        isOver = false;
        timer = 0f;

        // l'écran est caché et transparent au début 
        ecranGameOver.alpha = 0f;
        ecranGameOver.gameObject.SetActive(false);
    }

    //Appelé par Daisy quand attrape le joueur
    public static void Trigger()
    {
        if (isOver) return; //déjà attrapé: on ne recommence pas le compteur
        isOver = true;
        timer = 0f;
    }

    void Update()
    {
        if (!isOver) return;
        //Premiere image après l'attrape : on allume l'écran (encore transparent)
        if (!ecranGameOver.gameObject.activeSelf)
        {
            ecranGameOver.gameObject.SetActive(true);
            ecranGameOver.interactable = false; // pas de click pendant le fondu
        }

        // le fondu : alpha va de 0 à 1 pendant "dureeFondu"
        timer += Time.deltaTime;
        ecranGameOver.alpha = Mathf.Clamp01(timer / dureeFondu);

        // Fondu terminé : on active les boutons ( une seule fois )
        if (timer >= dureeFondu && !boutonsActifs)
        {
            boutonsActifs = true;
            ecranGameOver.interactable = true;
            Cursor.lockState = CursorLockMode.None; // on rend la souris 
            Cursor.visible = true;
            EventSystem.current.SetSelectedGameObject(premierBouton);
        }
    }

    public void Recommencer()
    {
        // On recharge la scène actuelle : tout reveint au début 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void RetourMenu()
    {
        SceneManager.LoadScene(sceneMenu);
    }
}