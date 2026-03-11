using UnityEngine;

public class GhostFrightened : GhostBehaviour
{
    public SpriteRenderer body;
    public SpriteRenderer eyes;
    public SpriteRenderer blue;
    public SpriteRenderer white;

    public bool ghostDie { get; private set; }

    public override void Enable(float duration)
    {
        base.Enable(duration);

        body.enabled = false;
        eyes.enabled = false;
        blue.enabled = true;
        white.enabled = false;

        Invoke(nameof(Flash), duration / 2f);
    }

    public override void Disable()
    {
        base.Disable();

        body.enabled = true;
        eyes.enabled = true;
        blue.enabled = false;
        white.enabled = false;
    }

    private void Eaten()
    {
        ghostDie = true;
        ghosts.SetPosition(ghosts.home.inside.position);
        ghosts.home.Enable(duration);

        body.enabled = false;
        eyes.enabled = true;
        blue.enabled = false;
        white.enabled = false;
    }

    private void Flash()
    {
        if (!ghostDie)
        {
            blue.enabled = false;
            white.enabled = true;
            if (white == null || white.GetComponent<AnimatedSprite>() == null)
            {
                Debug.LogError($"{gameObject.name}: 'white' is NULL or missing AnimatedSprite!");
            }
            else
            {
                white.GetComponent<AnimatedSprite>().restart();
            }
        }

    }
    private void OnDisable()
    {
        ghosts.movement.speedMultiplier = 1f;
        ghostDie = false;
    }

    private void OnEnable()
    {
        if (blue == null || blue.GetComponent<AnimatedSprite>() == null)
        {
            Debug.LogError("blue is NULL in GhostFrighten!");
        }
        else if (blue.GetComponent<AnimatedSprite>() == null)
        {
            Debug.LogError("AnimatedSprite is missing on the blue GameObject!");
        }
        else
        {
            Debug.Log("blue and AnimatedSprite found, restarting animation...");
            blue.GetComponent<AnimatedSprite>().restart();
        }

        ghosts.movement.speedMultiplier = 0.5f;
        ghostDie = false;
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        Nodes node = other.GetComponent<Nodes>();
        if (node != null && enabled)
        {
            Vector2 direction = Vector2.zero;
            float maxDistance = float.MinValue;
            foreach (Vector2 availableDirection in node.availableDirections)
            {
                Vector3 newPosition = transform.position + new Vector3(availableDirection.x, availableDirection.y, 0.0f);
                float distance = (ghosts.target.position - newPosition).sqrMagnitude;
                if (distance > maxDistance)
                {
                    direction = availableDirection;
                    maxDistance = distance;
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


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Pacman"))
        {
            if (enabled)
            {
                Eaten();
            }
        }
    }
}