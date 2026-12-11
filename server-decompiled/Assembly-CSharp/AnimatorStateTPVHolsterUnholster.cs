using System;
using UnityEngine;

// Token: 0x020000A9 RID: 169
[PublicizedFrom(EAccessModifier.Internal)]
public class AnimatorStateTPVHolsterUnholster : StateMachineBehaviour
{
	// Token: 0x0600033C RID: 828 RVA: 0x00018412 File Offset: 0x00016612
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		animator.GetComponentInParent<EntityAlive>() != null;
	}
}
