using UnityEngine;
using UnityEngine.AI;

namespace UpstairsStudio.EnemyReactionAI
{
    /// <summary>
    /// Finds the nearest target around the enemy and turns the enemy to face it.
    /// Never changes the enemy's position.
    /// </summary>
    // Runs before the components that read Target, so they never see last frame's target.
    [DefaultExecutionOrder(-10)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyTargeting : MonoBehaviour
    {
        [Tooltip("How far away, in meters, the enemy can find a target.")]
        [SerializeField, Min(0f)] private float searchRadius = 10f;

        [Tooltip("Layers that contain targets. Trigger colliders are ignored.")]
        [SerializeField] private LayerMask targetLayers;

        [Tooltip("How fast the enemy turns towards its target, in degrees per second.")]
        [SerializeField, Min(0f)] private float turnSpeed = 360f;

        private Collider[] hits = new Collider[16];
        private NavMeshAgent agent;

        /// <summary>The collider of the current target, or null if there is none.</summary>
        public Collider Target { get; private set; }

        private void Reset()
        {
            targetLayers = LayerMask.GetMask("Player");
        }

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        private void OnEnable()
        {
            // This component controls the facing direction, so the agent must not.
            agent.updateRotation = false;
        }

        private void OnDisable()
        {
            Target = null;
            agent.updateRotation = true;
        }

        private void Update()
        {
            Target = FindNearestTarget();

            if (Target != null)
            {
                TurnTowards(Target.bounds.center);
            }
        }

        private Collider FindNearestTarget()
        {
            Vector3 origin = transform.position;
            int count = OverlapTargets(origin);

            Collider nearest = null;
            float nearestSqrDistance = float.PositiveInfinity;

            for (int i = 0; i < count; i++)
            {
                Collider hit = hits[i];
                if (hit.transform.IsChildOf(transform))
                {
                    continue;
                }

                // Bounds, because Collider.ClosestPoint doesn't support concave mesh colliders.
                float sqrDistance = hit.bounds.SqrDistance(origin);
                if (sqrDistance < nearestSqrDistance)
                {
                    nearest = hit;
                    nearestSqrDistance = sqrDistance;
                }
            }

            return nearest;
        }

        private int OverlapTargets(Vector3 origin)
        {
            while (true)
            {
                int count = Physics.OverlapSphereNonAlloc(
                    origin, searchRadius, hits, targetLayers, QueryTriggerInteraction.Ignore);

                if (count < hits.Length)
                {
                    return count;
                }

                // A full buffer may have dropped the nearest target, so search again with more room.
                hits = new Collider[hits.Length * 2];
            }
        }

        private void TurnTowards(Vector3 point)
        {
            Vector3 direction = point - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
            {
                return;
            }

            float targetYaw = Quaternion.LookRotation(direction).eulerAngles.y;
            float yaw = Mathf.MoveTowardsAngle(transform.eulerAngles.y, targetYaw, turnSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }
    }
}
