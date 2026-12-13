using UnityEngine;

// Kamera mengikuti bola tanpa ikut berputar.
// Pasang di Main Camera, lalu seret objek Player ke field "player".
public class CameraController : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset;

    void Start()
    {
        offset = transform.position - player.transform.position;
    }

    // LateUpdate dijalankan setelah semua Update, jadi posisi bola sudah final
    void LateUpdate()
    {
        transform.position = player.transform.position + offset;
    }
}
