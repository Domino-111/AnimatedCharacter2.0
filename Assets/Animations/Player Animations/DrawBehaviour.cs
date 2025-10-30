using UnityEngine;

public class DrawBehaviour : StateMachineBehaviour
{
    public float swordTrigger = 0.5f;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetLayerWeight(1, 1); // 1 = Attack Layer


    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (stateInfo.normalizedTime > swordTrigger)
        {
            animator.GetComponentInParent<PlayerMovement>().sword.SetActive(true);
        }
    }
}
