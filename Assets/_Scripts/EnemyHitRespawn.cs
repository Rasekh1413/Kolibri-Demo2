using UnityEngine;

public class EnemyHitRespawn : MonoBehaviour
{
    public string playerTag = "Player";
    public GameObject enemyToDisable;
    public bool randomFlying = false;
    public float flyingSpeed = 2f;
    public Vector2 flyingAreaSize = new Vector2(6f, 3f);
    public float arriveDistance = 0.2f;

    private Vector2 startPosition;
    private Vector2 targetPosition;

    void Start()
    {
        startPosition = transform.position;

        if (randomFlying)
            PickNewTarget();
    }

    void Update()
    {
        if (!randomFlying) return;

        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPosition,
            flyingSpeed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, targetPosition) <= arriveDistance)
            PickNewTarget();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        PlayerPowerUps playerPowerUps = other.GetComponent<PlayerPowerUps>();
        if (playerPowerUps != null && playerPowerUps.attackActive)
        {
            GameObject target = enemyToDisable != null ? enemyToDisable : gameObject;
            target.SetActive(false);
            return;
        }

        if (playerPowerUps != null && playerPowerUps.shieldActive)
            return;

        if (GameManager.Instance == null) return;

        GameManager.Instance.RespawnPlayer();
    }

    void PickNewTarget()
    {
        float x = Random.Range(-flyingAreaSize.x / 2f, flyingAreaSize.x / 2f);
        float y = Random.Range(-flyingAreaSize.y / 2f, flyingAreaSize.y / 2f);
        targetPosition = startPosition + new Vector2(x, y);
    }

    void OnDrawGizmosSelected()
    {
        if (!randomFlying) return;

        Gizmos.color = Color.red;
        Vector3 center = Application.isPlaying ? startPosition : (Vector2)transform.position;
        Gizmos.DrawWireCube(center, flyingAreaSize);
    }
}
