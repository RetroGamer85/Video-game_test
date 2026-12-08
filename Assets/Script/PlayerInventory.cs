using System.Collections.Generic; // nécessaire pour utiliser "List"
using UnityEngine;

// A mettre sur le PLAYER
// Retient la liste des clés que le joueur a ramassées
public class PlayerInventory : MonoBehaviour
{
    //La liste des noms de clés possédées.
    //"public" : on la voit se remplir dans l'Inspector pendant le jeu, pratique pour vérifier que ça marche
    public List<string> keys = new List<string>();

    // Ajoute une clé à la liste
    public void AddKey(string keyId)
    {
        keys.Add(keyId);
    }

    //Renvoie "vrai" si le joueur possède la clé "keyId"
    //Contains = "est-ce que la liste contient ce nom ?
    public bool HasKey(string keyId)
    {
        return keys.Contains(keyId);
    }
}