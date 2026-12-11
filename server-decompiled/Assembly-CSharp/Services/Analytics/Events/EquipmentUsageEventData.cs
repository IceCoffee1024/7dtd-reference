using System;
using System.Collections.Generic;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016CA RID: 5834
	[EventTitle("Equipment Usage")]
	public class EquipmentUsageEventData : BaseEventData
	{
		// Token: 0x1700164F RID: 5711
		// (get) Token: 0x0600B655 RID: 46677 RVA: 0x00440B6D File Offset: 0x0043ED6D
		public override string EventType
		{
			get
			{
				return "equipment_usage";
			}
		}

		// Token: 0x04008883 RID: 34947
		[JsonProperty(PropertyName = "server_id")]
		[Description("Id of the connected server, null if not in one")]
		public string ServerId;

		// Token: 0x04008884 RID: 34948
		[JsonProperty(PropertyName = "save_id")]
		[Description("Unique Id of the world save")]
		public string SaveId;

		// Token: 0x04008885 RID: 34949
		[JsonProperty(PropertyName = "equipment_change_ts")]
		[Description("The moment when the player equipped the item")]
		[DateTimeFormat]
		public string EquipmentChangeTimestamp;

		// Token: 0x04008886 RID: 34950
		[JsonProperty(PropertyName = "player_level")]
		[Description("The current level of the player at the time of equipping the item")]
		public int PlayerLevel;

		// Token: 0x04008887 RID: 34951
		[JsonProperty(PropertyName = "personal_game_stage")]
		[Description("The current personal  game Stage of the player at the time of equipping the item")]
		public int PersonalGameStage;

		// Token: 0x04008888 RID: 34952
		[JsonProperty(PropertyName = "source")]
		[Description("The source from which the item came")]
		public string Source;

		// Token: 0x04008889 RID: 34953
		[JsonProperty(PropertyName = "equipment_name")]
		[Description("The name of the item (truncated to the first 50 characters)")]
		[JsonConverter(typeof(TruncateStringSerializerConverter))]
		public string EquipmentName;

		// Token: 0x0400888A RID: 34954
		[JsonProperty(PropertyName = "equipment_slot")]
		[Description("The slot where the equipment goes")]
		public string EquipmentSlot;

		// Token: 0x0400888B RID: 34955
		[JsonProperty(PropertyName = "equipment_tags")]
		[Description("The list of tags on the item")]
		public object EquipmentTags;

		// Token: 0x0400888C RID: 34956
		[JsonProperty(PropertyName = "quality")]
		[Description("The quality of the Item")]
		public int? Quality;

		// Token: 0x0400888D RID: 34957
		[JsonProperty(PropertyName = "mod_slots")]
		[Description("Name and quality of the equipped mods")]
		public IEnumerable<EquipmentUsageEventData.ModificationData> ModSlots;

		// Token: 0x0400888E RID: 34958
		[JsonProperty(PropertyName = "passive_effects")]
		[Description("An object containing of the passive effects on the item")]
		public object PassiveEffects;

		// Token: 0x0400888F RID: 34959
		[JsonProperty(PropertyName = "stats")]
		[Description("List of boosted stats on the item and their values")]
		public object Stats;

		// Token: 0x04008890 RID: 34960
		[JsonProperty(PropertyName = "current_degradation")]
		[Description("Current level of degradation on the item")]
		public float? CurrentDegradation;

		// Token: 0x04008891 RID: 34961
		[JsonProperty(PropertyName = "previous_equipment")]
		[Description("The name of the item that replaced by the new piece (truncated to the first 50 characters). NULL if previously no equipment")]
		[JsonConverter(typeof(TruncateStringSerializerConverter))]
		public string PreviousEquipment;

		// Token: 0x020016CB RID: 5835
		[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
		public readonly struct ModificationData
		{
			// Token: 0x0600B657 RID: 46679 RVA: 0x00440B74 File Offset: 0x0043ED74
			public ModificationData(string name, int? quality)
			{
				this.Name = name;
				this.Quality = quality;
			}

			// Token: 0x04008892 RID: 34962
			[JsonConverter(typeof(TruncateStringSerializerConverter))]
			public readonly string Name;

			// Token: 0x04008893 RID: 34963
			public readonly int? Quality;
		}
	}
}
