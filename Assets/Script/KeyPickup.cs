using UnityEngine;

// A mettre sur un objet CLE
// ": Interactable" (au lieu de "MonoBehaviour") = ce script reprend tout ce qu'il y a dans "Interactable" : le texte "prompt", GetPrompt(), et l'Interactor saura le détecter
public class KeyPickup : Interactable
{
    // Le nom "technique" de la clé. Il doit être EXACTEMENT le même que le "KeyId" de la porte qu'elle ouvre (majuscules comprises)
    public string keyId = "cle_test";

    // Le nom affiché au joueur quand il la ramasse
    public string keyName = "Clé rouillée";

    //"override" = on écrit NOTRE version de Interact() celle d'Interactable obligeait à écrire ("abstract")
    public override void Interact(GameObject player)
    {
        // On récupère l'inventaire qui est sur le player
        PlayerInventory inventory = player.GetComponent<PlayerInventory>();

        // Sécurité : si on a oublié l'inventaire, on ne fait rien 
        // (sinon Unity afficherait une erreur)
        if (inventory == null) return;

        // On ajoute la clé et on prévient le joueur
        inventory.AddKey(keyId);
        Interactor.ShowMessage("Vous avez ramassé: " + keyName);

        // On fait dispariaître l'objet clé de la scène
        Destroy(gameObject);
    }
}