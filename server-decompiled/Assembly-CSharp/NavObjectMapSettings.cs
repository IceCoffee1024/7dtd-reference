using System;
using System.Globalization;
using UnityEngine;

// Token: 0x0200075E RID: 1886
public class NavObjectMapSettings : NavObjectSettings
{
	// Token: 0x06003863 RID: 14435 RVA: 0x00171A98 File Offset: 0x0016FC98
	public override void Init()
	{
		base.Init();
		this.Properties.ParseInt("layer", ref this.Layer);
		if (this.Properties.Values.ContainsKey("icon_scale"))
		{
			this.IconScale = StringParsers.ParseFloat(this.Properties.Values["icon_scale"], 0, -1, NumberStyles.Any);
			this.IconScaleVector = new Vector3(this.IconScale, this.IconScale, this.IconScale);
		}
		this.Properties.ParseBool("adjust_center", ref this.AdjustCenter);
		this.Properties.ParseBool("use_rotation", ref this.UseRotation);
	}

	// Token: 0x04002E1F RID: 11807
	public int Layer;

	// Token: 0x04002E20 RID: 11808
	public float IconScale = 1f;

	// Token: 0x04002E21 RID: 11809
	public Vector3 IconScaleVector = Vector3.one;

	// Token: 0x04002E22 RID: 11810
	public bool UseRotation;

	// Token: 0x04002E23 RID: 11811
	public bool AdjustCenter;
}
