using UnityEngine;
using UnityEngine.InputSystem;  // pour Keyboard
using UnityEngine.EventSystems; // pour choisir un bouton au clavier
using UnityEngine.SceneManagement;  // pour revenir au menu

public class PauseMenu : MonoBehaviour
{
    public GameObject panneauPause;     // la fenêtre de pause
    public GameObject panneauOptions; // le prefab Options posé dans la scène
    public GameObject premierBouton;    //Btn_Reprendre 
    public GameObject boutonOptions; // Btn_OptionsPause, re-choisi au retour des Options
    public string sceneMenu = "MenuPrincipal";

    // "static" : les autres scripts (joueur, Interactor) peuvent savoir si on est en pause.
    public static bool enPause = false;
    // L'image où on a repris le jeu : le joueur ignore la souris juste après.
    public static int frameReprise = -10;

    private void Start()
    {
        enPause = false;
        panneauPause.SetActive(false);
        frameReprise = -10; // remise à zéro : les " static" survivent entre deux play
        panneauOptions.SetActive(false) ;
    }

    private void Update()
    {


        // Les options viennent de se fermer (Echap ou Retour) pendant la pause:
        // on réaffiche le menu pause et on remet le curseur sur "Options"
        if (enPause && !panneauPause.activeSelf && !panneauOptions.activeSelf)
        {
            panneauPause.SetActive(true);
            EventSystem.current.SetSelectedGameObject(boutonOptions);
        }
        Keyboard k = Keyboard.current;
        if (k == null || !k.escapeKey.wasPressedThisFrame) return;

        // pas de pause pendant une lecture ou après l'attrape
        if (NoteReader.isReading || GameOver.isOver) return;

        // Si les options sont ouvertes (ou viennent de se femer avec ce même Echap) c'est elles qui gèrent la touche : on ne fait rient
        if (panneauOptions.activeSelf || Time.frameCount == OptionsMenu.frameFermeture) return;

        if (enPause) Reprendre();
        else MettreEnPause();
    }

    public void MettreEnPause()
    {
        enPause = true;
        Time.timeScale = 0f; // le temps s'arrête : Daisy aussi !
        panneauPause.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        EventSystem.current.SetSelectedGameObject(premierBouton);
    }    

    public void Reprendre()
    {
        enPause=false;
        frameReprise = Time.frameCount;   // on note l'image où on reprend
        Time.timeScale = 1f;
        panneauPause.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked; // on recache la souris
        Cursor.visible = false;
    }

    public void OuvrirOptions()
    {
        panneauPause.SetActive(false); // on cache la pause derrière
        panneauOptions.SetActive(true);
    }

    public void MenuPrincipal()
    {
        Time.timeScale = 1f; // sinon le menu serait figé lui aussi
        enPause = false;
        SceneManager.LoadScene(sceneMenu);
    }
}
