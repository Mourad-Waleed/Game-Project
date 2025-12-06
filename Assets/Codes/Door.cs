using UnityEngine;
using System.Collections; // <-- Needed for Coroutine

public class Door : MonoBehaviour
{
    private Animator anim;
    public GameObject doorBlocker;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            anim.SetTrigger("Close");
            GetComponent<Collider2D>().enabled = false;

            FollowerEnemy[] enemies = FindObjectsOfType<FollowerEnemy>();
            foreach (FollowerEnemy enemy in enemies)
            {
                enemy.StopEnemy();
            }

            // Activate blocker after delay
            StartCoroutine(ActivateBlockAfterDelay());
        }
    }

    IEnumerator ActivateBlockAfterDelay()
    {
        yield return new WaitForSeconds(1f);
        if (doorBlocker != null)
            doorBlocker.SetActive(true);
    }
}
