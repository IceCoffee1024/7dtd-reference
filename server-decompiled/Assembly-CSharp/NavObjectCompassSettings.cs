using System;
using System.Globalization;
using UnityEngine;

// Token: 0x0200075F RID: 1887
public class NavObjectCompassSettings : NavObjectSettings
{
	// Token: 0x170005B6 RID: 1462
	// (get) Token: 0x06003865 RID: 14437 RVA: 0x00171B66 File Offset: 0x0016FD66
	public bool ShowVerticalCompassIcons
	{
		get
		{
			return this.UpSpriteName != "" || this.DownSpriteName != "";
		}
	}

	// Token: 0x06003866 RID: 14438 RVA: 0x00171B8C File Offset: 0x0016FD8C
	public override void Init()
	{
		base.Init();
		this.Properties.ParseBool("icon_clamped", ref this.IconClamped);
		this.Properties.ParseFloat("min_icon_scale", ref this.MinCompassIconScale);
		this.Properties.ParseFloat("max_icon_scale", ref this.MaxCompassIconScale);
		this.Properties.ParseFloat("min_fade_percent", ref this.MinFadePercent);
		this.MaxScaleDistance = this.MaxDistance;
		this.Properties.ParseFloat("max_scale_distance", ref this.MaxScaleDistance);
		this.Properties.ParseString("up_sprite_name", ref this.UpSpriteName);
		this.Properties.ParseString("down_sprite_name", ref this.DownSpriteName);
		this.Properties.ParseFloat("show_up_offset", ref this.ShowUpOffset);
		this.Properties.ParseFloat("show_down_offset", ref this.ShowDownOffset);
		if (this.Properties.Values.ContainsKey("hot_zone_type"))
		{
			NavObjectCompassSettings.HotZoneSettings.HotZoneTypes hotZoneTypes = NavObjectCompassSettings.HotZoneSettings.HotZoneTypes.None;
			if (!Enum.TryParse<NavObjectCompassSettings.HotZoneSettings.HotZoneTypes>(this.Properties.Values["hot_zone_type"], out hotZoneTypes))
			{
				hotZoneTypes = NavObjectCompassSettings.HotZoneSettings.HotZoneTypes.None;
			}
			if (hotZoneTypes != NavObjectCompassSettings.HotZoneSettings.HotZoneTypes.None)
			{
				this.HotZone = new NavObjectCompassSettings.HotZoneSettings();
				this.HotZone.HotZoneType = hotZoneTypes;
				this.Properties.ParseString("hot_zone_sprite", ref this.HotZone.SpriteName);
				if (this.Properties.Values.ContainsKey("hot_zone_sprite"))
				{
					this.HotZone.SpriteName = this.Properties.Values["hot_zone_sprite"];
				}
				if (this.Properties.Values.ContainsKey("hot_zone_color"))
				{
					this.HotZone.Color = StringParsers.ParseColor32(this.Properties.Values["hot_zone_color"]);
				}
				if (this.Properties.Values.ContainsKey("hot_zone_distance"))
				{
					this.HotZone.CustomDistance = StringParsers.ParseFloat(this.Properties.Values["hot_zone_distance"], 0, -1, NumberStyles.Any);
				}
			}
		}
		if (this.Properties.Values.ContainsKey("depth_offset"))
		{
			this.DepthOffset = StringParsers.ParseSInt32(this.Properties.Values["depth_offset"], 0, -1, NumberStyles.Integer);
		}
	}

	// Token: 0x04002E24 RID: 11812
	public bool IconClamped;

	// Token: 0x04002E25 RID: 11813
	public float MinCompassIconScale = 0.5f;

	// Token: 0x04002E26 RID: 11814
	public float MaxCompassIconScale = 1.25f;

	// Token: 0x04002E27 RID: 11815
	public float MaxScaleDistance = -1f;

	// Token: 0x04002E28 RID: 11816
	public float MinFadePercent = -1f;

	// Token: 0x04002E29 RID: 11817
	public string UpSpriteName = "";

	// Token: 0x04002E2A RID: 11818
	public string DownSpriteName = "";

	// Token: 0x04002E2B RID: 11819
	public float ShowUpOffset = 3f;

	// Token: 0x04002E2C RID: 11820
	public float ShowDownOffset = -2f;

	// Token: 0x04002E2D RID: 11821
	public int DepthOffset;

	// Token: 0x04002E2E RID: 11822
	public NavObjectCompassSettings.HotZoneSettings HotZone;

	// Token: 0x02000760 RID: 1888
	public class HotZoneSettings
	{
		// Token: 0x04002E2F RID: 11823
		public NavObjectCompassSettings.HotZoneSettings.HotZoneTypes HotZoneType;

		// Token: 0x04002E30 RID: 11824
		public string SpriteName = "";

		// Token: 0x04002E31 RID: 11825
		public Color Color = Color.white;

		// Token: 0x04002E32 RID: 11826
		public float CustomDistance = -1f;

		// Token: 0x02000761 RID: 1889
		public enum HotZoneTypes
		{
			// Token: 0x04002E34 RID: 11828
			None,
			// Token: 0x04002E35 RID: 11829
			Treasure,
			// Token: 0x04002E36 RID: 11830
			Custom
		}
	}
}
