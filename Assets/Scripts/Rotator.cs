using UnityEngine;

// Memutar PickUp terus-menerus. Pasang di prefab PickUp.
public class Rotator : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(new Vector3(15, 30, 45) * Time.deltaTime);
    }
}
