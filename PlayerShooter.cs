using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    public GameObject pinPrefab;
    public float shootCooldown = 0.2f;

    private float cooldownTimer = 0f;

    void Update()
    {
        cooldownTimer -= Time.deltaTime;

        bool shootPressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;

        if (shootPressed && cooldownTimer <= 0f)
        {
            Shoot();
            cooldownTimer = shootCooldown;
        }
    }

    void Shoot()
    {
        GameObject pin = Instantiate(pinPrefab, transform.position, Quaternion.identity);
        PinMovement pm = pin.GetComponent<PinMovement>();
        if (pm != null)
        {
            pm.Activate();
        }
    }
}
