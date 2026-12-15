using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(CharacterController))]
public class AgentMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float arrivalDistance = 0.1f;
    [SerializeField] private AStarPathfinder pathfinder;
    [SerializeField] private float stuckTimeout = 1.5f;
    [SerializeField] private float pathHeight = 0.15f;

    private LineRenderer lineRenderer;
    private Vector3 previousPosition;
    private float stuckTimer;
    private CharacterController controller;
    private List<Vector3> currentPath;
    private int waypointIndex;


    public bool HasPath
    {
        get
        {
            return currentPath != null &&
                   waypointIndex < currentPath.Count;
        }
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        lineRenderer = GetComponent<LineRenderer>();
    }

    public bool SetDestination(Vector3 destination)
    {
        currentPath = pathfinder.FindPath(
            transform.position, destination);

        waypointIndex = 0;
        return currentPath != null;
    }

    private void Update()
    {
        if (HasPath)
        {
            FollowPath();
            CheckIfStuck();
        }
        else
        {
            stuckTimer = 0f;
        }
    }

    private void LateUpdate()
    {
        UpdatePathVisualization();
    }

    private void UpdatePathVisualization()
    {
        if (lineRenderer == null)
        {
            return;
        }
        if (!HasPath)
        {
            lineRenderer.positionCount = 0;
            return;
        }

        int remainingWaypoints = currentPath.Count - waypointIndex;
        lineRenderer.positionCount = remainingWaypoints + 1;
        Vector3 startPosition = transform.position;
        startPosition.y = pathHeight;

        lineRenderer.SetPosition(0, startPosition);
        for (int i = 0; i < remainingWaypoints; i++) // Draw the remaining waypoints in the calculated A* path.
        {
            Vector3 point = currentPath[waypointIndex + i];
            point.y = pathHeight;

            lineRenderer.SetPosition(i + 1, point);
        }
    }

    private void FollowPath()
    {
        Vector3 target = currentPath[waypointIndex];
        target.y = transform.position.y;
        Vector3 direction = target - transform.position;
        if (direction.magnitude <= arrivalDistance) // Advance to the next waypoint once this one is reached.
        {
            waypointIndex++;
            return;
        }

        Vector3 movement = Vector3.ClampMagnitude(
            direction, moveSpeed * Time.deltaTime);

        controller.Move(movement);
    }

    private void CheckIfStuck()
    {
        float distanceMoved = Vector3.Distance(
            transform.position, previousPosition
        );
        if (distanceMoved < 0.001f)
        {
            stuckTimer += Time.deltaTime;
            if (stuckTimer >= stuckTimeout)
            {
                Debug.LogWarning(gameObject.name + " is stuck. Clearning current path");
                StopMovement();
            }
        }
        else
        {
            stuckTimer = 0f;
        }
        previousPosition = transform.position;
    }

    public void StopMovement() // Allow FSM states to stop the agent's movement.
    {
        currentPath = null;
        waypointIndex = 0;
        stuckTimer = 0f;
    }

    private void OnDrawGizmos()
    {
        if (!HasPath)
        {
            return;
        }
        Gizmos.color = Color.cyan;
        Vector3 previousPoint = transform.position;

        for (int i = waypointIndex; i < currentPath.Count; i++)
        {
            Vector3 point = currentPath[i] + Vector3.up;
            Gizmos.DrawLine(previousPoint, point);
            Gizmos.DrawSphere(point, 0.12f);
            previousPoint = point;
        }
    }
}