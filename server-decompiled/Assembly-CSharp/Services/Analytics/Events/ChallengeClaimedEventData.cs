using System;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016C5 RID: 5829
	[EventTitle("Challenge Claimed")]
	public class ChallengeClaimedEventData : BaseEventData
	{
		// Token: 0x1700162B RID: 5675
		// (get) Token: 0x0600B60D RID: 46605 RVA: 0x00440931 File Offset: 0x0043EB31
		public override string EventType
		{
			get
			{
				return "challenge_claimed";
			}
		}

		// Token: 0x1700162C RID: 5676
		// (get) Token: 0x0600B60E RID: 46606 RVA: 0x00440938 File Offset: 0x0043EB38
		// (set) Token: 0x0600B60F RID: 46607 RVA: 0x00440940 File Offset: 0x0043EB40
		[JsonProperty(PropertyName = "server_id")]
		[Description("Id of the connected server, null if not in one")]
		public string ServerId { get; set; }

		// Token: 0x1700162D RID: 5677
		// (get) Token: 0x0600B610 RID: 46608 RVA: 0x00440949 File Offset: 0x0043EB49
		// (set) Token: 0x0600B611 RID: 46609 RVA: 0x00440951 File Offset: 0x0043EB51
		[JsonProperty(PropertyName = "save_id")]
		[Description("Unique Id of the world save")]
		public string SaveId { get; set; }

		// Token: 0x1700162E RID: 5678
		// (get) Token: 0x0600B612 RID: 46610 RVA: 0x0044095A File Offset: 0x0043EB5A
		// (set) Token: 0x0600B613 RID: 46611 RVA: 0x00440962 File Offset: 0x0043EB62
		[JsonProperty(PropertyName = "challenge_claimed_ts")]
		[Description("Timestamp of when the challenged was claimed")]
		[DateTimeFormat]
		public string ChallengeClaimedTimeStamp { get; set; }

		// Token: 0x1700162F RID: 5679
		// (get) Token: 0x0600B614 RID: 46612 RVA: 0x0044096B File Offset: 0x0043EB6B
		// (set) Token: 0x0600B615 RID: 46613 RVA: 0x00440973 File Offset: 0x0043EB73
		[JsonProperty(PropertyName = "elapsed_time")]
		[Description("Cumulative number of seconds online on this server at the time the challenge was claimed")]
		public uint ElapsedTime { get; set; }

		// Token: 0x17001630 RID: 5680
		// (get) Token: 0x0600B616 RID: 46614 RVA: 0x0044097C File Offset: 0x0043EB7C
		// (set) Token: 0x0600B617 RID: 46615 RVA: 0x00440984 File Offset: 0x0043EB84
		[JsonProperty(PropertyName = "player_level")]
		[Description("Level of the player when challenge claimed")]
		public int PlayerLevel { get; set; }

		// Token: 0x17001631 RID: 5681
		// (get) Token: 0x0600B618 RID: 46616 RVA: 0x0044098D File Offset: 0x0043EB8D
		// (set) Token: 0x0600B619 RID: 46617 RVA: 0x00440995 File Offset: 0x0043EB95
		[JsonProperty(PropertyName = "personal_game_stage")]
		[Description("Personal Game Stage of the player when challenge claimed")]
		public int PersonalGameStage { get; set; }

		// Token: 0x17001632 RID: 5682
		// (get) Token: 0x0600B61A RID: 46618 RVA: 0x0044099E File Offset: 0x0043EB9E
		// (set) Token: 0x0600B61B RID: 46619 RVA: 0x004409A6 File Offset: 0x0043EBA6
		[JsonProperty(PropertyName = "challenge_name")]
		[Description("Name of the challenge claimed")]
		public string ChallengeName { get; set; }

		// Token: 0x17001633 RID: 5683
		// (get) Token: 0x0600B61C RID: 46620 RVA: 0x004409AF File Offset: 0x0043EBAF
		// (set) Token: 0x0600B61D RID: 46621 RVA: 0x004409B7 File Offset: 0x0043EBB7
		[JsonProperty(PropertyName = "challenge_group")]
		[Description("Group of the challenge claimed")]
		public string ChallengeGroup { get; set; }

		// Token: 0x17001634 RID: 5684
		// (get) Token: 0x0600B61E RID: 46622 RVA: 0x004409C0 File Offset: 0x0043EBC0
		// (set) Token: 0x0600B61F RID: 46623 RVA: 0x004409C8 File Offset: 0x0043EBC8
		[JsonProperty(PropertyName = "is_challenge_group_complete")]
		[Description("Group of the challenge claimed")]
		public bool IsChallengeGroupComplete { get; set; }

		// Token: 0x17001635 RID: 5685
		// (get) Token: 0x0600B620 RID: 46624 RVA: 0x004409D1 File Offset: 0x0043EBD1
		// (set) Token: 0x0600B621 RID: 46625 RVA: 0x004409D9 File Offset: 0x0043EBD9
		[JsonProperty(PropertyName = "challenge_category")]
		[Description("Category of the challenge claimed")]
		public string ChallengeCategory { get; set; }

		// Token: 0x17001636 RID: 5686
		// (get) Token: 0x0600B622 RID: 46626 RVA: 0x004409E2 File Offset: 0x0043EBE2
		// (set) Token: 0x0600B623 RID: 46627 RVA: 0x004409EA File Offset: 0x0043EBEA
		[JsonProperty(PropertyName = "reward_event")]
		[Description("Reward Event of the challenge claimed")]
		public string RewardEvent { get; set; }

		// Token: 0x17001637 RID: 5687
		// (get) Token: 0x0600B624 RID: 46628 RVA: 0x004409F3 File Offset: 0x0043EBF3
		// (set) Token: 0x0600B625 RID: 46629 RVA: 0x004409FB File Offset: 0x0043EBFB
		[JsonProperty(PropertyName = "player_location")]
		[Description("Location of the player at the time of completion")]
		public string PlayerLocation { get; set; }
	}
}
