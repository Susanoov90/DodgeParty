using UnityEngine;

public class TestGravity : MonoBehaviour
{
    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = true;
            rb.isKinematic = false;
            Debug.Log("Gravity applied to object!");
        }
        else
        {
            Debug.LogError("No Rigidbody attached to the object.");
        }
    }
}
