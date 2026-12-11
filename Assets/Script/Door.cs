using UnityEngine;

 // A mettre sur le PIVOT de la porte (un objet vide placé aux gonds)
// Le cube de la porte est son enfant : quand le pivot tourne, la porte tourne autour des gonds.
public class Door : Interactable
{
    //La porte est-elle verrouillée au départ?
    public bool isLocked = false;

    // Nom de la clé qui ouvre cette porte (si elle est verrouillée)
   // Doit être EXACTEMENT le même que le Key ID de la clé
    public string KeyId = "cle_test";

    // De combien de degrés la porte s'ouvre
   //Valeur négative = elle s'ouvre dans l'autre sens
    public float openAngle = 90f;

    // Vitesse d'ouverture (plus grand = plus rapide)
    public float speed = 2f;

    bool isOpen = false; //La porte est-elle ouverte en ce moment ?
    Quaternion closedRotation; //rotation de départ (fermée)
    Quaternion openRotation; //rotation quand la porte est ouverte

    void Start()
    {
        // On mémorise la rotation fermée au lancement du jeu...
        closedRotation = transform.localRotation;
       //...puis on calcule l'ouverte: la fermée + "openAngle" degrés autour de l'axe Y
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
    }

    void Update()
    {
        // La rotation qu'on veut atteindre selon l'état de la porte "condition" ? A: B" veut dire : si vrai, A, sinon B
        Quaternion target = isOpen ? openRotation : closedRotation;
      // Slerp rapproche doucement la rotation actuelle de la cible, un peu à chaque imatge : la porte s'ouvre en douceur
        transform.localRotation = Quaternion.Slerp(transform.localRotation, target, Time.deltaTime * speed);
    }

    //On remplace le texte affiché : "Ouvrir" ou "Fermer" selon l'état de la porte

    public override string GetPrompt()
    {
        return isOpen ? "[E] Fermer" : "[E] Ouvrir";
    }

    public override void Interact(GameObject player)
    {
        // --- Si la porte est verrouillée, on cherche la clé ---
        if (isLocked)
        {
            PlayerInventory inventory = player.GetComponent<PlayerInventory>();
            if ((inventory != null && inventory.HasKey(KeyId)))
            {
                //On a la clé : la porte est déverrouillée pour toujours
                isLocked = false;
                Interactor.ShowMessage("Vous avez déverrouillé la porte.");
            }
            else
            {
                // Pas la clé : message, et on s'arrête là ("return")
                Interactor.ShowMessage("C'est fermé à clé.");
                return;
            }
            // --- Ouvre si fermé, ferme si ouverte ---
           // "!" inverse : vrai devient faux , faux devient vrai
        }
        isOpen = !isOpen;
    }
}

