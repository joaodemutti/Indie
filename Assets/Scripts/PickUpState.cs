using UnityEngine;

public class PickUpState : StateMachineBehaviour
{
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.gameObject.GetComponentInParent<Playable>().OnPickedUp();
    }

}
