using System;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016DA RID: 5850
	[EventTitle("SkillPointEvent")]
	public class PlayerSkillPointEventData : BaseEventData
	{
		// Token: 0x170016B0 RID: 5808
		// (get) Token: 0x0600B718 RID: 46872 RVA: 0x00441292 File Offset: 0x0043F492
		public override string EventType
		{
			get
			{
				return "player_skill_points";
			}
		}

		// Token: 0x170016B1 RID: 5809
		// (get) Token: 0x0600B719 RID: 46873 RVA: 0x00441299 File Offset: 0x0043F499
		// (set) Token: 0x0600B71A RID: 46874 RVA: 0x004412A1 File Offset: 0x0043F4A1
		[JsonProperty(PropertyName = "server_id")]
		[Description("Id of the connected server")]
		public string ServerId { get; set; }

		// Token: 0x170016B2 RID: 5810
		// (get) Token: 0x0600B71B RID: 46875 RVA: 0x004412AA File Offset: 0x0043F4AA
		// (set) Token: 0x0600B71C RID: 46876 RVA: 0x004412B2 File Offset: 0x0043F4B2
		[JsonProperty(PropertyName = "save_id")]
		[Description("Unique Id of the world save")]
		public string SaveId { get; set; }

		// Token: 0x170016B3 RID: 5811
		// (get) Token: 0x0600B71D RID: 46877 RVA: 0x004412BB File Offset: 0x0043F4BB
		// (set) Token: 0x0600B71E RID: 46878 RVA: 0x004412C3 File Offset: 0x0043F4C3
		[JsonProperty(PropertyName = "transaction_ts")]
		[DateTimeFormat]
		[Description("Whenever the player uses or gain the server")]
		public string TransactionTimestamp { get; set; }

		// Token: 0x170016B4 RID: 5812
		// (get) Token: 0x0600B71F RID: 46879 RVA: 0x004412CC File Offset: 0x0043F4CC
		// (set) Token: 0x0600B720 RID: 46880 RVA: 0x004412D4 File Offset: 0x0043F4D4
		[JsonProperty(PropertyName = "elapsed_time")]
		[Description("Cumulative number of seconds online on this server at the time of trigger")]
		public int ElapsedTime { get; set; }

		// Token: 0x170016B5 RID: 5813
		// (get) Token: 0x0600B721 RID: 46881 RVA: 0x004412DD File Offset: 0x0043F4DD
		// (set) Token: 0x0600B722 RID: 46882 RVA: 0x004412E5 File Offset: 0x0043F4E5
		[JsonProperty(PropertyName = "in_game_days")]
		[Description("The current in-game days of the world at the time of the transaction")]
		public int InGameDays { get; set; }

		// Token: 0x170016B6 RID: 5814
		// (get) Token: 0x0600B723 RID: 46883 RVA: 0x004412EE File Offset: 0x0043F4EE
		// (set) Token: 0x0600B724 RID: 46884 RVA: 0x004412F6 File Offset: 0x0043F4F6
		[JsonProperty(PropertyName = "transaction_type")]
		[Description("The type of the transaction")]
		public string TransactionType { get; set; }

		// Token: 0x170016B7 RID: 5815
		// (get) Token: 0x0600B725 RID: 46885 RVA: 0x004412FF File Offset: 0x0043F4FF
		// (set) Token: 0x0600B726 RID: 46886 RVA: 0x00441307 File Offset: 0x0043F507
		[JsonProperty(PropertyName = "amount")]
		[Description("The amount of skill points involved in this transaction")]
		public int Amount { get; set; }

		// Token: 0x170016B8 RID: 5816
		// (get) Token: 0x0600B727 RID: 46887 RVA: 0x00441310 File Offset: 0x0043F510
		// (set) Token: 0x0600B728 RID: 46888 RVA: 0x00441318 File Offset: 0x0043F518
		[JsonProperty(PropertyName = "balance_before")]
		[Description("the balance before the transaction")]
		public int BalanceBefore { get; set; }

		// Token: 0x170016B9 RID: 5817
		// (get) Token: 0x0600B729 RID: 46889 RVA: 0x00441321 File Offset: 0x0043F521
		// (set) Token: 0x0600B72A RID: 46890 RVA: 0x00441329 File Offset: 0x0043F529
		[JsonProperty(PropertyName = "balance_after")]
		[Description("the balance after the transaction")]
		public int BalanceAfter { get; set; }

		// Token: 0x170016BA RID: 5818
		// (get) Token: 0x0600B72B RID: 46891 RVA: 0x00441332 File Offset: 0x0043F532
		// (set) Token: 0x0600B72C RID: 46892 RVA: 0x0044133A File Offset: 0x0043F53A
		[JsonProperty(PropertyName = "total_spent")]
		[Description("The total skill points spent on the character after the transaction")]
		public int TotalSpent { get; set; }

		// Token: 0x170016BB RID: 5819
		// (get) Token: 0x0600B72D RID: 46893 RVA: 0x00441343 File Offset: 0x0043F543
		// (set) Token: 0x0600B72E RID: 46894 RVA: 0x0044134B File Offset: 0x0043F54B
		[JsonProperty(PropertyName = "sp_source")]
		[Description("What moved the skill points")]
		public string SPSource { get; set; }

		// Token: 0x170016BC RID: 5820
		// (get) Token: 0x0600B72F RID: 46895 RVA: 0x00441354 File Offset: 0x0043F554
		// (set) Token: 0x0600B730 RID: 46896 RVA: 0x0044135C File Offset: 0x0043F55C
		[JsonProperty(PropertyName = "sp_target")]
		[Description("Where the player spent skill points")]
		public string SPTarget { get; set; }

		// Token: 0x170016BD RID: 5821
		// (get) Token: 0x0600B731 RID: 46897 RVA: 0x00441365 File Offset: 0x0043F565
		// (set) Token: 0x0600B732 RID: 46898 RVA: 0x0044136D File Offset: 0x0043F56D
		[JsonProperty(PropertyName = "sp_target_detail")]
		[Description("The specific cause of this skill point change")]
		public string SPTargetDetail { get; set; }

		// Token: 0x170016BE RID: 5822
		// (get) Token: 0x0600B733 RID: 46899 RVA: 0x00441376 File Offset: 0x0043F576
		// (set) Token: 0x0600B734 RID: 46900 RVA: 0x0044137E File Offset: 0x0043F57E
		[JsonProperty(PropertyName = "sp_target_level")]
		[Description("The level of the source after spending the points.")]
		public int? SPTargerLevel { get; set; }

		// Token: 0x04008902 RID: 35074
		[JsonProperty(PropertyName = "player_level")]
		[Description("The current level of the player after transaction")]
		public int PlayerLevel;
	}
}
