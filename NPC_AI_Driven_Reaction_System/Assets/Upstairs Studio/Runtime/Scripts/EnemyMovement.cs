using UnityEngine;
using UnityEngine.AI;

namespace UpstairsStudio.EnemyReactionAI
{
    /// <summary>
    /// Moves the enemy to the target found by <see cref="EnemyTargeting"/> and stops at a distance from it.
    /// Moves through the NavMeshAgent only.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(NavMeshAgent), typeof(EnemyTargeting))]
    public class EnemyMovement : MonoBehaviour
    {
        private const float RepathInterval = 0.2f;

        [Tooltip("Distance, in meters, from the center of the target at which the enemy stops. " +
                 "Overrides the stopping distance of the NavMeshAgent.")]
        [SerializeField, Min(0f)] private float stoppingDistance = 2f;

        private NavMeshAgent agent;
        private EnemyTargeting targeting;
        private NavMeshPath path;
        private float nextRepathTime;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            targeting = GetComponent<EnemyTargeting>();
            path = new NavMeshPath();
        }

        private void OnDisable()
        {
            if (CanMove())
            {
                Stop();
            }
        }

        private void Update()
        {
            if (!CanMove())
            {
                return;
            }

            if (targeting.Target == null)
            {
                Stop();
                return;
            }

            // A new path would interrupt the agent halfway across a link.
            if (agent.isOnOffMeshLink)
            {
                return;
            }

            Vector3 targetFeet = GetFeet(targeting.Target);

            // The agent measures along its path, which can lead around or past the target,
            // so the straight distance decides when the enemy is close enough.
            if (Vector3.Distance(transform.position, targetFeet) <= stoppingDistance)
            {
                Stop();
                agent.velocity = Vector3.zero;
                return;
            }

            if (Time.time < nextRepathTime)
            {
                return;
            }

            nextRepathTime = Time.time + RepathInterval;

            if (!TryMoveTo(targetFeet))
            {
                Stop();
            }
        }

        // The agent logs errors when it is used while it is disabled or not on a NavMesh.
        private bool CanMove()
        {
            return agent.isActiveAndEnabled && agent.isOnNavMesh;
        }

        private void Stop()
        {
            if (agent.hasPath)
            {
                agent.ResetPath();
            }
        }

        private static Vector3 GetFeet(Collider target)
        {
            Bounds bounds = target.bounds;
            return new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        }

        private bool TryMoveTo(Vector3 targetFeet)
        {
            var filter = new NavMeshQueryFilter
            {
                agentTypeID = agent.agentTypeID,
                areaMask = agent.areaMask
            };

            // The target itself can be next to the NavMesh, so go to the nearest point on it.
            float maxOffset = Mathf.Max(stoppingDistance, agent.height);
            if (!NavMesh.SamplePosition(targetFeet, out NavMeshHit hit, maxOffset, filter))
            {
                return false;
            }

            if (!agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete)
            {
                return false;
            }

            // Lets the agent brake in time. Without the offset it could stop too far from a target next to the NavMesh.
            Vector3 offset = hit.position - targetFeet;
            offset.y = 0f;
            agent.stoppingDistance = Mathf.Max(0f, stoppingDistance - offset.magnitude);

            return agent.SetPath(path);
        }
    }
}
