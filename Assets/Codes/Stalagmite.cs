using UnityEngine;

public class Stalagmite : MonoBehaviour
{
    public int damage = 3; // How much damage to deal

    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponentInParent<PlayerStats>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}
