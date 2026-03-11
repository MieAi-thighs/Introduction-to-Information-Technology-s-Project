using UnityEngine;

[RequireComponent(typeof(Ghosts))]
public abstract class GhostBehaviour : MonoBehaviour
{
    public Ghosts ghosts { get; private set; }
    public float duration;
    private void Awake()
    {
        ghosts = GetComponent<Ghosts>();
        enabled = false;
    }
    public void Enable()
    {
        Enable(duration);
    }

    public virtual void Enable(float duration)
    {
        enabled = true;
        CancelInvoke();
        Invoke(nameof(Disable), duration);
    }

    public virtual void Disable()
    {
        enabled = false;
        CancelInvoke();

    }
}
