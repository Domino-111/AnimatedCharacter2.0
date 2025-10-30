using UnityEngine;

public class SheathBehaviour : StateMachineBehaviour
{
    public float swordTrigger = 0.8f;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {

    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetLayerWeight(1, 0); // 1 = Attack Layer
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (stateInfo.normalizedTime > swordTrigger)
        {
            animator.GetComponentInParent<PlayerMovement>().sword.SetActive(false);
        }
    }
}
