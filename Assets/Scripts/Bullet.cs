using NUnit.Framework.Internal;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class Bullet : MonoBehaviour
{
    private Rigidbody rb;
    private TrailRenderer trail;
    public GameObject caps;
    private bool capout;
    void Start()
    {
        trail = GetComponent<TrailRenderer>();
        rb = GetComponent<Rigidbody>();
        Destroy(gameObject, 0.5f);
    }

    void FixedUpdate(){
        Vector3 velocity = rb.linearVelocity;
        Vector3 move = velocity * Time.fixedDeltaTime;

        if (Physics.Raycast(transform.position, velocity.normalized, out RaycastHit hit, move.magnitude,LayerMask.GetMask("Character")))
        {
            var pos = hit.point + hit.normal * 0.01f;

            float bounceFactor = 0.05f;  // Energy retained after bounce (30%)
            float friction = 0.4f;      // How much to reduce tangent velocity

            // Reflect velocity
            Vector3 reflected = Vector3.Reflect(velocity, hit.normal) * bounceFactor;

            // Calculate tangent component (sliding along surface)
            Vector3 tangent = reflected - Vector3.Project(reflected, hit.normal);

            // Reduce tangent velocity to simulate friction
            reflected -= tangent * friction;

            // Apply new velocity with bounce and friction
            if (!capout)
            {
                Debug.Log(hit.collider.gameObject.name);
                capout = true;
                Destroy(gameObject);
                caps = Instantiate(caps, pos, Quaternion.identity);
                caps.GetComponent<Rigidbody>().linearVelocity = reflected;
                Damage(hit.collider.gameObject);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision.gameObject.name);
        if (!capout)
        {
            capout = true;
            Destroy(gameObject);
            caps = Instantiate(caps, transform.position, Quaternion.identity);
            caps.GetComponent<Rigidbody>().linearVelocity = rb.linearVelocity;
            Damage(collision.collider.gameObject);
        }
    }
    
    public void Damage(GameObject collider)
    {
        if (collider.transform.GetComponentInParent<Playable>() is Playable playable)
            playable.OnDamage(collider.gameObject.name);
    }


}
