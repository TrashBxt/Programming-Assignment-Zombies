using UnityEngine;

public class BaseEnemy : MonoBehaviour
{
    public float speed = 2f;
    public int health = 1;

    protected Transform player;
    protected Rigidbody rb;

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    protected virtual void FixedUpdate()
    {
        FollowPlayer();
    }

    protected void FollowPlayer()
    {
        if (player == null)
            return;

        Vector3 direction = player.position - transform.position;

        direction.y = 0;

        Move(direction.normalized);
    }

    protected void Move(Vector3 direction)
    {
        rb.linearVelocity = new Vector3(
            direction.x * speed,
            rb.linearVelocity.y,
            direction.z * speed
        );

        if (direction != Vector3.zero)
        {
            rb.MoveRotation(Quaternion.LookRotation(direction));
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}