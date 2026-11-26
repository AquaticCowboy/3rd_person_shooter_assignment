using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ZombieController : MonoBehaviour
{
    [SerializeField] NavMeshAgent agent;
    [SerializeField] ZombieHealthScript healthScript;

    [Header("Target")]
    [SerializeField] private Transform _player;

    [Header("Movement")]
    public float walkSpeed = 0.8f;
    public float crawlSpeed = 0.3f;
    public float stopDistance;

    [Header("Booleans")]
    public bool isCrawling;

    private void Awake()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;

    }

    private void Update()
    {
        if (healthScript.isDead)
        {
            StopAndDisableAgent();
            return;
        }

        isCrawling = !healthScript.isStanding;
        agent.speed = isCrawling ? crawlSpeed : walkSpeed;

        float _distance = Vector3.Distance(transform.position, _player.position);
        if(_distance < stopDistance)
        {
            agent.isStopped = true;
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(_player.position);
        }
    }

    private void StopAndDisableAgent() {
        if (agent.enabled)
        {
            agent.enabled = false;
        }

    }
}
