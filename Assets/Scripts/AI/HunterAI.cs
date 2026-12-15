using UnityEngine;

[RequireComponent(typeof(AgentMovement))]
public class HunterAI : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] searchPoints;
    [SerializeField] private float detectionRange = 9f;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private float repathInterval = 0.5f;

    private AgentMovement movement;
    private float repathTimer;
    private int lastSearchIndex = -1;
    private bool wasChasing;

    public string CurrentStateName => wasChasing ? "Chase" : "Explore";

    private void Awake()
    {
        movement = GetComponent<AgentMovement>();
    }

    private void Update()
    {
        if (CanSeePlayer())
        {
            if (!wasChasing)
            {
                repathTimer = 0f;
                wasChasing = true;
            }
            repathTimer -= Time.deltaTime;

            if (repathTimer <= 0f)
            {
                movement.SetDestination(player.position);
                repathTimer = repathInterval;
            }
        }
        else
        {
            if (wasChasing)
            {
                movement.StopMovement();
                wasChasing = false;
            }

            if (!movement.HasPath)
            {
                SelectSearchPoint();
            }
        }
    }

    private void SelectSearchPoint()
    {
        if (searchPoints.Length == 0)
        {
            return;
        }
        int index = Random.Range(0, searchPoints.Length);
        if (index == lastSearchIndex && searchPoints.Length > 1)
        {
            index = (index + 1) % searchPoints.Length;
        }

        lastSearchIndex = index;
        bool pathFound = movement.SetDestination(
            searchPoints[index].position
        );
        Debug.Log("Hunter selected: " + searchPoints[index].name + " | Path found: " + pathFound);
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