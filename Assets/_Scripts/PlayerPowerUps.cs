using System.Collections;
using UnityEngine;

public class PlayerPowerUps : MonoBehaviour
{
    public move_directionscript movementScript;
    public SpriteRenderer playerSprite;
    public ParticleSystem powerUpStars;

    public bool tintPlayerSprite = false;
    public Color speedColor = new Color(0f, 0.8f, 1f, 0.75f);
    public Color shieldColor = new Color(1f, 0.85f, 0f, 0.75f);
    public Color attackColor = new Color(0.65f, 0.15f, 1f, 0.75f);
    public float defaultSpeedMultiplier = 2f;

    public bool shieldActive { get; private set; }
    public bool attackActive { get; private set; }

    private float normalSpeed;
    private Color originalColor;
    private Coroutine speedRoutine;
    private Coroutine shieldRoutine;
    private Coroutine attackRoutine;

    void Start()
    {
        if (movementScript == null)
            movementScript = GetComponent<move_directionscript>();

        if (playerSprite == null)
            playerSprite = GetComponent<SpriteRenderer>();

        if (movementScript != null)
            normalSpeed = movementScript.speed;

        if (playerSprite != null)
            originalColor = playerSprite.color;
    }

    public void ActivateSpeed(float boostedSpeed, float duration)
    {
        if (speedRoutine != null)
            StopCoroutine(speedRoutine);

        speedRoutine = StartCoroutine(SpeedTimer(boostedSpeed, duration));
    }

    public void ActivateDefaultSpeed(float duration)
    {
        ActivateSpeed(normalSpeed * defaultSpeedMultiplier, duration);
    }

    public void ActivateShield(float duration)
    {
        if (shieldRoutine != null)
            StopCoroutine(shieldRoutine);

        shieldRoutine = StartCoroutine(ShieldTimer(duration));
    }

    public void ActivateAttack(float duration)
    {
        if (attackRoutine != null)
            StopCoroutine(attackRoutine);

        attackRoutine = StartCoroutine(AttackTimer(duration));
    }

    public bool HasEnemyProtection()
    {
        return shieldActive || attackActive;
    }

    IEnumerator SpeedTimer(float boostedSpeed, float duration)
    {
        if (movementScript != null)
            movementScript.speed = boostedSpeed;

        SetEffectColor(speedColor);
        yield return new WaitForSeconds(duration);

        if (movementScript != null)
            movementScript.speed = normalSpeed;

        speedRoutine = null;
        ResetColorIfNoPowerUp();
    }

    IEnumerator ShieldTimer(float duration)
    {
        shieldActive = true;
        SetEffectColor(shieldColor);
        yield return new WaitForSeconds(duration);

        shieldActive = false;
        shieldRoutine = null;
        ResetColorIfNoPowerUp();
    }

    IEnumerator AttackTimer(float duration)
    {
        attackActive = true;
        SetEffectColor(attackColor);
        yield return new WaitForSeconds(duration);

        attackActive = false;
        attackRoutine = null;
        ResetColorIfNoPowerUp();
    }

    void SetEffectColor(Color color)
    {
        if (tintPlayerSprite && playerSprite != null)
            playerSprite.color = color;

        if (powerUpStars != null)
            powerUpStars.Play();
    }

    void ResetColorIfNoPowerUp()
    {
        if (speedRoutine != null || shieldActive || attackActive) return;

        if (tintPlayerSprite && playerSprite != null)
            playerSprite.color = originalColor;

        if (powerUpStars != null)
            powerUpStars.Stop();
    }
}
