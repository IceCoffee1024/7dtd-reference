using System;
using UnityEngine;

// Token: 0x0200075D RID: 1885
public class NavObjectSettings
{
	// Token: 0x06003861 RID: 14433 RVA: 0x001719DC File Offset: 0x0016FBDC
	public virtual void Init()
	{
		this.Properties.ParseString("sprite_name", ref this.SpriteName);
		this.Properties.ParseFloat("min_distance", ref this.MinDistance);
		this.Properties.ParseFloat("max_distance", ref this.MaxDistance);
		this.Properties.ParseVec("offset", ref this.Offset);
		this.Properties.ParseColor("color", ref this.Color);
		this.Properties.ParseBool("has_pulse", ref this.HasPulse);
	}

	// Token: 0x04002E18 RID: 11800
	public DynamicProperties Properties;

	// Token: 0x04002E19 RID: 11801
	public string SpriteName = "";

	// Token: 0x04002E1A RID: 11802
	public float MinDistance;

	// Token: 0x04002E1B RID: 11803
	public float MaxDistance = -1f;

	// Token: 0x04002E1C RID: 11804
	public Vector3 Offset;

	// Token: 0x04002E1D RID: 11805
	public Color Color = Color.white;

	// Token: 0x04002E1E RID: 11806
	public bool HasPulse;
}
