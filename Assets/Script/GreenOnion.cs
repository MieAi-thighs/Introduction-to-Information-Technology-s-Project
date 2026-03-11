using UnityEngine;
[RequireComponent(typeof(Collider2D))]
public class GreenOnion : MonoBehaviour
{
    public int points = 10;
    protected virtual void Eat()
    {
        if (GameManaa.Instance != null)
        {
            GameManaa.Instance.onionEaten(this);
        }
        else
        {
            Debug.LogError("GameManaa.instance khong duoc khoi tao!");
        }

    }
    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.gameObject.layer == LayerMask.NameToLayer("Pacman"))
        {
            Eat();
        }
        else
        {
            Debug.Log($"Va cham xay ra voi {other.gameObject.name}, khong phai Pacman.");
        }
    }
}
