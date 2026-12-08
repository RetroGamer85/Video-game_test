using UnityEngine;
using UnityEngine.InputSystem;

//A mettre sur la MAIN CAMERA
//Lance un rayon devant la caméra. Si le rayon touche un objet
//Interactable: on affiche son texte, et E déclenche l'action.
public class Interactor : MonoBehaviour
{
    // Distance maximale (en mètres) pour pouvoir interagir.
    public float distance = 2.5f;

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
        // --- 1. Lancer le rayon devant la caméra ---
        current = null;
        // Le rayon part de la caméra et va vers l'avant.
        Ray ray = new Ray(transform.position, transform.forward);

        //Raycast renvoie "vrai" si le rayon touche un collider
        //"hit" contient alors les infos sur ce qu'on a touché.
        if (Physics.Raycast(ray, out RaycastHit hit, distance))
        {
            // On cherche un Interactable sur l'objet touché ou sur un 
            // de ses parents (pour la porte : on touche le cube, mais le script sera sur le pivot, qui est son parent)
            current = hit.collider.GetComponentInParent<Interactable>();
            Debug.Log("Le rayon touche : " + hit.collider.name);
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
        // Style du texte : centré, blanc, taille 24
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.alignment = TextAnchor.MiddleCenter;
        style.fontSize = 24;
        style.normal.textColor = Color.white;

        // En bas de l'écran : le texte "[E] ... " de l'objet regardé
        Rect zoneBas = new Rect(0, Screen.height * 0.75f, Screen.width, 40);
        if (current != null)
        {
            GUI.Label(zoneBas, current.GetPrompt(), style);
        }

        // Un peu plus haut : le message temporaire
        Rect zoneMessage = new Rect(0, Screen.height * 0.65f, Screen.width, 40);
        if (messageTimer > 0f)
        {
            GUI.Label(zoneMessage, message, style);
        }
    }
}