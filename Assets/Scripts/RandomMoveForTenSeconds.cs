using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RandomMoveForTenSeconds : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float duration = 10f;
    [SerializeField] private float directionChangeInterval = 0.5f;

    private Rigidbody rb;
    private Vector3 currentDirection;
    private float directionTimer;
    private float elapsedTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        currentDirection = RandomHorizontalDirection();
        directionTimer = 0f;
        elapsedTime = 0f;
        StartCoroutine(StopAfterDuration());
    }

    private void FixedUpdate()
    {
        elapsedTime += Time.fixedDeltaTime;
        directionTimer += Time.fixedDeltaTime;

        if (directionTimer >= directionChangeInterval)
        {
            currentDirection = RandomHorizontalDirection();
            directionTimer = 0f;
        }

        rb.MovePosition(rb.position + currentDirection * (moveSpeed * Time.fixedDeltaTime));
    }

    private IEnumerator StopAfterDuration()
    {
        yield return new WaitForSeconds(duration);
        enabled = false;
        Destroy(this);
    }

    private Vector3 RandomHorizontalDirection()
    {
        Vector2 random = Random.insideUnitCircle.normalized;
        if (random == Vector2.zero)
        {
            random = Vector2.right;
        }

        return new Vector3(random.x, 0f, random.y).normalized;
    }
}
