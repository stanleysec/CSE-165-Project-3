using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;

public class AgentMoveToTarget : MonoBehaviour
{
    public NavMeshSurface navMeshSurface;
    public NavMeshAgent agent;
    public Animator animator;
    public Transform target;

    private Vector3 lastTargetPosition;
    private bool hasReceivedTarget = false;

    void Start()
    {

        if (navMeshSurface != null)
        {
            //navMeshSurface.BuildNavMesh();
            //Debug.Log("Runtime NavMesh built.");
        }

        SnapAgentToNavMesh();

        if (target != null)
            lastTargetPosition = target.position;

        if (animator != null)
            animator.SetBool("Walking", false);
    }

    void Update()
    {
        if (agent == null || target == null)
            return;

        //Debug.Log("Agent script alive. Target pos = " + target.position +
         //         " Agent pos = " + agent.transform.position +
           //       " isOnNavMesh = " + agent.isOnNavMesh);

        if (!agent.isOnNavMesh)
        {
            SnapAgentToNavMesh();
            return;
        }

        if (Vector3.Distance(target.position, lastTargetPosition) > 0.05f)
        {
            lastTargetPosition = target.position;
            hasReceivedTarget = true;

            if (NavMesh.SamplePosition(target.position, out NavMeshHit hit, 3.0f, NavMesh.AllAreas))
{
    agent.SetDestination(hit.position);
    Debug.Log("Agent moving to sampled target: " + hit.position);
}
else
{
    Debug.Log("Target is not near NavMesh: " + target.position);
}
        }

        if (animator != null)
        {
            bool walking =
                hasReceivedTarget &&
                agent.velocity.magnitude > 0.05f &&
                agent.remainingDistance > agent.stoppingDistance;

            animator.SetBool("Walking", walking);
        }
    }

    void SnapAgentToNavMesh()
    {
        if (agent == null) return;

        if (NavMesh.SamplePosition(agent.transform.position, out NavMeshHit hit, 5.0f, NavMesh.AllAreas))
        {
            agent.enabled = false;
            agent.transform.position = hit.position;
            agent.enabled = true;

            Debug.Log("Agent snapped to NavMesh at: " + hit.position);
        }
        else
        {
            Debug.Log("Could not find NavMesh near agent.");
        }
    }
}