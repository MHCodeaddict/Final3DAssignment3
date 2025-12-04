using UnityEngine;
using UnityEngine.AI;

public class BotAnimationController : MonoBehaviour
{
    Animator anim;
    NavMeshAgent agent;

    void Start()
    {
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        float speed = agent.velocity.magnitude / agent.speed; 
        anim.SetFloat("Speed", speed);
    }
}
