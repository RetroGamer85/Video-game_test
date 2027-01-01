using UnityEngine;
using UnityEngine.UI; // pour Slider
using UnityEngine.InputSystem; // Pour clavier
using UnityEngine.EventSystems; // pour choisir un élément au clavier

// Gère la fenêtre Options : 3 onglets et les réglages
// Les réglages sont "static" : partagés par toutes les scènes
public class OptionsMenu : MonoBehaviour
{
    [Header("Ongles")]
    public GameObject ongletTouches;
    public GameObject ongletImage;
    public GameObject ongletSon;

    [Header("Curseurs")]
    public Slider sliderLuminosite;
    public Slider sliderMusique;
    public Slider sliderEffets;

    [Header("Navigation")]
    public GameObject premierElement; // choisi à l'ouverture (Btn_Touches)
    public GameObject boutonAuRetour; // re-choisi à la fermeture (Btn_Options)

    int ongletActuel = 0; //0 = Touche, 1 = Image, 2 = son
    public static int frameFermeture = -1; // le menu pause s'en sert pour ne pas réagir au même Echap

    // Les valerus actuelles, lisibles depuis n'importe quel script.
    public static float luminosite = 0f;
    public static float volumeMusique = 0.8f;
    public static float volumeEffets = 0.8f;

    static bool dejaCharge = false;

    // Lit les réglages enregistrés (une seule fois par lancement)
    public static void Charger()
    {
        if (dejaCharge) return;
        luminosite = PlayerPrefs.GetFloat("luminosite", 0f);
        volumeMusique = PlayerPrefs.GetFloat("volumeMusique", 0.8f);
        volumeEffets = PlayerPrefs.GetFloat("volumeEffets", 0.8f);
        dejaCharge = true;
    }

    //Appelé à chaque fois que la fenêtre s'ouvre
    void OnEnable()
    {
        Charger();
        //On place les curseurs sur les valerus actuelles, "WithoutNotify" = sans déclencher leurs fonctions.
        sliderLuminosite.SetValueWithoutNotify(luminosite);
        sliderMusique.SetValueWithoutNotify(volumeMusique);
        sliderEffets.SetValueWithoutNotify(volumeEffets);
        AfficherTouches();   // on ouvre toujours sur le 1er onglet

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(premierElement);
    }
    // ----- Onglets (boutons On Click) -----
    public void AfficherTouches() { Montrer(ongletTouches); }
    public void AfficherImage() { Montrer(ongletImage); }
    public void AfficherSon() { Montrer(ongletSon); }
    public void Fermer() { gameObject.SetActive(false); }

    // Affiche un seul onglet et cache les deux autres.
    void Montrer(GameObject onglet)
    {
        ongletTouches.SetActive(onglet == ongletTouches);
        ongletImage.SetActive(onglet == ongletImage);
        ongletSon.SetActive(onglet == ongletSon);

        //On retient quel onglet est ouvert (utile pour A/E)
        if (onglet == ongletTouches) ongletActuel = 0;
        else if (onglet == ongletImage) ongletActuel = 1;
        else ongletActuel = 2;
     }

    void AfficherOnglet(int i)
    {
        if (i == 0) AfficherTouches();
        else if (i == 1) AfficherImage();
        else AfficherSon();
    }

    private void Update()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return;

        // qKey = la touche à la place du Q sur un clavier anglais, c'est à dire ton A sur un clavier AZERTY (comme pour ZQSD)
        if (k.qKey.wasPressedThisFrame) AfficherOnglet((ongletActuel + 2) % 3); // A : précédent
        if (k.eKey.wasPressedThisFrame) AfficherOnglet((ongletActuel + 1) % 3); // E : Suivant

        // Echap : on ferme la fenêtre
        if ( k.escapeKey.wasPressedThisFrame) gameObject.SetActive(false);
    }

    // ---- Curseurs (On Value Changed) ----
    public void ChangerLuminosite(float valeur)
    {
        luminosite = valeur;
        PlayerPrefs.SetFloat("luminosite", valeur);
    }

    public void ChangerMusique(float valeur)
    {
        volumeMusique = valeur;
        PlayerPrefs.SetFloat("volumeMusique", valeur);
        //Branché sur les vraies musiques plus tard
    }

    public void ChangerEffets(float valeur)
    {
        volumeEffets = valeur;
        PlayerPrefs.SetFloat("volumeEffets", valeur);
        //Branché sur les bruitages plus tard
    }

    // On enregistre sur le disque quand la fenêtre se ferme
    private void OnDisable()
    {
        frameFermeture = Time.frameCount;
        PlayerPrefs.Save();
        // On remet le curseur clavier sur le bouton "Options" du menu
        if (EventSystem.current != null && boutonAuRetour != null)
            EventSystem.current.SetSelectedGameObject(boutonAuRetour);
    }
}
