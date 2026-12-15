using UnityEngine;

[RequireComponent(typeof(AgentMovement))]
public class SentryFSM : MonoBehaviour
{
    public enum SentryState
    {
        Guard,
        Investigate,
        Chase,
        Return
    }
    [SerializeField] private SentryState currentState;
    public string CurrentStateName => currentState.ToString();
    [SerializeField] private Transform player;
    [SerializeField] private Transform guardPost;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float hearingRange = 9f;
    [SerializeField] private float maxPursuitDistance = 12f;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private float investigationDuration = 3f;
    [SerializeField] private float repathInterval = 0.5f;

    private AgentMovement movement;
    private Vector3 disturbancePosition;
    private Vector3 previousPlayerPosition;
    private float investigationTimer;
    private float repathTimer;
    private float returnRetryTimer;

    private void Awake()
    {
        movement = GetComponent<AgentMovement>();
    }
    private void Start()
    {
        previousPlayerPosition = player.position;
        ChangeState(SentryState.Guard);
    }
    private void Update()
    {
        bool playerVisible = CanSeePlayer();
        bool playerMoving = Vector3.Distance(
            player.position, previousPlayerPosition) > 0.001f;

        previousPlayerPosition = player.position;

        switch (currentState)
        {
            case SentryState.Guard:
                UpdateGuard(playerVisible, playerMoving);
                break;

            case SentryState.Investigate:
                UpdateInvestigate(playerVisible);
                break;

            case SentryState.Chase:
                UpdateChase(playerVisible);
                break;

            case SentryState.Return:
                UpdateReturn();
                break;
        }
    }
    private void ChangeState(SentryState newState)
    {
        movement.StopMovement();
        currentState = newState;

        switch (currentState)
        {
            case SentryState.Guard:
                break;

            case SentryState.Investigate:
                investigationTimer = investigationDuration;
                movement.SetDestination(disturbancePosition);
                break;

            case SentryState.Chase:
                repathTimer = 0f;
                break;

            case SentryState.Return:
                movement.SetDestination(guardPost.position);
                returnRetryTimer = 1f;
                break;
        }

        Debug.Log(gameObject.name + " entered " + currentState);
    }

    private void UpdateGuard(bool playerVisible, bool playerMoving)
    {
        if (playerVisible && IsPlayerWithinTerritory())
        {
            ChangeState(SentryState.Chase);
        }
        else if (playerMoving && IsPlayerWithinTerritory() &&
                 Vector3.Distance(transform.position,
                     player.position) <= hearingRange)
        {
            disturbancePosition = player.position;
            ChangeState(SentryState.Investigate);
        }
    }

    private void UpdateInvestigate(bool playerVisible)
    {
        if (playerVisible && IsPlayerWithinTerritory())
        {
            ChangeState(SentryState.Chase);
            return;
        }

        if (!movement.HasPath)
        {
            investigationTimer -= Time.deltaTime;

            if (investigationTimer <= 0f)
            {
                ChangeState(SentryState.Return);
            }
        }
    }

    private void UpdateChase(bool playerVisible)
    {
        if (!playerVisible || !IsPlayerWithinTerritory())
        {
            ChangeState(SentryState.Return);
            return;
        }
        repathTimer -= Time.deltaTime;

        if (repathTimer <= 0f)
        {
            movement.SetDestination(player.position);
            repathTimer = repathInterval;
        }
    }

    private void UpdateReturn()
    {
        Vector3 postPosition = guardPost.position;
        postPosition.y = transform.position.y;
        if (Vector3.Distance(transform.position, postPosition) <= 0.2f)
        {
            ChangeState(SentryState.Guard);
        }
        else if (!movement.HasPath)
        {
            returnRetryTimer -= Time.deltaTime;

            if (returnRetryTimer <= 0f)
            {
                movement.SetDestination(guardPost.position);
                returnRetryTimer = 1f;
            }
        }
    }

    private bool IsPlayerWithinTerritory()
    {
        Vector3 postPosition = guardPost.position;
        postPosition.y = player.position.y;

        return Vector3.Distance(postPosition,
            player.position) <= maxPursuitDistance;
    }
    private bool CanSeePlayer()
    {
        if (Vector3.Distance(transform.position,
            player.position) > detectionRange)
        {
            return false;
        }
        return !Physics.Linecast(
            transform.position,
            player.position,
            obstacleMask);
    }
}