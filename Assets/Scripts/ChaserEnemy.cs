using UnityEngine;

public class ChaserEnemy : BaseEnemy
{
    protected override void Start()
    {
        base.Start();

        speed = 5f;
    }
}