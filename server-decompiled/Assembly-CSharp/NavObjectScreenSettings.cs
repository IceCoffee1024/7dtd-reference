using System;
using UnityEngine;

// Token: 0x02000762 RID: 1890
public class NavObjectScreenSettings : NavObjectSettings
{
	// Token: 0x06003869 RID: 14441 RVA: 0x00171E6C File Offset: 0x0017006C
	public override void Init()
	{
		base.Init();
		this.Properties.ParseEnum<NavObjectScreenSettings.ShowTextTypes>("text_type", ref this.ShowTextType);
		this.Properties.ParseFloat("fade_percent", ref this.FadePercent);
		this.Properties.ParseBool("show_offscreen", ref this.ShowOffScreen);
		this.Properties.ParseBool("use_head_offset", ref this.UseHeadOffset);
		this.Properties.ParseFloat("sprite_size", ref this.SpriteSize);
		this.Properties.ParseColor("sprite_fill_color", ref this.SpriteFillColor);
		this.Properties.ParseEnum<NavObjectScreenSettings.SpriteFillTypes>("sprite_fill_type", ref this.SpriteFillType);
		this.Properties.ParseString("sprite_fill_name", ref this.SpriteFillName);
		this.Properties.ParseString("sub_sprite_name", ref this.SubSpriteName);
		this.Properties.ParseVec("sub_sprite_offset", ref this.SubSpriteOffset);
		this.Properties.ParseFloat("sub_sprite_size", ref this.SubSpriteSize);
		this.Properties.ParseInt("font_size", ref this.FontSize);
		this.Properties.ParseColor("font_color", ref this.FontColor);
		this.FadeEndDistance = (this.MaxDistance - this.MinDistance) * this.FadePercent;
	}

	// Token: 0x04002E37 RID: 11831
	public NavObjectScreenSettings.ShowTextTypes ShowTextType;

	// Token: 0x04002E38 RID: 11832
	public int FontSize = 24;

	// Token: 0x04002E39 RID: 11833
	public Color FontColor = Color.white;

	// Token: 0x04002E3A RID: 11834
	public float SpriteSize = 32f;

	// Token: 0x04002E3B RID: 11835
	public float FadePercent = 0.9f;

	// Token: 0x04002E3C RID: 11836
	public float FadeEndDistance;

	// Token: 0x04002E3D RID: 11837
	public bool ShowOffScreen;

	// Token: 0x04002E3E RID: 11838
	public bool UseHeadOffset;

	// Token: 0x04002E3F RID: 11839
	public NavObjectScreenSettings.SpriteFillTypes SpriteFillType;

	// Token: 0x04002E40 RID: 11840
	public string SpriteFillName;

	// Token: 0x04002E41 RID: 11841
	public Color SpriteFillColor = Color.white;

	// Token: 0x04002E42 RID: 11842
	public string SubSpriteName;

	// Token: 0x04002E43 RID: 11843
	public Vector2 SubSpriteOffset;

	// Token: 0x04002E44 RID: 11844
	public float SubSpriteSize = 16f;

	// Token: 0x02000763 RID: 1891
	public enum ShowTextTypes
	{
		// Token: 0x04002E46 RID: 11846
		None,
		// Token: 0x04002E47 RID: 11847
		Distance,
		// Token: 0x04002E48 RID: 11848
		Name,
		// Token: 0x04002E49 RID: 11849
		SpawnName
	}

	// Token: 0x02000764 RID: 1892
	public enum SpriteFillTypes
	{
		// Token: 0x04002E4B RID: 11851
		None,
		// Token: 0x04002E4C RID: 11852
		Health
	}
}
