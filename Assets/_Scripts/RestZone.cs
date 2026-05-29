using UnityEngine;

public class RestZone : MonoBehaviour
{
    public string playerTag = "Player";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        move_directionscript playerMovement = other.GetComponent<move_directionscript>();
        if (playerMovement != null)
            playerMovement.SetCanRest(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        move_directionscript playerMovement = other.GetComponent<move_directionscript>();
        if (playerMovement != null)
            playerMovement.SetCanRest(false);
    }
}
