using System;

// Token: 0x020000E7 RID: 231
public class GorePrefab : RootTransformRefEntity
{
	// Token: 0x17000061 RID: 97
	// (set) Token: 0x060005D2 RID: 1490 RVA: 0x00029DF1 File Offset: 0x00027FF1
	public bool restoreState
	{
		set
		{
			this._restoreState = value;
		}
	}

	// Token: 0x060005D3 RID: 1491 RVA: 0x00029DFC File Offset: 0x00027FFC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Start()
	{
		base.Start();
		if (!this._restoreState && this.RootTransform != null && this.Sound != null && this.Sound != string.Empty)
		{
			this.RootTransform.GetComponent<Entity>().PlayOneShot(this.Sound, false, false, false, null, 1f);
		}
	}

	// Token: 0x04000684 RID: 1668
	public string Sound;

	// Token: 0x04000685 RID: 1669
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool _restoreState;
}
