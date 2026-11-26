using System.Collections;
using UnityEngine;

namespace MimicSpace
{
    /// <summary>
    /// Mimic movement controller.
    ///
    /// States:
    ///   PATROL  — wanders randomly INSIDE the patrol BoxCollider zone.
    ///   CHASE   — player entered the zone; Mimic chases player freely across
    ///             the whole map for [chaseMinDuration..chaseMaxDuration] seconds.
    ///   RETURN  — chase timer expired; Mimic slowly walks back to the zone center,
    ///             then resumes PATROL.
    ///
    /// The BoxCollider on MimicPatrolZone should have Is Trigger = ON so the
    /// player can walk through it. The Mimic is NOT blocked by it either.
    /// </summary>
    public class Movement : MonoBehaviour
    {
        // ── Movement ──────────────────────────────────────────────────────────
        [Header("Movement")]
        [Tooltip("Body height from ground")]
        [Range(0.5f, 5f)]
        public float height = 0.8f;

        [Tooltip("Speed while patrolling inside the zone")]
        public float patrolSpeed = 2f;

        [Tooltip("Speed while chasing the player")]
        public float chaseSpeed = 5f;

        [Tooltip("Speed while returning to the patrol zone")]
        public float returnSpeed = 2.5f;

        [Tooltip("Smoothness of acceleration / deceleration")]
        public float velocityLerpCoef = 4f;

        // ── Patrol Zone ───────────────────────────────────────────────────────
        [Header("Patrol Zone")]
        [Tooltip("BoxCollider that defines the patrol area. Is Trigger must be ON.")]
        public BoxCollider patrolZone;

        [Tooltip("How long the Mimic waits at each patrol waypoint")]
        public float waitTimeAtPoint = 1.5f;

        [Tooltip("Distance to a waypoint at which it counts as reached")]
        public float waypointReachDistance = 0.6f;

        // ── Chase ─────────────────────────────────────────────────────────────
        [Header("Chase")]
        [Tooltip("Player transform. Leave empty to auto-find by tag 'Player'.")]
        public Transform player;

        [Tooltip("Minimum seconds the Mimic chases before considering going back")]
        public float chaseMinDuration = 5f;

        [Tooltip("Maximum seconds the Mimic chases before going back")]
        public float chaseMaxDuration = 10f;

        [Tooltip("How close the Mimic tries to stay to the player while chasing (stop distance)")]
        public float chaseStopDistance = 1.5f;

        [Header("Ground Detection")]
        [Tooltip("LayerMask para el raycast de suelo. Poné SOLO el layer del terreno/cueva. " +
                 "NO incluyas el layer del Mimic, PatrolZone ni del Player.")]
        public LayerMask groundLayers = ~0;

        // ── internals ─────────────────────────────────────────────────────────
        enum State { Patrol, Chase, Return }
        State  _state          = State.Patrol;

        /// <summary>True while the Mimic is actively chasing the player.</summary>
        public bool IsChasing => _state == State.Chase;

        Vector3 _velocity      = Vector3.zero;
        Mimic   _myMimic;

        // patrol
        Vector3 _patrolTarget  = Vector3.zero;
        float   _waitTimer     = 0f;
        bool    _waiting       = false;

        // chase
        float   _chaseTimer    = 0f;
        float   _chaseDuration = 0f;

        // return
        Vector3 _returnTarget  = Vector3.zero;

        // ── lifecycle ─────────────────────────────────────────────────────────
        void Start()
        {
            _myMimic = GetComponent<Mimic>();

            if (player == null)
            {
                GameObject go = GameObject.FindGameObjectWithTag("Player");
                if (go != null) player = go.transform;
            }

            // Always spawn at the center of the patrol zone
            if (patrolZone != null)
            {
                Vector3 center = patrolZone.bounds.center;
                // keep Y from ground raycast, use XZ of box center
                transform.position = new Vector3(center.x, transform.position.y, center.z);
            }

            PickNewPatrolTarget();
        }

        void Update()
        {
            switch (_state)
            {
                case State.Patrol:  UpdatePatrol();  break;
                case State.Chase:   UpdateChase();   break;
                case State.Return:  UpdateReturn();  break;
            }

            // smooth velocity
            Vector3 desiredVelocity = GetDesiredVelocity();
            _velocity = Vector3.Lerp(_velocity, desiredVelocity, velocityLerpCoef * Time.deltaTime);

            // pass to Mimic for leg animation
            _myMimic.velocity = _velocity;

            // move
            transform.position += _velocity * Time.deltaTime;

            // stick to ground
            StickToGround();
        }

        // ── state: PATROL ─────────────────────────────────────────────────────
        Vector3 _desiredVelocity = Vector3.zero;

        void UpdatePatrol()
        {
            // detect player entering zone
            if (player != null && patrolZone != null &&
                patrolZone.bounds.Contains(player.position))
            {
                EnterChase();
                return;
            }

            if (_waiting)
            {
                _waitTimer -= Time.deltaTime;
                if (_waitTimer <= 0f)
                {
                    _waiting = false;
                    PickNewPatrolTarget();
                }
                _desiredVelocity = Vector3.zero;
                return;
            }

            Vector3 dir = _patrolTarget - transform.position;
            dir.y = 0f;

            if (dir.magnitude <= waypointReachDistance)
            {
                _waiting   = true;
                _waitTimer = waitTimeAtPoint;
                _desiredVelocity = Vector3.zero;
            }
            else
            {
                _desiredVelocity = dir.normalized * patrolSpeed;
            }

            // keep inside patrol zone — if Mimic drifted outside, pick new target inside
            if (patrolZone != null)
            {
                Vector3 flatPos = new Vector3(transform.position.x, patrolZone.bounds.center.y, transform.position.z);
                if (!patrolZone.bounds.Contains(flatPos))
                {
                    // steer back toward center
                    _desiredVelocity = (patrolZone.bounds.center - transform.position).normalized * patrolSpeed;
                    PickNewPatrolTarget();
                }
            }
        }

