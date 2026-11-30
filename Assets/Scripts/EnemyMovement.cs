using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
 public Transform player;
 private NavMeshAgent navMeshAgent;

 // Start is called before the first frame update.
 void Start()
    {
 // Get and store the NavMeshAgent component attached to this object.
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

 // Update is called once per frame.
 void Update()
    {
 // If there's a reference to the player...
    if (player != null)
        {    
            navMeshAgent.SetDestination(player.position);
        }
    }
}