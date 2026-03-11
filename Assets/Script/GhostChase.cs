using UnityEngine;

public class GhostChase : GhostBehaviour
{
    private void OnDisable()
    {
        ghosts.scatter.Enable();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        Nodes node = other.GetComponent<Nodes>();
        if (node != null && enabled && !ghosts.frightened.enabled)
        {
            Vector2 direction = Vector2.zero;
            float miniDistance = float.MaxValue;
            foreach (Vector2 availableDirection in node.availableDirections)
            {
                Vector3 newPosition = transform.position + new Vector3(availableDirection.x, availableDirection.y, 0.0f);
                float distance = (ghosts.target.position - newPosition).sqrMagnitude;
                if (distance < miniDistance)
                {
                    direction = availableDirection;
                    miniDistance = distance;
                }
            }

            if (direction != Vector2.zero)
            {
                ghosts.movement.setDirection(direction);
            }
            else
            {
                // Nếu không tìm thấy hướng mới, giữ hướng di chuyển cũ
                ghosts.movement.setDirection(ghosts.movement.currentDirection);
            }
        }
    }

}
