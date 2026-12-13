using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// Skrip utama dari tutorial Roll-a-Ball (Unity Learn).
// Pasang di objek Player (Sphere + Rigidbody + Player Input).
public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;

    private Rigidbody rb;
    private int count;
    private int totalPickUps;
    private float movementX;
    private float movementY;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        // Hitung jumlah PickUp otomatis, jadi tidak perlu angka 12 yang ditulis langsung
        totalPickUps = GameObject.FindGameObjectsWithTag("PickUp").Length;
        winTextObject.SetActive(false);
        SetCountText();
    }

    // Dipanggil oleh komponen Player Input (Behavior: Send Messages) untuk action "Move"
    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();
        }
    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();
        if (count >= totalPickUps)
        {
            winTextObject.SetActive(true);
        }
    }
}
