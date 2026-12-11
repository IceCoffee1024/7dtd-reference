using System;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016D0 RID: 5840
	[EventTitle("CraftingSkillEvent")]
	public class PlayerCraftingSkillEventData : BaseEventData
	{
		// Token: 0x17001661 RID: 5729
		// (get) Token: 0x0600B67A RID: 46714 RVA: 0x00440D7B File Offset: 0x0043EF7B
		public override string EventType
		{
			get
			{
				return "player_crafting_skill_progression";
			}
		}

		// Token: 0x17001662 RID: 5730
		// (get) Token: 0x0600B67B RID: 46715 RVA: 0x00440D82 File Offset: 0x0043EF82
		// (set) Token: 0x0600B67C RID: 46716 RVA: 0x00440D8A File Offset: 0x0043EF8A
		[JsonProperty(PropertyName = "server_id")]
		[Description("Id of the connected server")]
		public string ServerId { get; set; }

		// Token: 0x17001663 RID: 5731
		// (get) Token: 0x0600B67D RID: 46717 RVA: 0x00440D93 File Offset: 0x0043EF93
		// (set) Token: 0x0600B67E RID: 46718 RVA: 0x00440D9B File Offset: 0x0043EF9B
		[JsonProperty(PropertyName = "save_id")]
		[Description("Unique Id of the world save")]
		public string SaveId { get; set; }

		// Token: 0x17001664 RID: 5732
		// (get) Token: 0x0600B67F RID: 46719 RVA: 0x00440DA4 File Offset: 0x0043EFA4
		// (set) Token: 0x0600B680 RID: 46720 RVA: 0x00440DAC File Offset: 0x0043EFAC
		[JsonProperty(PropertyName = "transaction_ts")]
		[DateTimeFormat]
		[Description("Whenever the player uses or gain the server")]
		public string TransactionTimestamp { get; set; }

		// Token: 0x17001665 RID: 5733
		// (get) Token: 0x0600B681 RID: 46721 RVA: 0x00440DB5 File Offset: 0x0043EFB5
		// (set) Token: 0x0600B682 RID: 46722 RVA: 0x00440DBD File Offset: 0x0043EFBD
		[JsonProperty(PropertyName = "elapsed_time")]
		[Description("Cumulative number of seconds online on this server at the time of trigger")]
		public int ElapsedTime { get; set; }

		// Token: 0x17001666 RID: 5734
		// (get) Token: 0x0600B683 RID: 46723 RVA: 0x00440DC6 File Offset: 0x0043EFC6
		// (set) Token: 0x0600B684 RID: 46724 RVA: 0x00440DCE File Offset: 0x0043EFCE
		[JsonProperty(PropertyName = "player_level")]
		[Description("The current level of the player after transaction")]
		public int PlayerLevel { get; set; }

		// Token: 0x17001667 RID: 5735
		// (get) Token: 0x0600B685 RID: 46725 RVA: 0x00440DD7 File Offset: 0x0043EFD7
		// (set) Token: 0x0600B686 RID: 46726 RVA: 0x00440DDF File Offset: 0x0043EFDF
		[JsonProperty(PropertyName = "in_game_days")]
		[Description("The current in-game days of the world at the time of the transaction")]
		public int InGameDays { get; set; }

		// Token: 0x17001668 RID: 5736
		// (get) Token: 0x0600B687 RID: 46727 RVA: 0x00440DE8 File Offset: 0x0043EFE8
		// (set) Token: 0x0600B688 RID: 46728 RVA: 0x00440DF0 File Offset: 0x0043EFF0
		[JsonProperty(PropertyName = "crafting_skill")]
		[Description("The crafting skill track being levelled up")]
		public string CraftingSkill { get; set; }

		// Token: 0x17001669 RID: 5737
		// (get) Token: 0x0600B689 RID: 46729 RVA: 0x00440DF9 File Offset: 0x0043EFF9
		// (set) Token: 0x0600B68A RID: 46730 RVA: 0x00440E01 File Offset: 0x0043F001
		[JsonProperty(PropertyName = "source_type")]
		[Description("The crafting skill track being levelled up")]
		public string SourceType { get; set; }

		// Token: 0x1700166A RID: 5738
		// (get) Token: 0x0600B68B RID: 46731 RVA: 0x00440E0A File Offset: 0x0043F00A
		// (set) Token: 0x0600B68C RID: 46732 RVA: 0x00440E12 File Offset: 0x0043F012
		[JsonProperty(PropertyName = "skill_level_before")]
		[Description("The current in-game days of the world at the time of the transaction")]
		public int SkillLevelBefore { get; set; }

		// Token: 0x1700166B RID: 5739
		// (get) Token: 0x0600B68D RID: 46733 RVA: 0x00440E1B File Offset: 0x0043F01B
		// (set) Token: 0x0600B68E RID: 46734 RVA: 0x00440E23 File Offset: 0x0043F023
		[JsonProperty(PropertyName = "skill_level_after")]
		[Description("The current in-game days of the world at the time of the transaction")]
		public int SkillLevelAfter { get; set; }
	}
}
