using UnityEngine;

public class Caps : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.collider.CompareTag("Ground"))
        Destroy(gameObject);
    }
    private void OnCollisionStay(Collision collision)
    {
        if(collision.collider.CompareTag("Ground"))
        Destroy(gameObject);
    }
}
