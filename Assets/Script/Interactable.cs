using UnityEngine;

public abstract class  Interactable : MonoBehaviour
{
    //Text affiché en bas de l'écran quand on regarde l'objet.
    // Modifiable dans l'Inspector pour chaque objet interactif.
    public string prompt = "[E] Interact";

    // Renvoie le texte à afficher.
    //"virtual" = un script enfant a le droit de le remplacer 
    // (la porte dira "Ouvrir" ou "Fermer" selon son état)
    public virtual string GetPrompt()
    {
        return prompt;
    }

    // Ce qui se passe quand on appuie sur E devant l'objet.
    // "abstract" = chaque script enfant DOIT écrire sa version
    // "player" = l'objet Player, pour accéder à son inventaire
    public abstract void Interact (GameObject player);
}