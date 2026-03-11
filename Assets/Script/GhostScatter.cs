using UnityEngine;

public class GhostScatter : GhostBehaviour
{
    private void OnDisable()
    {
        ghosts.chase.Enable();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        Nodes node = other.GetComponent<Nodes>();
        if (node != null && enabled && !ghosts.frightened.enabled)
        {
            int index = Random.Range(0, node.availableDirections.Count);
            if (node.availableDirections[index] == -ghosts.movement.direction && node.availableDirections.Count > 1)
            {
                index++;

                if (index >= node.availableDirections.Count)
                {
                    index = 0;
                }
            }
            ghosts.movement.setDirection(node.availableDirections[index]);
        }
    }
}
