using UnityEngine;

public class Gun : MonoBehaviour
{
    public bool IsHolded = true;
    void Start()
    {
        Physics.IgnoreCollision(GetComponent<Collider>(), transform.GetChild(0).GetComponent<Collider>());
    }
}
