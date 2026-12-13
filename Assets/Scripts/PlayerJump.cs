using UnityEngine;
using UnityEngine.InputSystem;

// MODIFIKASI: bola bisa melompat dengan tombol Space, tapi hanya saat menyentuh tanah
// (tidak bisa lompat berkali-kali di udara).
// Pasang di objek Player, di samping PlayerController.
// Butuh action bernama "Jump" (Button, binding Space) di Input Actions.
[RequireComponent(typeof(Rigidbody))]
public class PlayerJump : MonoBehaviour
{
    public float jumpForce = 6f;
    public float groundCheckDistance = 0.6f; // sedikit lebih dari jari-jari bola (0.5)

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    bool IsGrounded()
    {
        // Abaikan trigger supaya PickUp di bawah bola tidak dianggap tanah
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance,
                               Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    // Dipanggil oleh Player Input (Send Messages) untuk action "Jump"
    void OnJump(InputValue value)
    {
        if (value.isPressed && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
}
