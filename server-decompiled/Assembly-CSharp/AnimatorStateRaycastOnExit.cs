using System;
using UnityEngine;

// Token: 0x020000A7 RID: 167
[SharedBetweenAnimators]
public class AnimatorStateRaycastOnExit : StateMachineBehaviour
{
	// Token: 0x06000339 RID: 825 RVA: 0x000183FA File Offset: 0x000165FA
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		animator.ResetTrigger("WeaponFire");
		animator.ResetTrigger("PowerAttack");
	}
}
