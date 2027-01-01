using UnityEngine;
using UnityEngine.UI; //Pour bouton
using UnityEngine.EventSystems; // pour la séléction (clavier/souris)
using TMPro; // pour TMP_Text

// a mettre sur chaque bouton du menu
// le bouton "choisi" (souris ou clavier) recoit un tiret devant son texte
public class BoutonMenu : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler
{
    TMP_Text texte;
    string textedeBase;
    Button bouton;

    void Awake()
    {
        texte = GetComponentInChildren<TMP_Text>();
        textedeBase = texte.text;
        bouton = GetComponent<Button>();
    }

    // la souris passe dessus : on le selectionne, comme au clavier. Comme ça il n'y a jamais 2 bouton allumés en même temps
    public void OnPointerEnter(PointerEventData e)
    {
        if (bouton.interactable)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }

    //Unity appelle ces deux fonctions tout seul quand le bouton est choisi ou quitté (grace aux "interfaces" en haut)
    public void OnSelect(BaseEventData e)
    {
        texte.text = "_ " + textedeBase;
    }
    public void OnDeselect(BaseEventData e)
    {
        texte.text = textedeBase;
    }
}
