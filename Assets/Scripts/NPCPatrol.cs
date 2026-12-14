
using UnityEngine;
using UnityEngine.AI;

public class NPCPatrol : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float waitTime = 2f;

    private NavMeshAgent agent;
    private int currentWaypoint;
    private float waitTimer;
    private bool waiting;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (waypoints.Length > 0)
            agent.SetDestination(waypoints[0].position);
    }

    private void Update()
    {
        if (waypoints.Length == 0 || agent.pathPending)
            return;

        if (waiting)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitTime)
            {
                waiting = false;
                currentWaypoint =
                    (currentWaypoint + 1) % waypoints.Length;

                agent.SetDestination(
                    waypoints[currentWaypoint].position);
            }

            return;
        }

        if (agent.remainingDistance <=
            agent.stoppingDistance + 0.1f &&
            agent.hasPath)
        {
            waiting = true;
            waitTimer = 0f;
        }
    }
}
