using System.Collections;
using UnityEngine;

public class GhostHome : GhostBehaviour
{
    public Transform inside;
    public Transform outside;

    private void OnEnable()
    {
        StopAllCoroutines();
    }

    private void OnDisable()
    {
        if (gameObject.activeInHierarchy)
        {
            StartCoroutine(ExitTransition());
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Reverse direction everytime the ghost hits a wall to create the
        // effect of the ghost bouncing around the home
        if (enabled && collision.gameObject.layer == LayerMask.NameToLayer("Obstacle"))
        {
            ghosts.movement.setDirection(-ghosts.movement.direction);
        }
    }

    private IEnumerator ExitTransition()
    {
        // Disable movement and set Rigidbody to kinematic
        ghosts.movement.setDirection(Vector2.up, true);
        ghosts.movement.rigidbodyMiku.bodyType = RigidbodyType2D.Kinematic;
        ghosts.movement.enabled = false;

        Vector3 startPosition = transform.position;
        float duration = 0.5f;
        float elapsed = 0f;

        // Move the ghost towards the "inside" position
        while (elapsed < duration)
        {
            ghosts.SetPosition(Vector3.Lerp(startPosition, inside.position, elapsed / duration));
            elapsed += Time.deltaTime;
            yield return null;
        }
        elapsed = 0.0f;

        while (elapsed < duration)
        {
            ghosts.SetPosition(Vector3.Lerp(inside.position, outside.position, elapsed / duration));
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Set new direction and reset Rigidbody/movement state
        ghosts.movement.setDirection(new Vector2(Random.value < 0.5f ? -1.0f : 1.0f, 0.0f), true);
        ghosts.movement.rigidbodyMiku.bodyType = RigidbodyType2D.Dynamic;// Enable dynamic physics if required
        ghosts.movement.enabled = true;
    }
}

