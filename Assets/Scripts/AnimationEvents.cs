using UnityEngine;
using UnityEngine.UI;

public class AnimationEvents : MonoBehaviour
{
    private Playable actor;
    void Start()
    {
        actor = gameObject.GetComponentInParent<Playable>();
    }

    public void PickUp()
    {
        actor.OnPickUp();
    }
    public void Shoot()
    {
        actor.OnShoot();
    }

}
