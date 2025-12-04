using UnityEngine;
using UnityEngine.AI;

public class Bot2FSM : MonoBehaviour
{
    public float wanderRadius = 10f;
    public float maxDistanceFromOrigin = 20f;
    public float turnSpeed = 300f;
    
    private NavMeshAgent agent;

    private enum State { Wander, Seek }
    private State currentState;

    private Vector3 targetPoint;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        currentState = State.Wander;
        PickWanderPoint();
    }

    void Update()
    {
        switch (currentState)
        {
            case State.Wander:
                WanderState();
                break;

            case State.Seek:
                SeekState();
                break;
        }

        HandleTurning();
    }

    void WanderState()
    {
        //Pick new wander point when reaching the old one
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
            PickWanderPoint();

        //Too far from origin Switch to SEEK mode
        if (Vector3.Distance(transform.position, Vector3.zero) > maxDistanceFromOrigin)
        {
            currentState = State.Seek;
            PickSeekPoint();
        }
    }

    void SeekState()
    {
        //If bot arrives near the seek destination, go back to wander
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            currentState = State.Wander;
            PickWanderPoint();
        }
    }

    void PickWanderPoint()
    {
        Vector2 rand = Random.insideUnitCircle * wanderRadius;
        targetPoint = new Vector3(rand.x, 0, rand.y);
        agent.SetDestination(targetPoint);
    }

    void PickSeekPoint()
    {
        Vector2 rand = Random.insideUnitCircle * wanderRadius;
        targetPoint = new Vector3(rand.x, 0, rand.y);
        agent.SetDestination(targetPoint);
    }
    void HandleTurning()
    {
        Vector3 dir = agent.destination - transform.position;
        dir.y = 0;

        //If destination is too small, do nothing
        if (dir.sqrMagnitude < 0.1f)
            return;

        //Check angle between forward and direction
        float dot = Vector3.Dot(transform.forward, dir.normalized);

        //If bot is NOT facing destination → rotate in place
        if (dot < 0.95f)
        {
            agent.speed = 0f;
            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRot,
                turnSpeed * Time.deltaTime
            );
        }
        else
        {
            agent.speed = 3.5f; 
        }
    }
}
