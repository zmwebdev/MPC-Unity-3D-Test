using UnityEngine;

public class Collectible : MonoBehaviour
{
    public static int score = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        score++;
        Debug.Log("Score: " + score);
        Destroy(gameObject);
    }
}
