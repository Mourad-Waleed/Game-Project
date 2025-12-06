using UnityEngine;

public class FollowerEnemy : EnemyController
{
    public Transform target;
    public float speed = 2f;
    public bool canMove = true; // <--- added

    void Update()
    {
        if (!canMove) return; // <--- stops zombie movement
        if (target == null) return;

        Vector2 pos = transform.position;
        Vector2 targetPos = new Vector2(target.position.x, 0);
        transform.position = Vector2.MoveTowards(pos, targetPos, speed * Time.deltaTime);
    }

    public void StopEnemy() // <--- added
    {
        canMove = false;
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        var ps = other.GetComponentInParent<PlayerStats>();
        if (ps != null) ps.TakeDamage(damage);
    }
}
