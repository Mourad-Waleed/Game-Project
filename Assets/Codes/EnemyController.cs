using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float maxSpeed = 2f;   
    public int damage = 1;       
    public SpriteRenderer sr;    

    protected int dir = -1;       

    protected virtual void Start()
    {
        if (!sr) sr = GetComponent<SpriteRenderer>();}
    

   
    public virtual void Flip()
    {
        dir *= -1;
        if (sr) sr.flipX = !sr.flipX;}
    

    
    protected virtual void OnTriggerEnter2D(Collider2D other)
{
   
    PlayerStats ps = other.GetComponentInParent<PlayerStats>();
    if (ps != null)
    {
        ps.TakeDamage(damage);
         Flip();
        return;
    }

   
    if (other.CompareTag("Wall") || other.CompareTag("Enemy"))
    {
        Flip();}
    
}
}
