//


using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MurAvecPorte : MonoBehaviour
{
    // Une ouverture dans le mur (porte, passage...)
    //[System.Serializable] permet de remplir dans l'Inspector
    [System.Serializable]
    public class Ouverture
    {
        [Tooltip("Distance (en m) entre le début du mur et le MILIEU de la porte")]
        public float centre = 1f;
        [Tooltip("Largeur du trou : 1,2 m pour une porte normale, 2,4 m pour une grande")]
        public float largeur = 1.2f;
        [Tooltip("Hauteur du trou (au-dessus, le script pose un linteau)")]
        public float hauteur = 2.2f;
    }

    [Header("Taille du mur (en mètres)")]
    public float longueur = 6f;
    public float hauteur = 3f;
    public float epaisseur = 0.2f;

    [Header("Portes (laisse la liste vide pour un mur plein)")]
    public Ouverture[] portes;

    [Header("Apparence")]
    public Material materiau;

    // [ContexMenu] ajoute une commande dans le menu : du composant.
    [ContextMenu("Construire le mur")]
    void Construire()
    {
        //1) On efface les anciens cubes (si tu reconstruis après une modif)
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject ancien = transform.GetChild(i).gameObject;
#if UNITY_EDITOR
            Undo.DestroyObjectImmediate(ancien);
#else
            DestroyImediate(ancien);
#endif
        }
        //2) On trie les portes de la plus proche à la plus lointaine.
        List<Ouverture> liste = new List<Ouverture>();
        if (portes != null) liste.AddRange(portes);
        liste.Sort((a, b) => a.centre.CompareTo(b.centre));

        //3) On avance le long du mur : un bloc plein, une porte, un bloc plein...
        float debut = 0f; // où commence le prochain morceau de mur plain
        int numero = 1; 
        foreach (Ouverture p in liste)
        {
            float gauche = p.centre - p.largeur / 2f; //bord gauche du trou
            float droite = p.centre + p.largeur / 2f; //bord droit du trou

            CreerBloc("Mur_" + numero, debut, gauche, 0f, hauteur);
            CreerBloc("Linteau_" + numero, gauche, droite, p.hauteur, hauteur);

            debut = droite;
            numero++;
        }
        CreerBloc("Mur_" + numero, debut, longueur, 0f, hauteur); // dernier morceau jusqu'au bout
    }
    //Crée un cube qui va de debutX à finX (le long du mur) et de basY à hautY (en hauteur).
    void CreerBloc(string nom, float debutX, float finX, float basY, float hautY)
    {
        float largeur = finX - debutX;
        float haut = hautY - basY;
        if (largeur <= 0.01f || haut <= 0.01f) return; //rien à construire (porte collée au bord)

        GameObject bloc = GameObject.CreatePrimitive(PrimitiveType.Cube); // cube avec Box Collider
        bloc.name = nom;
        bloc.transform.SetParent(transform, false);         //enfant de cet objet
        bloc.transform.localPosition = new Vector3(debutX + largeur / 2f, basY + haut / 2f, 0f);
        bloc.transform.localRotation = Quaternion.identity;
        bloc.transform.localScale = new Vector3(largeur, haut, epaisseur);
        bloc.isStatic = true;

        if (materiau != null)
            bloc.GetComponent<Renderer>().sharedMaterial = materiau;

#if UNITY_EDITOR
        Undo.RegisterCreatedObjectUndo(bloc, "Construire le mur");
#endif
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(new Vector3(longueur / 2f, hauteur / 2f, 0f), new Vector3(longueur, hauteur, epaisseur));
    }
}