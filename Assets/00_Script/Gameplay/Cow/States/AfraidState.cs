using UnityEngine;
using UnityEngine.AI;

public class AfraidState : ICowState
{
    private CowController _cow;
    private NavMeshAgent navMeshAgent;
    private Animator animator;

    private float timer;

    public void EnterState(CowController cow) {}

    public void EnterState(CowController cow, Vector3 dangerSource)
    {
        _cow = cow;
        navMeshAgent = cow.NavMeshAgent;
        animator = cow.Animator;

        EnsureOnNavMesh();
        navMeshAgent.speed = cow.GetSpeedAfraid();

        Vector3 target = cow.GetEscapePosition(dangerSource, cow.GetAfraidDistance());

        if (NavMesh.SamplePosition(target, out NavMeshHit hit, cow.GetAfraidDistance(), NavMesh.AllAreas))
        {
            NavMeshPath path = new NavMeshPath();
            if (navMeshAgent.CalculatePath(hit.position, path) && path.status == NavMeshPathStatus.PathComplete)
                navMeshAgent.SetPath(path);
            else
                Debug.LogWarning($"[{cow.name}] Failed to calculate path in AfraidState.");
        }
        else
            Debug.LogWarning($"[{cow.name}] Failed to find valid escape point in AfraidState.");
    }

    public void UpdateState()
    {
        if (!navMeshAgent.hasPath || navMeshAgent.pathStatus != NavMeshPathStatus.PathComplete)
        {
            timer += Time.deltaTime;

            if (timer >= 0.5f)
                _cow.SwitchState(new PeaceState());

            return;
        }

        animator.SetTrigger("WalkAfraid");

        var dist = Vector3.Distance(_cow.transform.position, navMeshAgent.destination);

        if (!navMeshAgent.pathPending && (dist <= _cow.ArrivalThreshold || navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance + 0.1f))
            _cow.SwitchState(new PeaceState());
    }

    public void ExitState()
    {
        animator.SetTrigger("Walk");
        _cow.ResetScaredState();
    }

    private void EnsureOnNavMesh()
    {
        if (navMeshAgent.isOnNavMesh) return;
        
        if (NavMesh.SamplePosition(_cow.transform.position, out NavMeshHit hit, 1f, NavMesh.AllAreas))
            navMeshAgent.Warp(hit.position);
    }
}