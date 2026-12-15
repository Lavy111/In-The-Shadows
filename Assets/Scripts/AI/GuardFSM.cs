using UnityEngine;

[RequireComponent(typeof(AgentMovement))]
public class GuardFSM : MonoBehaviour
{
    public enum GuardState
    {
        Patrol,
        Chase,
        Search,
        Return
    }
    [SerializeField] private GuardState currentState;
    public string CurrentStateName => currentState.ToString();
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float detectionRange = 7f;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private float searchDuration = 4f;
    [SerializeField] private float repathInterval = 0.5f;

    private AgentMovement movement;
    private int patrolIndex;
    private Vector3 lastKnownPosition;
    private float searchTimer;
    private float repathTimer;

    private void Awake()
    {
        movement = GetComponent<AgentMovement>();
    }

    private void Start()
    {
        ChangeState(GuardState.Patrol);
    }

    private void Update()
    {
        bool playerDetected = CanSeePlayer();
        if (playerDetected)
        {
            lastKnownPosition = player.position;

            if (currentState != GuardState.Chase)
            {
                ChangeState(GuardState.Chase);
            }
        }
        switch (currentState)
        {
            case GuardState.Patrol:
                UpdatePatrol();
                break;

            case GuardState.Chase:
                UpdateChase(playerDetected);
                break;

            case GuardState.Search:
                UpdateSearch();
                break;

            case GuardState.Return:
                UpdateReturn();
                break;
        }
    }
    private void ChangeState(GuardState newState)
    {
        movement.StopMovement();
        currentState = newState;

        switch (currentState)
        {
            case GuardState.Patrol:
                movement.SetDestination(
                    patrolPoints[patrolIndex].position);
                break;

            case GuardState.Chase:
                repathTimer = 0f;
                break;

            case GuardState.Search:
                searchTimer = searchDuration;
                movement.SetDestination(lastKnownPosition);
                break;

            case GuardState.Return:
                movement.SetDestination(
                    patrolPoints[patrolIndex].position);
                break;
        }
        Debug.Log(gameObject.name + " entered " + currentState);
    }

    private void UpdatePatrol()
    {
        if (!movement.HasPath)
        {
            patrolIndex =
                (patrolIndex + 1) % patrolPoints.Length;

            movement.SetDestination(
                patrolPoints[patrolIndex].position);
        }
    }
    private void UpdateChase(bool playerDetected)
    {
        if (!playerDetected)
        {
            ChangeState(GuardState.Search);
            return;
        }
        repathTimer -= Time.deltaTime; // Recalculate the path as the player moves.

        if (repathTimer <= 0f)
        {
            movement.SetDestination(player.position);
            repathTimer = repathInterval;
        }
    }

    private void UpdateSearch() // Travel to the last known player position, then wait before returning to patrol
    {
        if (!movement.HasPath)
        {
            searchTimer -= Time.deltaTime;

            if (searchTimer <= 0f)
            {
                ChangeState(GuardState.Return);
            }
        }
    }
    private void UpdateReturn()
    {
        if (!movement.HasPath)
        {
            ChangeState(GuardState.Patrol);
        }
    }
    private bool CanSeePlayer()
    {
        float distance = Vector3.Distance(
            transform.position, player.position);

        if (distance > detectionRange)
        {
            return false;
        }
        return !Physics.Linecast(
            transform.position,
            player.position,
            obstacleMask);
    }
}