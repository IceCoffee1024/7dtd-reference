using System;

// Token: 0x02001398 RID: 5016
public class BoundaryProjectorTreasure : BoundaryProjector
{
	// Token: 0x170012E6 RID: 4838
	// (get) Token: 0x06009D9B RID: 40347 RVA: 0x003B99C8 File Offset: 0x003B7BC8
	// (set) Token: 0x06009D9C RID: 40348 RVA: 0x003B99D0 File Offset: 0x003B7BD0
	public bool WithinRadius
	{
		get
		{
			return this.withinRadius;
		}
		set
		{
			if (this.withinRadius != value)
			{
				this.withinRadius = value;
				this.HandleWithinRadiusChange();
			}
		}
	}

	// Token: 0x170012E7 RID: 4839
	// (get) Token: 0x06009D9D RID: 40349 RVA: 0x003B99E8 File Offset: 0x003B7BE8
	public float CurrentRadius
	{
		get
		{
			return this.ProjectorList[0].Projector.orthographicSize;
		}
	}

	// Token: 0x06009D9E RID: 40350 RVA: 0x003B9A00 File Offset: 0x003B7C00
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SetupProjectors()
	{
		base.SetAlpha(0, 1f);
		base.SetAutoRotate(0, true, 2f);
	}

	// Token: 0x06009D9F RID: 40351 RVA: 0x003B9A1B File Offset: 0x003B7C1B
	[PublicizedFrom(EAccessModifier.Protected)]
	public void HandleWithinRadiusChange()
	{
		base.SetGlow(0, this.withinRadius);
	}

	// Token: 0x040076F8 RID: 30456
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool withinRadius;
}
