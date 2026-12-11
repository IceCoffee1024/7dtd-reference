using System;
using UnityEngine;

// Token: 0x02001258 RID: 4696
[RequireComponent(typeof(Animator))]
public class SleeperPreview : MonoBehaviour
{
	// Token: 0x06009597 RID: 38295 RVA: 0x0038AE2B File Offset: 0x0038902B
	[PublicizedFrom(EAccessModifier.Private)]
	public void Awake()
	{
		this.animator = base.GetComponent<Animator>();
	}

	// Token: 0x06009598 RID: 38296 RVA: 0x000027FC File Offset: 0x000009FC
	public void SetPose(int pose)
	{
	}

	// Token: 0x06009599 RID: 38297 RVA: 0x0038AE39 File Offset: 0x00389039
	public void SetRotation(float rot)
	{
		base.transform.rotation = Quaternion.AngleAxis(rot, Vector3.up);
	}

	// Token: 0x0400700B RID: 28683
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Animator animator;
}
