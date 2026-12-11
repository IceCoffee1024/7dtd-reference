using System;
using UnityEngine;

// Token: 0x020013A9 RID: 5033
public class SpeedTreeMotionVectorHelper : MonoBehaviour
{
	// Token: 0x06009E39 RID: 40505 RVA: 0x003BE10F File Offset: 0x003BC30F
	public void Init(Renderer renderer)
	{
		this.renderer = renderer;
	}

	// Token: 0x06009E3A RID: 40506 RVA: 0x003BE118 File Offset: 0x003BC318
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnBecameVisible()
	{
		if (!SpeedTreeWindHistoryBufferManager.Instance.TryRegisterActiveRenderer(this.renderer))
		{
			Debug.LogError("Failed to register tree renderer.");
			base.enabled = false;
		}
	}

	// Token: 0x06009E3B RID: 40507 RVA: 0x003BE13D File Offset: 0x003BC33D
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnBecameInvisible()
	{
		SpeedTreeWindHistoryBufferManager.Instance.DeregisterActiveRenderer(this.renderer);
	}

	// Token: 0x040077B1 RID: 30641
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Renderer renderer;
}
