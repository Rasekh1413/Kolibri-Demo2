using UnityEngine;

public class FlowerCollect : MonoBehaviour
{
    public string playerTag = "Player";
    [Range(0f, 1f)]
    public float collectedBrightness = 0.3f;
    public PowerUpType powerUpType = PowerUpType.Speed;
    public float powerUpDuration = 5f;
    public bool useCustomBoostedSpeed = false;
    public float boostedSpeed = 10f;

    private SpriteRenderer spriteRenderer;
    private Collider2D[] colliders;
    private bool collected = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        colliders = GetComponents<Collider2D>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        if (!other.CompareTag(playerTag)) return;

        if (GameManager.Instance != null)
            GameManager.Instance.RegisterFlowerCollected();

        PlayerPowerUps playerPowerUps = other.GetComponent<PlayerPowerUps>();
        if (playerPowerUps != null)
        {
            if (powerUpType == PowerUpType.Speed)
            {
                if (useCustomBoostedSpeed)
                    playerPowerUps.ActivateSpeed(boostedSpeed, powerUpDuration);
                else
                    playerPowerUps.ActivateDefaultSpeed(powerUpDuration);
            }
            else if (powerUpType == PowerUpType.Shield)
                playerPowerUps.ActivateShield(powerUpDuration);
            else if (powerUpType == PowerUpType.Attack)
                playerPowerUps.ActivateAttack(powerUpDuration);
        }

        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            spriteRenderer.color = new Color(
                collectedBrightness,
                collectedBrightness,
                collectedBrightness,
                color.a
            );
        }

        foreach (Collider2D col in colliders)
            col.enabled = false;

        collected = true;
    }
}
