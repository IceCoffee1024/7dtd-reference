using System;
using System.Collections.Generic;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016E5 RID: 5861
	[EventTitle("ToolBeltUsageEvent")]
	public class ToolBeltUsageEventData : BaseEventData
	{
		// Token: 0x17001700 RID: 5888
		// (get) Token: 0x0600B7BC RID: 47036 RVA: 0x00441BD9 File Offset: 0x0043FDD9
		public override string EventType
		{
			get
			{
				return "toolbelt_usage";
			}
		}

		// Token: 0x17001701 RID: 5889
		// (get) Token: 0x0600B7BD RID: 47037 RVA: 0x00441BE0 File Offset: 0x0043FDE0
		// (set) Token: 0x0600B7BE RID: 47038 RVA: 0x00441BE8 File Offset: 0x0043FDE8
		[JsonProperty(PropertyName = "server_id")]
		[Description("Id of the connected server")]
		public string ServerId { get; set; }

		// Token: 0x17001702 RID: 5890
		// (get) Token: 0x0600B7BF RID: 47039 RVA: 0x00441BF1 File Offset: 0x0043FDF1
		// (set) Token: 0x0600B7C0 RID: 47040 RVA: 0x00441BF9 File Offset: 0x0043FDF9
		[JsonProperty(PropertyName = "save_id")]
		[Description("Unique Id of the world save")]
		public string SaveId { get; set; }

		// Token: 0x0400896D RID: 35181
		[JsonProperty(PropertyName = "toolbelt_change_ts")]
		[Description("The moment when the player equipped or removed the item.")]
		[DateTimeFormat]
		public string ToolbeltChangeTimestamp;

		// Token: 0x0400896E RID: 35182
		[JsonProperty(PropertyName = "player_level")]
		[Description("The current level of the player at the time of equipping the item.")]
		public int PlayerLevel;

		// Token: 0x0400896F RID: 35183
		[JsonProperty(PropertyName = "personal_game_stage")]
		[Description("The current personal game Stage of the player at the time of equipping the item.")]
		public int PersonalGameStage;

		// Token: 0x04008970 RID: 35184
		[JsonProperty(PropertyName = "toolbelt_slot")]
		[Description("the index number of the slot")]
		public int ToolbeltSlot;

		// Token: 0x04008971 RID: 35185
		[JsonProperty(PropertyName = "item_name")]
		[Description("the name of the item being equipped (watch out of localization)")]
		public string ItemName;

		// Token: 0x04008972 RID: 35186
		[JsonProperty(PropertyName = "stats_enhanced")]
		[Description("List of stats enhanced on the item")]
		public object StatsEnhanced;

		// Token: 0x04008973 RID: 35187
		[JsonProperty(PropertyName = "passive_effects")]
		[Description("An object containing of the passive effects on the item")]
		public object PassiveEffects;

		// Token: 0x04008974 RID: 35188
		[JsonProperty(PropertyName = "quality")]
		[Description("the quality of the item. Can be null")]
		public int? Quality;

		// Token: 0x04008975 RID: 35189
		[JsonProperty(PropertyName = "mod_slots")]
		[Description("Mods on the item")]
		public IEnumerable<ToolBeltUsageEventData.ModificationData> ModSlots;

		// Token: 0x04008976 RID: 35190
		[JsonProperty(PropertyName = "tags")]
		[Description("the list of tags on the item (Not localized value)")]
		public object Tags;

		// Token: 0x04008977 RID: 35191
		[JsonProperty(PropertyName = "current_degradation")]
		[Description("The current level of degradation on the item")]
		public float? CurrentDegradation;

		// Token: 0x04008978 RID: 35192
		[JsonProperty(PropertyName = "item_type")]
		[Description("The item type")]
		public string ItemType;

		// Token: 0x04008979 RID: 35193
		[JsonProperty(PropertyName = "stack_size")]
		[Description("The stack size")]
		public int? StackSize;

		// Token: 0x0400897A RID: 35194
		[JsonProperty(PropertyName = "previous_item_name")]
		[Description("The name of the item that was previously there ?")]
		public string PreviousItemName;

		// Token: 0x0400897B RID: 35195
		[JsonProperty(PropertyName = "groups")]
		[Description("what is the item group")]
		public object Groups;

		// Token: 0x0400897C RID: 35196
		[JsonProperty(PropertyName = "properties")]
		[Description("all property on the item")]
		public object Properties;

		// Token: 0x0400897D RID: 35197
		[JsonProperty(PropertyName = "change_type")]
		[Description("The type of change that caused the toolbelt to update.")]
		public string ChangeType;

		// Token: 0x020016E6 RID: 5862
		public enum ChangeTypes
		{
			// Token: 0x0400897F RID: 35199
			RemovedCrafting,
			// Token: 0x04008980 RID: 35200
			AddedCrafting,
			// Token: 0x04008981 RID: 35201
			RemovedConsumedStack,
			// Token: 0x04008982 RID: 35202
			RemovedDropped,
			// Token: 0x04008983 RID: 35203
			AddedInventory,
			// Token: 0x04008984 RID: 35204
			RemovedInventory,
			// Token: 0x04008985 RID: 35205
			ChangedMod,
			// Token: 0x04008986 RID: 35206
			TwitchAction,
			// Token: 0x04008987 RID: 35207
			RemovedScrap,
			// Token: 0x04008988 RID: 35208
			AddedLoot,
			// Token: 0x04008989 RID: 35209
			RemovedWear,
			// Token: 0x0400898A RID: 35210
			ChangeDye
		}

		// Token: 0x020016E7 RID: 5863
		[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
		public readonly struct ModificationData
		{
			// Token: 0x0600B7C2 RID: 47042 RVA: 0x00441C02 File Offset: 0x0043FE02
			public ModificationData(string name, int? quality)
			{
				this.Name = name;
				this.Quality = quality;
			}

			// Token: 0x0400898B RID: 35211
			[JsonConverter(typeof(TruncateStringSerializerConverter))]
			public readonly string Name;

			// Token: 0x0400898C RID: 35212
			public readonly int? Quality;
		}

		// Token: 0x020016E8 RID: 5864
		[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
		public readonly struct StatsData
		{
			// Token: 0x0600B7C3 RID: 47043 RVA: 0x00441C12 File Offset: 0x0043FE12
			public StatsData(string name)
			{
				this.StatName = name;
			}

			// Token: 0x0400898D RID: 35213
			[JsonConverter(typeof(TruncateStringSerializerConverter))]
			public readonly string StatName;
		}
	}
}
