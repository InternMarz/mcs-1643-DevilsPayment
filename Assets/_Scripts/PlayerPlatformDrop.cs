using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerMovement2D))]
[RequireComponent(typeof(Collider))]
public class PlayerPlatformDrop3D : MonoBehaviour
{
    public LayerMask oneWayPlatformLayer;
    public float dropDuration = 0.5f;

    private PlayerMovement2D movement;
    private Collider playerCollider;
    private bool dropping = false;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement2D>();
        playerCollider = GetComponent<Collider>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(movement.DownKey))
        {
            TryDrop();
        }
    }

    private void TryDrop()
    {
        if (dropping) return;

        // Check for platform directly under player
        RaycastHit hit;
        if (Physics.BoxCast(playerCollider.bounds.center, playerCollider.bounds.extents * 0.9f,
            Vector3.down, out hit, Quaternion.identity, 0.2f, oneWayPlatformLayer))
        {
            StartCoroutine(DropThrough(hit.collider));
        }
    }

    private IEnumerator DropThrough(Collider platform)
    {
        dropping = true;
        Physics.IgnoreCollision(playerCollider, platform, true);

        yield return new WaitForSeconds(dropDuration);

        Physics.IgnoreCollision(playerCollider, platform, false);
        dropping = false;
    }
}
