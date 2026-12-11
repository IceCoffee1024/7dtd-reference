using System;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016D8 RID: 5848
	[EventTitle("PerkProgressionEvent")]
	public class PlayerPerkProgressionEventData : BaseEventData
	{
		// Token: 0x170016A4 RID: 5796
		// (get) Token: 0x0600B700 RID: 46848 RVA: 0x004411D0 File Offset: 0x0043F3D0
		public override string EventType
		{
			get
			{
				return "player_perk_progression";
			}
		}

		// Token: 0x170016A5 RID: 5797
		// (get) Token: 0x0600B701 RID: 46849 RVA: 0x004411D7 File Offset: 0x0043F3D7
		// (set) Token: 0x0600B702 RID: 46850 RVA: 0x004411DF File Offset: 0x0043F3DF
		[JsonProperty(PropertyName = "server_id")]
		[Description("Id of the connected server")]
		public string ServerId { get; set; }

		// Token: 0x170016A6 RID: 5798
		// (get) Token: 0x0600B703 RID: 46851 RVA: 0x004411E8 File Offset: 0x0043F3E8
		// (set) Token: 0x0600B704 RID: 46852 RVA: 0x004411F0 File Offset: 0x0043F3F0
		[JsonProperty(PropertyName = "save_id")]
		[Description("Unique Id of the world save")]
		public string SaveId { get; set; }

		// Token: 0x170016A7 RID: 5799
		// (get) Token: 0x0600B705 RID: 46853 RVA: 0x004411F9 File Offset: 0x0043F3F9
		// (set) Token: 0x0600B706 RID: 46854 RVA: 0x00441201 File Offset: 0x0043F401
		[JsonProperty(PropertyName = "progression_event_ts")]
		[DateTimeFormat]
		[Description("Time of event trigger")]
		public string ProgressionEventTS { get; set; }

		// Token: 0x170016A8 RID: 5800
		// (get) Token: 0x0600B707 RID: 46855 RVA: 0x0044120A File Offset: 0x0043F40A
		// (set) Token: 0x0600B708 RID: 46856 RVA: 0x00441212 File Offset: 0x0043F412
		[JsonProperty(PropertyName = "elapsed_time")]
		[Description("Cumulative number of seconds online on this server at the time of trigger")]
		public int ElapsedTime { get; set; }

		// Token: 0x170016A9 RID: 5801
		// (get) Token: 0x0600B709 RID: 46857 RVA: 0x0044121B File Offset: 0x0043F41B
		// (set) Token: 0x0600B70A RID: 46858 RVA: 0x00441223 File Offset: 0x0043F423
		[JsonProperty(PropertyName = "player_level")]
		[Description("The current level of the player after transaction")]
		public int PlayerLevel { get; set; }

		// Token: 0x170016AA RID: 5802
		// (get) Token: 0x0600B70B RID: 46859 RVA: 0x0044122C File Offset: 0x0043F42C
		// (set) Token: 0x0600B70C RID: 46860 RVA: 0x00441234 File Offset: 0x0043F434
		[JsonProperty(PropertyName = "perk_section")]
		[Description("Highest Grouping. Refer to the tabs of the UI: Attribute name or General for the gear icon or Book for the book perks.")]
		public string PerkSection { get; set; }

		// Token: 0x170016AB RID: 5803
		// (get) Token: 0x0600B70D RID: 46861 RVA: 0x0044123D File Offset: 0x0043F43D
		// (set) Token: 0x0600B70E RID: 46862 RVA: 0x00441245 File Offset: 0x0043F445
		[JsonProperty(PropertyName = "perk_sub_section")]
		[Description("The second grouping if available. Set name for books, the section separator for skill perks")]
		public string PerkSubSection { get; set; }

		// Token: 0x170016AC RID: 5804
		// (get) Token: 0x0600B70F RID: 46863 RVA: 0x0044124E File Offset: 0x0043F44E
		// (set) Token: 0x0600B710 RID: 46864 RVA: 0x00441256 File Offset: 0x0043F456
		[JsonProperty(PropertyName = "perk_parent")]
		[Description("Sub category of the perk track")]
		public string PerkParent { get; set; }

		// Token: 0x170016AD RID: 5805
		// (get) Token: 0x0600B711 RID: 46865 RVA: 0x0044125F File Offset: 0x0043F45F
		// (set) Token: 0x0600B712 RID: 46866 RVA: 0x00441267 File Offset: 0x0043F467
		[JsonProperty(PropertyName = "perk_name")]
		[Description("Specific ID of the perk")]
		public string PerkName { get; set; }

		// Token: 0x170016AE RID: 5806
		// (get) Token: 0x0600B713 RID: 46867 RVA: 0x00441270 File Offset: 0x0043F470
		// (set) Token: 0x0600B714 RID: 46868 RVA: 0x00441278 File Offset: 0x0043F478
		[JsonProperty(PropertyName = "change_type")]
		[Description("The change happening to that perk")]
		public string ChangeType { get; set; }

		// Token: 0x170016AF RID: 5807
		// (get) Token: 0x0600B715 RID: 46869 RVA: 0x00441281 File Offset: 0x0043F481
		// (set) Token: 0x0600B716 RID: 46870 RVA: 0x00441289 File Offset: 0x0043F489
		[JsonProperty(PropertyName = "change_source")]
		[Description("What caused the change.")]
		public string ChangeSource { get; set; }

		// Token: 0x040088F4 RID: 35060
		[JsonProperty(PropertyName = "in_game_days")]
		[Description("The current in-game days of the world at the time of the transaction")]
		public int InGameDays;

		// Token: 0x020016D9 RID: 5849
		public enum changeTypes
		{
			// Token: 0x040088FC RID: 35068
			Learn,
			// Token: 0x040088FD RID: 35069
			Unlearn
		}
	}
}
