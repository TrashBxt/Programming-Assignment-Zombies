using UnityEngine;

public class WalkerEnemy : BaseEnemy
{
    public float directionChangeTime = 3f;

    private Vector3 walkDirection;
    private float timer;

    protected override void Start()
    {
        base.Start();

        speed = 1.5f;

        ChooseDirection();
    }

    protected override void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;

        if (timer >= directionChangeTime)
        {
            ChooseDirection();
            timer = 0;
        }

        Move(walkDirection);
    }

    private void ChooseDirection()
    {
        walkDirection = new Vector3(
            Random.Range(-1f, 1f),
            0,
            Random.Range(-1f, 1f)
        ).normalized;
    }
}