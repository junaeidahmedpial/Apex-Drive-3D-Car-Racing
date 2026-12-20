using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody))]
public class CarReset : MonoBehaviour
{
    [Header("Reset Settings")]
    public KeyCode resetKey = KeyCode.R;
    public float liftHeight = 2.5f;
    public float resetCooldown = 1.0f;

    private Rigidbody rb;
    private float lastResetTime = -10f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (IsResetPressed() && Time.time >= lastResetTime + resetCooldown)
        {
            ResetCar();
            lastResetTime = Time.time;
        }
    }

    bool IsResetPressed()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(resetKey);
#endif
    }

    void ResetCar()
    {
        // Stop all motion and spinning using Unity 6 physics properties
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Lift clear of obstacles and level pitch/roll while keeping facing direction
        Vector3 uprightPosition = transform.position + Vector3.up * liftHeight;
        Quaternion uprightRotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);

        rb.position = uprightPosition;
        rb.rotation = uprightRotation;
        transform.SetPositionAndRotation(uprightPosition, uprightRotation);
    }
}