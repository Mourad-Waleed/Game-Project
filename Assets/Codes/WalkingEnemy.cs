using UnityEngine;

public class WalkingEnemy : EnemyController
{
    public Transform target;
    public Transform pointA;
    public Transform pointB;

    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 4f;
    public float detectionRange = 6f;
    public float floorHeightTolerance = 0.6f; // Same floor check

    private Transform currentPoint;
    private Vector3 originalScale;

    void Start()
    {
        currentPoint = pointA;
        originalScale = transform.localScale;
    }

    void Update()
    {
        if (target == null) return;

        bool inRangeX = Mathf.Abs(target.position.x - transform.position.x) <= detectionRange;
        bool sameFloor = Mathf.Abs(target.position.y - transform.position.y) <= floorHeightTolerance;

        if (inRangeX && sameFloor)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }
    }

   void Patrol()
{
    float step = patrolSpeed * Time.deltaTime;

    Vector2 targetPos = new Vector2(currentPoint.position.x, transform.position.y);
    transform.position = Vector2.MoveTowards(transform.position, targetPos, step);

    float dir = currentPoint.position.x - transform.position.x;
    FlipSprite(dir);

    if (Mathf.Abs(transform.position.x - currentPoint.position.x) < 0.1f)
    {
        currentPoint = (currentPoint == pointA) ? pointB : pointA;
    }
}


    void ChasePlayer()
    {
        float step = chaseSpeed * Time.deltaTime;

        // Only chase on X
        Vector2 targetPos = new Vector2(target.position.x, transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, targetPos, step);

        float dir = target.position.x - transform.position.x;
        FlipSprite(dir);
    }

    void FlipSprite(float dir)
    {
        if (dir < 0)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else if (dir > 0)
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        var ps = other.GetComponentInParent<PlayerStats>();
        if (ps != null)
        {
            ps.TakeDamage(damage);
        }
    }
}
