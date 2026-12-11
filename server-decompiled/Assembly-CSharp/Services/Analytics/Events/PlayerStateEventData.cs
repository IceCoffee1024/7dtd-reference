using System;
using System.Collections.Generic;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016DB RID: 5851
	[EventTitle("Player State Event")]
	public class PlayerStateEventData : BaseEventData
	{
		// Token: 0x170016BF RID: 5823
		// (get) Token: 0x0600B736 RID: 46902 RVA: 0x00441387 File Offset: 0x0043F587
		public override string EventType
		{
			get
			{
				return "player_state";
			}
		}

		// Token: 0x170016C0 RID: 5824
		// (get) Token: 0x0600B737 RID: 46903 RVA: 0x0044138E File Offset: 0x0043F58E
		// (set) Token: 0x0600B738 RID: 46904 RVA: 0x00441396 File Offset: 0x0043F596
		[JsonProperty(PropertyName = "server_id")]
		[Description("Id of the connected server")]
		public string ServerId { get; set; }

		// Token: 0x170016C1 RID: 5825
		// (get) Token: 0x0600B739 RID: 46905 RVA: 0x0044139F File Offset: 0x0043F59F
		// (set) Token: 0x0600B73A RID: 46906 RVA: 0x004413A7 File Offset: 0x0043F5A7
		[JsonProperty(PropertyName = "save_id")]
		[Description("Unique Id of the world save")]
		public string SaveId { get; set; }

		// Token: 0x0400890F RID: 35087
		[JsonProperty(PropertyName = "state_ts")]
		[Description("time of evetn trigger")]
		[DateTimeFormat]
		public string StateTimestamp;

		// Token: 0x04008910 RID: 35088
		[JsonProperty(PropertyName = "elapsed_time")]
		[Description("cumulative number of seconds online on this server at the time of trigger")]
		public int ElapsedTime;

		// Token: 0x04008911 RID: 35089
		[JsonProperty(PropertyName = "trigger_reason")]
		[Description("Reason for trigger change")]
		public string TriggerReason;

		// Token: 0x04008912 RID: 35090
		[JsonProperty(PropertyName = "trigger_source")]
		[Description("What is the source of the condition")]
		public string TriggerSource;

		// Token: 0x04008913 RID: 35091
		[JsonProperty(PropertyName = "conditions_added")]
		[Description("usualy the one condition added from a Conditon Acquired trigger")]
		public object ConditionsAdded;

		// Token: 0x04008914 RID: 35092
		[JsonProperty(PropertyName = "conditions_removed")]
		[Description("usualy the one conditions added from a Condition Acquired trigger")]
		public object ConditionsRemoved;

		// Token: 0x04008915 RID: 35093
		[JsonProperty(PropertyName = "active_conditions")]
		[Description("A tally of all conditions currently active. (included those from conditions_added) ")]
		public IEnumerable<PlayerStateEventData.ActiveConditionData> ActiveConditions;

		// Token: 0x020016DC RID: 5852
		public enum triggerReasons
		{
			// Token: 0x04008917 RID: 35095
			ServerStartState,
			// Token: 0x04008918 RID: 35096
			ConditionAquired,
			// Token: 0x04008919 RID: 35097
			ConditionRemoved,
			// Token: 0x0400891A RID: 35098
			ConditionReset,
			// Token: 0x0400891B RID: 35099
			PlayerDeath
		}

		// Token: 0x020016DD RID: 5853
		[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
		public struct ActiveConditionData
		{
			// Token: 0x170016C2 RID: 5826
			// (get) Token: 0x0600B73C RID: 46908 RVA: 0x004413B0 File Offset: 0x0043F5B0
			// (set) Token: 0x0600B73D RID: 46909 RVA: 0x004413B8 File Offset: 0x0043F5B8
			[JsonProperty(PropertyName = "condition_name")]
			public string ConditionName { readonly get; set; }
		}
	}
}
