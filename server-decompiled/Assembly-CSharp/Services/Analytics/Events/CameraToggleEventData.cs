using System;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016C4 RID: 5828
	[EventTitle("CameraToggle")]
	public class CameraToggleEventData : BaseEventData
	{
		// Token: 0x17001625 RID: 5669
		// (get) Token: 0x0600B601 RID: 46593 RVA: 0x004408CD File Offset: 0x0043EACD
		public override string EventType
		{
			get
			{
				return "camera_toggle";
			}
		}

		// Token: 0x17001626 RID: 5670
		// (get) Token: 0x0600B602 RID: 46594 RVA: 0x004408D4 File Offset: 0x0043EAD4
		// (set) Token: 0x0600B603 RID: 46595 RVA: 0x004408DC File Offset: 0x0043EADC
		[JsonProperty(PropertyName = "server_id")]
		[Description("Id of the connected server, null if not in one")]
		public string ServerId { get; set; }

		// Token: 0x17001627 RID: 5671
		// (get) Token: 0x0600B604 RID: 46596 RVA: 0x004408E5 File Offset: 0x0043EAE5
		// (set) Token: 0x0600B605 RID: 46597 RVA: 0x004408ED File Offset: 0x0043EAED
		[JsonProperty(PropertyName = "save_id")]
		[Description("Unique Id of the world save")]
		public string SaveId { get; set; }

		// Token: 0x17001628 RID: 5672
		// (get) Token: 0x0600B606 RID: 46598 RVA: 0x004408F6 File Offset: 0x0043EAF6
		// (set) Token: 0x0600B607 RID: 46599 RVA: 0x004408FE File Offset: 0x0043EAFE
		[JsonProperty(PropertyName = "elapsed_time")]
		[Description("Cumulative number of seconds online on this server at the time of trigger")]
		public uint ElapsedTime { get; set; }

		// Token: 0x17001629 RID: 5673
		// (get) Token: 0x0600B608 RID: 46600 RVA: 0x00440907 File Offset: 0x0043EB07
		// (set) Token: 0x0600B609 RID: 46601 RVA: 0x0044090F File Offset: 0x0043EB0F
		[JsonProperty(PropertyName = "player_loc")]
		[Description("The coordinates of the player' location at the time of changing cam type.")]
		public string PlayerLocation { get; set; }

		// Token: 0x1700162A RID: 5674
		// (get) Token: 0x0600B60A RID: 46602 RVA: 0x00440918 File Offset: 0x0043EB18
		// (set) Token: 0x0600B60B RID: 46603 RVA: 0x00440920 File Offset: 0x0043EB20
		[JsonProperty(PropertyName = "biome_id")]
		[Description("Id of the biome where they are")]
		public string BiomeId { get; set; }

		// Token: 0x0400885A RID: 34906
		[JsonProperty(PropertyName = "biome_name")]
		[Description("Name of the biome where they are")]
		public string BiomeName;

		// Token: 0x0400885B RID: 34907
		[JsonProperty(PropertyName = "poi_id")]
		[Description("POI ID, NULL if not in a POI")]
		public string PoiId;

		// Token: 0x0400885C RID: 34908
		[JsonProperty(PropertyName = "poi_name")]
		[Description("POI name if in a poi, NULL otherwise. Use the loc key to avoid issues caused by Mods.")]
		public string PoiName;

		// Token: 0x0400885D RID: 34909
		[JsonProperty(PropertyName = "camera_change_ts")]
		[Description("The timestamp when they changed the camera type.")]
		[DateTimeFormat]
		public string CameraChangeTimestamp;

		// Token: 0x0400885E RID: 34910
		[JsonProperty(PropertyName = "camera_type")]
		[Description("The camera type being enabled")]
		public string CameraType;
	}
}
