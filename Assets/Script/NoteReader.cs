using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

//A mettre sur le PLAYER
//Affiche la fenêtre de lecture  d'un document, et le journal
//(Touche J) qui garde tous les documents trouvés
public class NoteReader : MonoBehaviour
{
    //"static" = partagé : accessible depuis n'importe quel script
    // avec NoteReader.isReading ou NoteReader.Open(...)
    // Vrai quand la fenêtre est ouverte. Les autres scripts s'en serviront pour bloquer le joueur pendant la lecture

    public static bool isReading = false;
    
    // Le journal  : deux liste " côte à côte" La case 0 de "titles" va avec la case  de "texts", et ainsi de suite
    static List<string> titles = new List<string>();
    static List<string> texts = new List<string>();

    //l'image ou la fentre a été fermé : l'Interactor s'en sert pour ne pas la rouvrir avec le même appui sur E
    public static int closedFrame = -1;
    //La page affichée (0 = le premier document trouvé)
    static int page = 0;
    
    //Le numéro de l'image (frame) où la fenêtre s'est ouverte
    //Sert à éviter que le MÊME appuie sur E ouvre la fenêtre et la referme aussitôt
    static int openedFrame = -1;

    //Ouvre le document, et l'ajoute au journal s'il est nouveau
    public static void Open(string title, string text)
    {

        //Contains = "est-ce que la liste contient déjà ce titre ?"
        if (!titles.Contains(title))
        {
            titles.Add(title);
            texts.Add(text);
        }

        //IndexOf = "à quelle case se trouve ce titre?"
        page = titles.IndexOf(title);
        isReading = true;
        openedFrame = Time.frameCount;
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        //--- Touche J : ouvrir / fermer le journal ---

        if (kb.jKey.wasPressedThisFrame)
        {
            if (isReading)
            {
                isReading = false;
            }
            else if (titles.Count > 0)
            {
                isReading = true;
                openedFrame = Time.frameCount;
            }
            else
            {
                Interactor.ShowMessage("Le journal est vide");
            }
        }
        //Si rien n'est ouvert, on s'arrête là
        if (!isReading) return;

        //--- Touche E : fermer (sauf à l'image où on vient d'ouvrir)---
        if (kb.eKey.wasPressedThisFrame && Time.frameCount != openedFrame)
        {
            isReading = false;
            closedFrame = Time.frameCount;
        }
        //---Flèches gauche / droite : changer de page ---
        if (kb.leftArrowKey.wasPressedThisFrame && page > 0) page--;
        if (kb.rightArrowKey.wasPressedThisFrame && page < titles.Count - 1) page++;
    }

    void OnGUI()
    {
        if (!isReading) return;
        //Fond noir preque opaque sur tout l'écran (r, g, b, a) : "a" = la transparence, 0.85 = 85% opaque
        GUI.color = new Color(0f, 0f, 0f, 0.85f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
        // La "feuille" : une zone au centre, la moitié de l'écran en largeur
        float w = Screen.width * 0.5f;
        float h = Screen.height * 0.7f;
        Rect feuille = new Rect((Screen.width - w) / 2, (Screen.height - h) / 2, w, h);

        // Le titre, en gras et centré
        GUIStyle titre = new GUIStyle(GUI.skin.label);
        titre.fontSize = Screen.height / 22;
        titre.fontStyle = FontStyle.Bold;
        titre.alignment = TextAnchor.UpperCenter;
        GUI.Label(new Rect(feuille.x, feuille.y, feuille.width, feuille.height * 0.15f), titles[page], titre);

        //le texte. wordWrap = retour à la ligne automatique
        GUIStyle corps = new GUIStyle(GUI.skin.label);
        corps.fontSize = Screen.height / 35;
        corps.wordWrap = true;
        GUI.Label(new Rect(feuille.x, feuille.y + feuille.height * 0.15f, feuille.width, feuille.height * 0.85f), texts[page], corps);

        //L'aide en bas de l'écran
        GUIStyle aide = new GUIStyle(GUI.skin.label);
        aide.fontSize = Screen.height / 45;
        aide.alignment = TextAnchor.MiddleCenter;
        string info = "Page " + (page + 1) + "/" + titles.Count + "  <- / -> : changer de page    E : fermer";
        GUI.Label(new Rect(0, Screen.height * 0.9f, Screen.width, Screen.height * 0.06f), info, aide);
    }
}