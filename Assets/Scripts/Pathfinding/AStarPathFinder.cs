using UnityEngine;
using System.Collections.Generic;
// I was having a lot of trouble creating this script so I did have some support from ChatGPT for this section
public class AStarPathfinder : MonoBehaviour
{
    [SerializeField] private NavigationGrid navigationGrid;
    public List<Vector3> FindPath(Vector3 startPosition,
        Vector3 targetPosition)
    {
        GridNode startNode = navigationGrid
            .GetNodeFromWorldPosition(startPosition);
        GridNode targetNode = navigationGrid
            .GetNodeFromWorldPosition(targetPosition);
        if (startNode == null || targetNode == null || !startNode.IsWalkable || !targetNode.IsWalkable)
        {
            return null;
        }

        navigationGrid.ResetSearch();
        List<GridNode> openSet = new List<GridNode>();
        HashSet<GridNode> closedSet = new HashSet<GridNode>();
        startNode.GCost = 0;
        startNode.HCost = GetDistance(startNode, targetNode);
        openSet.Add(startNode);

        while (openSet.Count > 0)
        {
            GridNode currentNode = openSet[0];
            for (int i = 1; i < openSet.Count; i++) // this will select the node with the lowest estimated total cost.
            {
                if (openSet[i].FCost < currentNode.FCost ||
                    (openSet[i].FCost == currentNode.FCost &&
                     openSet[i].HCost < currentNode.HCost))
                {
                    currentNode = openSet[i];
                }
            }

            openSet.Remove(currentNode);
            closedSet.Add(currentNode);
            if (currentNode == targetNode) // Reconstruct the path once the target is reached.
            {
                return RetracePath(startNode, targetNode);
            }

            foreach (GridNode neighbour in
                navigationGrid.GetNeighbours(currentNode))
            {
                if (!neighbour.IsWalkable || closedSet.Contains(neighbour)) // Ignore obstacles and previously explored nodes.
                {
                    continue;
                }

                int newCost = currentNode.GCost +
                    GetDistance(currentNode, neighbour);
                if (newCost < neighbour.GCost) // Update the neighbour if a cheaper route is found.
                {
                    neighbour.GCost = newCost;
                    neighbour.HCost =
                        GetDistance(neighbour, targetNode);
                    neighbour.Parent = currentNode;

                    if (!openSet.Contains(neighbour))
                    {
                        openSet.Add(neighbour);
                    }
                }
            }
        }

        return null; // no valid path
    }

    private List<Vector3> RetracePath(GridNode startNode,
        GridNode targetNode)
    {
        List<Vector3> path = new List<Vector3>();
        GridNode currentNode = targetNode;

        while (currentNode != startNode)
        {
            path.Add(currentNode.WorldPosition);
            currentNode = currentNode.Parent;
        }

        path.Reverse();

        return path;
    }
    private int GetDistance(GridNode a, GridNode b)
    {
        return Mathf.Abs(a.GridX - b.GridX) +
               Mathf.Abs(a.GridZ - b.GridZ);
    }
}