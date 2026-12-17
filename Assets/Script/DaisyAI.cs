using UnityEngine;
using UnityEngine.AI; //nécessaire pour NavMeshAgent

//à mettre sur Daisy (qui doit avoir un Nav Mesh Agent)
//Version 1 : elle patrouille entre plusieurs points, en boucle
// RequireComponent = Unity refuse d'oublier le Nav Mesh Agent
[RequireComponent(typeof(NavMeshAgent))]
public class DaisyAI : MonoBehaviour
{
    [Header("Patrouille")]
    public Transform[] patrolPoints; // Les points de patrouille, dans l'ordre (à glisser dans l'inspector)
    public float patrolSpeed = 1.5f; //Vitesse de marche pendant la patrouille (en m/s)

    [Header("Vue et poursuite")]
    public Transform player; //le Player (é glisser dans l'inspector)
    public float viewDistance = 10f; // jusqu'où elle voit (m)
    public float viewAngle = 60f; // demi-angle du cône de vision (degrés)
    public float senseDistance = 2f; // en dessous : elle te "sent", même de dos
    public float chaseSpeed = 3.5f; // vitesse de  poursuite (m/s)
    public float loseTime = 3f; // secondes sans te voir avant d'abandonner
    public float catchDistance = 1.3f; // elle t'attrape (m)

    NavMeshAgent agent; // le "GPS" de Daisy
    int currentPoint = 0; // le numéro du point visé en ce moment
    bool chasing = false; // vrai = elle est en train de te poursuivre
    float lastSeenTime = 0f; // le moment où elle t'a vu pour la dernière fois

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = patrolSpeed; //Length = le nombre de cases du tableau
        // S'il y a au moins un point, on part vers le premier
        if (patrolPoints.Length > 0 )
        {
            agent.SetDestination(patrolPoints[0].position);
        }
    }

    void Update()
    {
        // Partie finie : Daisy ne fait plus rien .
        if (GameOver.isOver) return;

        // --- 1. Est-ce qu'elle te voit en ce moment ? ---
        if (CanSeePlayer())
        {
            if (!chasing) Debug.Log("Daisy te voit !"); //seulement au début
            chasing = true;
            //Time.time = le nombre de secondes depuis le début du jeu
            lastSeenTime = Time.time;
        }

        // --- 2. Poursuivre ou patrouiller ---
        if (chasing)
        {
            // Ca fait trop longtemps qu'elle ne te voit plus ? Elle abandonne.
            if (Time.time - lastSeenTime > loseTime)
            {
                chasing = false;
                agent.speed = patrolSpeed;
                // Elle repart vers le point de patrouille qu'elle visait 

                if (patrolPoints.Length > 0)
                    agent.SetDestination(patrolPoints[currentPoint].position);
            }
            else
            {
                Chase();
            }
        }
        else
        { 
            Patrol();
         }
    }
    // --- LA VUE ---
    // Renvoie "vrai" si Daisy voit (ou sent) le joueur
    bool CanSeePlayer()
    {
        if (player == null) return false; // champ oublié : elle ne voit rien

        // les "yeux" de Daisy : un peu au-dessus de son centre.
        Vector3 eyes = transform.position + Vector3.up * 0.6f;
        // le vecteur qui va de ses yeux jusqu'au joueur
        Vector3 toPlayer = player.position - eyes;
        // magnitude = la longueur de ce vecteur, donc la distance
        float distance = toPlayer.magnitude;

        // Condition 1 : trop loin, elle ne voit pas 
        if (distance > viewDistance) return false;

        // Condition 2 : hors du cône de vision (et pas assez près pour la "sentir")
        // Vector3.Angle = l'angle entre là où elle regarde et la direction du joueur
        float angle = Vector3.Angle(transform.position, toPlayer);
        if (angle > viewAngle && distance > senseDistance) return false;

        // Condition 3 : un mur entre vous ? 
        // On lance un rayon des yeux vers le joueur. La première chose
        // touchée doit être le joueur lui-même, sinon il est caché.
        if (Physics.Raycast(eyes, toPlayer.normalized, out RaycastHit hit, distance + 0.5f))
        {
            return hit.transform == player;
        }
        return false;

    }

    void Chase()
    {
        agent.speed = chaseSpeed;
        // On met à jour la destination à chaque image : elle te suit à la trace
        agent.SetDestination(player.position);

        // Assez près ? Elle t'attrape
        // Vector3.Distance = la distance entre dex positions 
        if (Vector3.Distance(transform.position, player.position) < catchDistance)
        {
            agent.isStopped = true; // elle s'arrête net
            GameOver.Trigger();
        }
    }
    // --- PATROUILLE ---
    void Patrol()
    {
        if (patrolPoints.Length == 0) return; // aucun point : on ne fait rien
        // pathPending = l'agent calcule encore son chemin
        //remainingDistance = ladistance qu'il lui reste à parcourir
        //Donc : "chemin calculé ET presque arrivée au point"
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            currentPoint = (currentPoint + 1) % patrolPoints.Length;// On passe au point suivant
            //"%" = le reste de la division : avec 2 points, 0 -> 1 -> 0 -> 1... On revient au début automatiquement
            agent.SetDestination(patrolPoints[currentPoint].position);
        }
    }

    // Dessine la portée de vue dans la vue Scene quand Daisy est sélectionnée;
    // (Gizmo = aide de l'éditeur, invissible dans le jeu final.)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, viewDistance);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere (transform.position, senseDistance);
    }
}
