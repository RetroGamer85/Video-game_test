using UnityEngine;
using UnityEngine.AI; //nécessaire pour NavMeshAgent

//à mettre sur Daisy (qui doit avoir un Nav Mesh Agent)
//Version 1 : elle patrouille entre plusieurs points, en boucle
// RequireComponent = Unity refuse d'oublier le Nav Mesh Agent
[RequireComponent(typeof(NavMeshAgent))]
public class DaisyAI : MonoBehaviour
{
    // Les points de patrouille, dans l'ordre (à glisser dans l'inspector)
    public Transform[] patrolPoints;

    //Vitesse de marche pendant la patrouille (en m/s)
    public float patrolSpeed = 1.5f;

    NavMeshAgent agent; // le "GPS" de Daisy
    int currentPoint = 0; // le numéro du point visé en ce moment

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = patrolSpeed;

        //Length = le nombre de cases du tableau
        // S'il y a au moins un point, on part vers le premier
        if (patrolPoints.Length > 0 )
        {
            agent.SetDestination(patrolPoints[0].position);
        }
    }

    void Update()
    {
        Patrol();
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
            // On passe au point suivant
            //"%" = le reste de la division : avec 2 points, 0 -> 1 -> 0 -> 1... On revient au début automatiquement
            currentPoint = (currentPoint + 1) % patrolPoints.Length;
            agent.SetDestination(patrolPoints[currentPoint].position);
        }
    }
}
