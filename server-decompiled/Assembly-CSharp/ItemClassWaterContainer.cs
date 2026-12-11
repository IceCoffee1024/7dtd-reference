using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000609 RID: 1545
[Preserve]
public class ItemClassWaterContainer : ItemClass
{
	// Token: 0x17000546 RID: 1350
	// (get) Token: 0x0600328E RID: 12942 RVA: 0x001478B0 File Offset: 0x00145AB0
	// (set) Token: 0x0600328F RID: 12943 RVA: 0x001478B8 File Offset: 0x00145AB8
	public int MaxMass
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x06003290 RID: 12944 RVA: 0x001478C4 File Offset: 0x00145AC4
	public override void Init()
	{
		base.Init();
		float num = 0f;
		this.Properties.ParseFloat("WaterCapacity", ref num);
		this.MaxMass = Mathf.Clamp((int)(num * 19500f), 0, 65535);
		this.Properties.ParseFloat("InitialFillRatio", ref this.initialFillRatio);
		this.initialFillRatio = Mathf.Clamp(this.initialFillRatio, 0f, 1f);
	}

	// Token: 0x06003291 RID: 12945 RVA: 0x00147939 File Offset: 0x00145B39
	public override int GetInitialMetadata(ItemValue _itemValue)
	{
		return (int)((float)this.MaxMass * this.initialFillRatio);
	}

	// Token: 0x040027C0 RID: 10176
	[PublicizedFrom(EAccessModifier.Private)]
	public const string PropWaterCapacity = "WaterCapacity";

	// Token: 0x040027C1 RID: 10177
	[PublicizedFrom(EAccessModifier.Private)]
	public const string PropInitFillRatio = "InitialFillRatio";

	// Token: 0x040027C3 RID: 10179
	[PublicizedFrom(EAccessModifier.Private)]
	public float initialFillRatio;
}
