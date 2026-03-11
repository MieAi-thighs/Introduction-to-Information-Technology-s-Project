using UnityEngine;

public class Mikunoatama : GreenOnion
{
    public float duration = 8.0f;
    protected override void Eat()
    {
        GameManaa.Instance.mikuEaten(this);
    }
}
