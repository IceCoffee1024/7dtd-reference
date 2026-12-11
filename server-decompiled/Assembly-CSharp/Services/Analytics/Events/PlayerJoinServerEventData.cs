using System;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016D7 RID: 5847
	[EventTitle("Player Join Server")]
	public class PlayerJoinServerEventData : BaseEventData
	{
		// Token: 0x17001693 RID: 5779
		// (get) Token: 0x0600B6DE RID: 46814 RVA: 0x004410B9 File Offset: 0x0043F2B9
		public override string EventType
		{
			get
			{
				return "player_join_server";
			}
		}

		// Token: 0x17001694 RID: 5780
		// (get) Token: 0x0600B6DF RID: 46815 RVA: 0x004410C0 File Offset: 0x0043F2C0
		// (set) Token: 0x0600B6E0 RID: 46816 RVA: 0x004410C8 File Offset: 0x0043F2C8
		[JsonProperty(PropertyName = "server_id")]
		[Description("Id of the connected server")]
		public string ServerId { get; set; }

		// Token: 0x17001695 RID: 5781
		// (get) Token: 0x0600B6E1 RID: 46817 RVA: 0x004410D1 File Offset: 0x0043F2D1
		// (set) Token: 0x0600B6E2 RID: 46818 RVA: 0x004410D9 File Offset: 0x0043F2D9
		[JsonProperty(PropertyName = "save_id")]
		[Description("Unique Id of the world save")]
		public string SaveId { get; set; }

		// Token: 0x17001696 RID: 5782
		// (get) Token: 0x0600B6E3 RID: 46819 RVA: 0x004410E2 File Offset: 0x0043F2E2
		// (set) Token: 0x0600B6E4 RID: 46820 RVA: 0x004410EA File Offset: 0x0043F2EA
		[JsonProperty(PropertyName = "server_join_ts")]
		[DateTimeFormat]
		[Description("Whenever the player joins the server")]
		public string ServerJoinTimestamp { get; set; }

		// Token: 0x17001697 RID: 5783
		// (get) Token: 0x0600B6E5 RID: 46821 RVA: 0x004410F3 File Offset: 0x0043F2F3
		// (set) Token: 0x0600B6E6 RID: 46822 RVA: 0x004410FB File Offset: 0x0043F2FB
		[JsonProperty(PropertyName = "online_players")]
		[Description("Number of players on the server (inclusive)")]
		public int? OnlinePlayers { get; set; }

		// Token: 0x17001698 RID: 5784
		// (get) Token: 0x0600B6E7 RID: 46823 RVA: 0x00441104 File Offset: 0x0043F304
		// (set) Token: 0x0600B6E8 RID: 46824 RVA: 0x0044110C File Offset: 0x0043F30C
		[JsonProperty(PropertyName = "server_join_source")]
		[Description("How the player joined the server")]
		public string ServerJoinSource { get; set; }

		// Token: 0x17001699 RID: 5785
		// (get) Token: 0x0600B6E9 RID: 46825 RVA: 0x00441115 File Offset: 0x0043F315
		// (set) Token: 0x0600B6EA RID: 46826 RVA: 0x0044111D File Offset: 0x0043F31D
		[JsonProperty(PropertyName = "local_mods")]
		[Description("List of active mods with name, display name and description. Limited to the first 100")]
		public object LocalMods { get; set; }

		// Token: 0x1700169A RID: 5786
		// (get) Token: 0x0600B6EB RID: 46827 RVA: 0x00441126 File Offset: 0x0043F326
		// (set) Token: 0x0600B6EC RID: 46828 RVA: 0x0044112E File Offset: 0x0043F32E
		[JsonProperty(PropertyName = "has_modified_xml_files")]
		[Description("Are the hashes different than the stock file hashes?")]
		public bool? HasModifiedXML { get; set; }

		// Token: 0x1700169B RID: 5787
		// (get) Token: 0x0600B6ED RID: 46829 RVA: 0x00441137 File Offset: 0x0043F337
		// (set) Token: 0x0600B6EE RID: 46830 RVA: 0x0044113F File Offset: 0x0043F33F
		[JsonProperty(PropertyName = "elapsed_player_time")]
		[Description("Cumulative seconds that the player has previously played on the server")]
		public uint? ElapsedPlayerTime { get; set; }

		// Token: 0x1700169C RID: 5788
		// (get) Token: 0x0600B6EF RID: 46831 RVA: 0x00441148 File Offset: 0x0043F348
		// (set) Token: 0x0600B6F0 RID: 46832 RVA: 0x00441150 File Offset: 0x0043F350
		[JsonProperty(PropertyName = "in_game_days")]
		[Description("Seconds with at least one player online on this specific save")]
		public int? InGameDays { get; set; }

		// Token: 0x1700169D RID: 5789
		// (get) Token: 0x0600B6F1 RID: 46833 RVA: 0x00441159 File Offset: 0x0043F359
		// (set) Token: 0x0600B6F2 RID: 46834 RVA: 0x00441161 File Offset: 0x0043F361
		[JsonProperty(PropertyName = "character_level")]
		[Description("Current level of the character")]
		public int? CharacterLevel { get; set; }

		// Token: 0x1700169E RID: 5790
		// (get) Token: 0x0600B6F3 RID: 46835 RVA: 0x0044116A File Offset: 0x0043F36A
		// (set) Token: 0x0600B6F4 RID: 46836 RVA: 0x00441172 File Offset: 0x0043F372
		[JsonProperty(PropertyName = "total_deaths")]
		[Description("Total number of deaths this player suffered")]
		public int? TotalDeaths { get; set; }

		// Token: 0x1700169F RID: 5791
		// (get) Token: 0x0600B6F5 RID: 46837 RVA: 0x0044117B File Offset: 0x0043F37B
		// (set) Token: 0x0600B6F6 RID: 46838 RVA: 0x00441183 File Offset: 0x0043F383
		[JsonProperty(PropertyName = "personal_game_stage_modified")]
		[Description("Current gamestage of the player taking into account biomes and quest modifiers")]
		public float? PersonalGameStageModified { get; set; }

		// Token: 0x170016A0 RID: 5792
		// (get) Token: 0x0600B6F7 RID: 46839 RVA: 0x0044118C File Offset: 0x0043F38C
		// (set) Token: 0x0600B6F8 RID: 46840 RVA: 0x00441194 File Offset: 0x0043F394
		[JsonProperty(PropertyName = "personal_game_stage_unmodified")]
		[Description("Current gamestage of the player")]
		public float? PersonalGameStageUnmodified { get; set; }

		// Token: 0x170016A1 RID: 5793
		// (get) Token: 0x0600B6F9 RID: 46841 RVA: 0x0044119D File Offset: 0x0043F39D
		// (set) Token: 0x0600B6FA RID: 46842 RVA: 0x004411A5 File Offset: 0x0043F3A5
		[JsonProperty(PropertyName = "game_stages_json")]
		[Description("Breakdown of the variables used in the gamestage modified calculation")]
		public object GameStagesJson { get; set; }

		// Token: 0x170016A2 RID: 5794
		// (get) Token: 0x0600B6FB RID: 46843 RVA: 0x004411AE File Offset: 0x0043F3AE
		// (set) Token: 0x0600B6FC RID: 46844 RVA: 0x004411B6 File Offset: 0x0043F3B6
		[JsonProperty(PropertyName = "total_mods")]
		[Description("Total number of active mods")]
		public int? TotalMods { get; set; }

		// Token: 0x170016A3 RID: 5795
		// (get) Token: 0x0600B6FD RID: 46845 RVA: 0x004411BF File Offset: 0x0043F3BF
		// (set) Token: 0x0600B6FE RID: 46846 RVA: 0x004411C7 File Offset: 0x0043F3C7
		[JsonProperty(PropertyName = "model_name")]
		[Description("Name of the character model used by the player")]
		public string ModelName { get; set; }

		// Token: 0x040088ED RID: 35053
		[JsonProperty(PropertyName = "character_gender")]
		[Description("Gender either male or female")]
		public string CharacterGender;
	}
}
