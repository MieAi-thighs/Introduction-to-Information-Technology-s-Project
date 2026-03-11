using UnityEngine;

public class EyesMoving : MonoBehaviour
{
    private Movement movement;
    private SpriteRenderer spriteRenderer;
    public Sprite up;
    public Sprite down;
    public Sprite left;
    public Sprite right;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        movement = GetComponentInParent<Movement>();
    }
    private void Update()
    {
        if (movement.direction == Vector2.up)
        {
            spriteRenderer.sprite = up;
        }
        if (movement.direction == Vector2.down)
        {
            spriteRenderer.sprite = down;
        }
        if (movement.direction == Vector2.left)
        {
            spriteRenderer.sprite = left;
        }
        if (movement.direction == Vector2.right)
        {
            spriteRenderer.sprite = right;
        }

    }

}
