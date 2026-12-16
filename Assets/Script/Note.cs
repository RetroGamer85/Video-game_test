using UnityEngine;
// a mettre sur une objet DOCUMENT (une feuille, un dossier...)
//Avec E, il s'ouvre dans la fenêtre de lecture et s'ajoute au journal
public class Note : Interactable
{
    // Le titre du document, affiché en haut de la fenêtre.
    public string title = "Note";

    //[TextArea(5, 15)] = dans l'Inspector, ce champ devient une grande zone de texte (5 à 15 lignes) au lieu d'une seule ligne
    //Pratique pour écrire de long documents
    [TextArea(5, 15)]
    public string text = "Ecris le contenu du document ici.";

    public override void Interact(GameObject player)
    {
        //On demande à NoteReader d'afficher ce document.
        // Contrairement à la clé, on ne détruit pas l'objet: le document reste là et on peut le relire
        NoteReader.Open(title, text);
    }
}
