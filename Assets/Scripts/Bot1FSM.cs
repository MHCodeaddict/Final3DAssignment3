using UnityEngine;
using UnityEngine.AI;

public class Bot1FSM : MonoBehaviour
{
    public Transform[] waypoints;
    public float waitTime = 5f;

    private NavMeshAgent agent;

    private enum State { Patrol, Waiting }
    private State currentState;

    private int index = 0;
    private float timer = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        currentState = State.Patrol;
        agent.SetDestination(waypoints[index].position);
    }

    void Update()
    {
        switch (currentState)
        {
            case State.Patrol:
                PatrolState();
                break;

            case State.Waiting:
                WaitState();
                break;
        }
    }

    void PatrolState()
    {
        //Check if bot reached the waypoint
        if (!agent.pathPending && agent.remainingDistance < 0.3f)
        {
            //Switch to wait state
            currentState = State.Waiting;
            timer = 0f;  
            agent.isStopped = true;
        }
    }

    void WaitState()
    {
        timer += Time.deltaTime;

        if (timer >= waitTime)
        {
            agent.isStopped = false;

            // Move to the next waypoint
            index = (index + 1) % waypoints.Length;

            agent.SetDestination(waypoints[index].position);

            currentState = State.Patrol;
        }
    }
}
