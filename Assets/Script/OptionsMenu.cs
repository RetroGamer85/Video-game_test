using UnityEngine;
using UnityEngine.UI; // pour Slider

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
    }
    // ----- Onglets (boutons On Click) -----
    public void AfficherTouches() { Montrer(ongletTouches); }
    public void AfficherImage() { Montrer(ongletImage); }
    public void AfficherSon() { Montrer(ongletSon); }

    // Affiche un seul onglet et cache les deux autres.
    void Montrer(GameObject onglet)
    {
        ongletTouches.SetActive(onglet == ongletTouches);
        ongletImage.SetActive(onglet == ongletImage);
        ongletSon.SetActive(onglet == ongletSon);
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
        PlayerPrefs.Save();
    }
}
