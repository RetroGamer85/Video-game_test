using System.Reflection.Metadata.Ecma335;
using UnityEngine;
using UnityEngine.Rendering;    // pour Volume
using UnityEngine.Rendering.Universal;  // pour Color Adjustments (URP)

// A mettre sur le Global Volume des scènes de jeu
// Applique le réglage de luminosité des Options
public class LuminositeJeu : MonoBehaviour
{
    ColorAdjustments reglage;
    void Start()
    {
        OptionsMenu.Charger();
        // On récupère le "Color Adjustments" de ton Global Volume.
        // volume.profile crée une copie : ton fichier n'est pas modifié
        Volume volume = GetComponent<Volume>();
        volume.profile.TryGet(out reglage);
    }

    void Update()
    {
        if (reglage == null) return;
        // Post Exposure : 0 = normal, plus haut = plus clair
        reglage.postExposure.overrideState = true;
        reglage.postExposure.value = OptionsMenu.luminosite;
    }
}
