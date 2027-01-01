using UnityEngine;
using UnityEngine.InputSystem;

//A mettre sur la MAIN CAMERA
//Lance un rayon devant la caméra. Si le rayon touche un objet
//Interactable: on affiche son texte, et E déclenche l'action.
public class Interactor : MonoBehaviour
{
    // Distance maximale (en mètres) pour pouvoir interagir.
    public float distance = 2.5f;

    // Epaisseur de la zone de détection (en mètres)
    public float radius = 0.25f;

    //L'objet Player (qui aura le PlayerInventory)
    public GameObject player;

    //L'objet regardé en ce moment (vide si on regarde rien)
    Interactable current;

    //Petit message temporaire (ex : "C'est fermé à clé !")
   //"static" = un seul message partagé : n'importe quel script
  // peut l'afficher avec Interactor.ShowMessage("...")
    static string message = "";
    static float messageTimer = 0f;

    void Update()
    {
        //pendant la lecture, ou à l'image ou on vient de fermer, l'Interactor ne fait rien "||" veut dire "OU"
        if (NoteReader.isReading || PauseMenu.enPause || Time.frameCount == NoteReader.closedFrame)
        {
            current = null; // cache aussi le texte "[E] Lire" derrière la fenêtre
            return;
        }

        // --- 1. Lancer le rayon devant la caméra ---
        current = null;
        // Le rayon part de la caméra et va vers l'avant.
        Ray ray = new Ray(transform.position, transform.forward);

        //Raycast renvoie "vrai" si le rayon touche un collider
       //"hit" contient alors les infos sur ce qu'on a touché.
       if (Physics.SphereCast(ray, radius, out RaycastHit hit, distance))
        {
            // On cherche un Interactable sur l'objet touché ou sur un 
            // de ses parents (pour la porte : on touche le cube, mais le script sera sur le pivot, qui est son parent)
            current = hit.collider.GetComponentInParent<Interactable>();
        }

        // --- 2. Appui sur E ---
        if (current != null && Keyboard.current != null
            && Keyboard.current.eKey.wasPressedThisFrame)
        {
            current.Interact(player);
        }

        // --- 3. Le message temporaire s'efface avec le temps---
        if (messageTimer > 0f) messageTimer -= Time.deltaTime;
    }
        //Affiche un message pendant "duree" secondes (2 par défaut)
        public static void ShowMessage(string text, float duree = 2f)
        {
           message = text;
           messageTimer = duree;
        }

    // OnGUI : façon très simple d'écrire du texte à l'écran sans créer d'interface. Parfait pour tester. On fera plus joli plus tard
    void OnGUI()
    {
        // Petit viseur au centre de l'écran
        GUI.Label(new Rect(Screen.width / 2 - 5, Screen.height / 2 - 12, 20, 24), "+");

        // Style du texte : centré, taille proportionnelle à l'écran
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.alignment = TextAnchor.MiddleCenter;
        style.fontSize = Screen.height / 25;

        // En bas de l'écran : le texte "[E] ..." de l'objet regardé
        Rect zoneBas = new Rect(0, Screen.height * 0.75f, Screen.width, Screen.height / 15);
        if (current != null)
        {
            // Ombre noire décalée de 2 pixels, puis texte blanc par-dessus
            style.normal.textColor = Color.black;
            GUI.Label(new Rect(zoneBas.x + 2, zoneBas.y + 2, zoneBas.width, zoneBas.height), current.GetPrompt(), style);
            style.normal.textColor = Color.white;
            GUI.Label(zoneBas, current.GetPrompt(), style);
        }

        // Un peu plus haut : le message temporaire
        Rect zoneMessage = new Rect(0, Screen.height * 0.65f, Screen.width, Screen.height / 15);
        if (messageTimer > 0f)
        {
            style.normal.textColor = Color.white;
            GUI.Label(zoneMessage, message, style);
        }
    }
}