        // ── state: CHASE ──────────────────────────────────────────────────────
        void UpdateChase()
        {
            _chaseTimer -= Time.deltaTime;

            if (_chaseTimer <= 0f)
            {
                EnterReturn();
                return;
            }

            if (player == null)
            {
                EnterReturn();
                return;
            }

            Vector3 dir = player.position - transform.position;
            dir.y = 0f;
            float dist = dir.magnitude;

            if (dist > chaseStopDistance)
                _desiredVelocity = dir.normalized * chaseSpeed;
            else
                _desiredVelocity = Vector3.zero;
        }

        // ── state: RETURN ─────────────────────────────────────────────────────
        void UpdateReturn()
        {
            Vector3 dir = _returnTarget - transform.position;
            dir.y = 0f;

            if (dir.magnitude <= waypointReachDistance)
            {
                // arrived back — resume patrol
                _state = State.Patrol;
                _desiredVelocity = Vector3.zero;
                PickNewPatrolTarget();
                return;
            }

            _desiredVelocity = dir.normalized * returnSpeed;
        }

        // ── transitions ───────────────────────────────────────────────────────
        void EnterChase()
        {
            _state         = State.Chase;
            _chaseDuration = Random.Range(chaseMinDuration, chaseMaxDuration);
            _chaseTimer    = _chaseDuration;
        }

        void EnterReturn()
        {
            _state = State.Return;

            if (patrolZone != null)
            {
                // Apuntar al centro XZ del box pero con Y real del suelo
                Vector3 center = patrolZone.bounds.center;
                float y = transform.position.y;
                RaycastHit hit;
                if (Physics.Raycast(new Vector3(center.x, patrolZone.bounds.max.y + 2f, center.z),
                                    Vector3.down, out hit, 30f, groundLayers,
                                    QueryTriggerInteraction.Ignore))
                    y = hit.point.y + height;

                _returnTarget = new Vector3(center.x, y, center.z);
            }
            else
            {
                _returnTarget = transform.position;
            }

            _desiredVelocity = Vector3.zero;
        }

        // ── helpers ───────────────────────────────────────────────────────────
        Vector3 GetDesiredVelocity() => _desiredVelocity;

        void PickNewPatrolTarget()
        {
            if (patrolZone == null)
            {
                _patrolTarget = transform.position;
                return;
            }

            Bounds b = patrolZone.bounds;
            float margin = 0.3f;
            float x = Random.Range(b.min.x + margin, b.max.x - margin);
            float z = Random.Range(b.min.z + margin, b.max.z - margin);

            // Buscar Y real del suelo en ese punto
            float y = transform.position.y; // fallback
            RaycastHit hit;
            Vector3 sampleOrigin = new Vector3(x, b.max.y + 2f, z);
            if (Physics.Raycast(sampleOrigin, Vector3.down, out hit, 30f, groundLayers,
                                QueryTriggerInteraction.Ignore))
                y = hit.point.y + height;

            _patrolTarget = new Vector3(x, y, z);
        }

        void StickToGround()
        {
            RaycastHit hit;
            // Usamos groundLayers para ignorar el Mimic, PatrolZone y Player
            // El raycast sale desde arriba para no golpear el propio collider del Mimic
            Vector3 origin = new Vector3(transform.position.x,
                                         transform.position.y + 5f,
                                         transform.position.z);
            if (Physics.Raycast(origin, Vector3.down, out hit, 20f, groundLayers,
                                QueryTriggerInteraction.Ignore))
            {
                float targetY = hit.point.y + height;
                // Solo corregir si la diferencia es significativa para evitar jitter
                if (Mathf.Abs(transform.position.y - targetY) > 0.01f)
                {
                    Vector3 dest = new Vector3(transform.position.x,
                                               targetY,
                                               transform.position.z);
                    transform.position = Vector3.Lerp(transform.position, dest,
                                                      velocityLerpCoef * Time.deltaTime);
                }
            }
        }

        // ── gizmos ────────────────────────────────────────────────────────────
        void OnDrawGizmosSelected()
        {
            Color c = _state == State.Chase  ? Color.red   :
                      _state == State.Return ? Color.green  :
                                               Color.cyan;
            Gizmos.color = c;

            // draw target at ground level (Y from bounds or zero)
            float targetY = patrolZone != null ? patrolZone.bounds.min.y : 0f;
            Vector3 target = _state == State.Chase  ? (player != null ? player.position : transform.position) :
                             _state == State.Return ? _returnTarget :
                                                      new Vector3(_patrolTarget.x, targetY, _patrolTarget.z);
            Gizmos.DrawSphere(target, 0.35f);
            Gizmos.DrawLine(transform.position, target);

            // chase stop distance
            Gizmos.color = new Color(1, 0.4f, 0, 0.4f);
            Gizmos.DrawWireSphere(transform.position, chaseStopDistance);
        }
    }
}
