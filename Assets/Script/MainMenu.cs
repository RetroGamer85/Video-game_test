using UnityEngine;
using UnityEngine.UI;      //pour Button
using UnityEngine.SceneManagement;// pour changer de scène
using TMPro; // pour TPM_Text
using UnityEngine.InputSystem; // pour Keyboard et Mouse
using UnityEngine.EventSystems;   // pour choisir un bouton au clavier

//Gère les boutons du menu principal
public class MainMenu : MonoBehaviour
{
    [Header("Scène")]
    // Nom EXACT de la scène où commence une nouvelle partie
    public string premiereScene = "SampleScene";

    [Header("Boutons et panneaux")]
    public Button boutonContinuer;  //grisé s'il n'y a pas de partie
    public GameObject panneauOptions;   // la fenêtre Options (cachée au début)

    [Header("Écran titre")]
    public TMP_Text texteStart; // "Appuyez sur une touche"
    public GameObject groupeBoutons; // les 4 boutons
    public GameObject premierBouton;   // le bouton choisi à l'ouverture

    bool menuOuvert = false; // les boutons sont-ils affichés ?

    // Le "nom de la case" où on retient la dernière scène jouée
    //PlayerPrefs garde des valeurs même quand on ferme le jeu
    const string CLE_SCENE = "dernierScene";

    private void Start()
    {
        //Dans le menu, on veut voir et utiliser la souris
        Cursor.lockState = CursorLockMode.None ;
        Cursor.visible = true ;

        // Le jeu peut avoir été mis en pause avant de revenir ici : on remet le temps à la normale par sécurité.
        Time.timeScale = 1f;

        //Continuer n'est cliquable que si une partie a déjà commencé
        boutonContinuer.interactable = PlayerPrefs.HasKey(CLE_SCENE);

        // La fenêtre Options est fermée au lancement
        if (panneauOptions != null ) panneauOptions.SetActive(false);

        // Au lancement : seulement le texte, pas les boutons
        groupeBoutons.SetActive(false);
        texteStart.gameObject.SetActive(true);
    }

    private void Update()
    {
        if (menuOuvert) return; // déjà ouvert : rien à faire
        texteStart.alpha = 0.2f + Mathf.PingPong(Time.time * 0.8f, 0.8f); //Le texte "respire" : sa transparence va de 0.2 à 1 en boucle

        // N'importe quelle touche ou un clic : on affiche les boutons
        bool touche = Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame;
        bool clic = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        if (touche || clic)
        {
            menuOuvert = true;
            texteStart.gameObject.SetActive(false);
            groupeBoutons.SetActive(true);
            EventSystem.current.SetSelectedGameObject(premierBouton);
        }
    }

    // ----- Fonctions appelées par les boutons (On Click) -----

    public void NouvellePartie()
    {
        //On retient où commence la partie, pour Continuer plus tard
        PlayerPrefs.SetString(CLE_SCENE, premiereScene);
        PlayerPrefs.Save();
        SceneManager.LoadScene(premiereScene);
    }

    public void Continuer()
    {
        // On recharge la dernière scène retenue
        string scene = PlayerPrefs.GetString(CLE_SCENE, premiereScene);
        SceneManager.LoadScene(scene);
    }

    public void OuvrirOptions()
    {
        panneauOptions.SetActive(true);
    }

    public void FermerOptions()
    {
        panneauOptions.SetActive(false);
    }

    public void Quitter()
    {
        //Ne fait rien dans l'éditeur, seulement dans le jeu exporté
        Debug.Log("Quitter le jeu");
        Application.Quit();
    }
}
