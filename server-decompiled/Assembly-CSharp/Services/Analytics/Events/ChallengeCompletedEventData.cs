using System;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016C6 RID: 5830
	[EventTitle("Challenge Completed")]
	public class ChallengeCompletedEventData : BaseEventData
	{
		// Token: 0x17001638 RID: 5688
		// (get) Token: 0x0600B627 RID: 46631 RVA: 0x00440A04 File Offset: 0x0043EC04
		public override string EventType
		{
			get
			{
				return "challenge_completed";
			}
		}

		// Token: 0x17001639 RID: 5689
		// (get) Token: 0x0600B628 RID: 46632 RVA: 0x00440A0B File Offset: 0x0043EC0B
		// (set) Token: 0x0600B629 RID: 46633 RVA: 0x00440A13 File Offset: 0x0043EC13
		[JsonProperty(PropertyName = "server_id")]
		[Description("Id of the connected server, null if not in one")]
		public string ServerId { get; set; }

		// Token: 0x1700163A RID: 5690
		// (get) Token: 0x0600B62A RID: 46634 RVA: 0x00440A1C File Offset: 0x0043EC1C
		// (set) Token: 0x0600B62B RID: 46635 RVA: 0x00440A24 File Offset: 0x0043EC24
		[JsonProperty(PropertyName = "save_id")]
		[Description("Unique Id of the world save")]
		public string SaveId { get; set; }

		// Token: 0x1700163B RID: 5691
		// (get) Token: 0x0600B62C RID: 46636 RVA: 0x00440A2D File Offset: 0x0043EC2D
		// (set) Token: 0x0600B62D RID: 46637 RVA: 0x00440A35 File Offset: 0x0043EC35
		[JsonProperty(PropertyName = "challenge_completed_ts")]
		[Description("Timestamp of when the challenged was completed")]
		[DateTimeFormat]
		public string ChallengeCompletedTimeStamp { get; set; }

		// Token: 0x1700163C RID: 5692
		// (get) Token: 0x0600B62E RID: 46638 RVA: 0x00440A3E File Offset: 0x0043EC3E
		// (set) Token: 0x0600B62F RID: 46639 RVA: 0x00440A46 File Offset: 0x0043EC46
		[JsonProperty(PropertyName = "elapsed_time")]
		[Description("Cumulative number of seconds online on this server at the time the challenge was completed")]
		public uint ElapsedTime { get; set; }

		// Token: 0x1700163D RID: 5693
		// (get) Token: 0x0600B630 RID: 46640 RVA: 0x00440A4F File Offset: 0x0043EC4F
		// (set) Token: 0x0600B631 RID: 46641 RVA: 0x00440A57 File Offset: 0x0043EC57
		[JsonProperty(PropertyName = "player_level")]
		[Description("Level of the player when challenge completed")]
		public int PlayerLevel { get; set; }

		// Token: 0x1700163E RID: 5694
		// (get) Token: 0x0600B632 RID: 46642 RVA: 0x00440A60 File Offset: 0x0043EC60
		// (set) Token: 0x0600B633 RID: 46643 RVA: 0x00440A68 File Offset: 0x0043EC68
		[JsonProperty(PropertyName = "personal_game_stage")]
		[Description("Personal Game Stage of the player when challenge completed")]
		public int PersonalGameStage { get; set; }

		// Token: 0x1700163F RID: 5695
		// (get) Token: 0x0600B634 RID: 46644 RVA: 0x00440A71 File Offset: 0x0043EC71
		// (set) Token: 0x0600B635 RID: 46645 RVA: 0x00440A79 File Offset: 0x0043EC79
		[JsonProperty(PropertyName = "challenge_name")]
		[Description("Name of the challenge completed")]
		public string ChallengeName { get; set; }

		// Token: 0x17001640 RID: 5696
		// (get) Token: 0x0600B636 RID: 46646 RVA: 0x00440A82 File Offset: 0x0043EC82
		// (set) Token: 0x0600B637 RID: 46647 RVA: 0x00440A8A File Offset: 0x0043EC8A
		[JsonProperty(PropertyName = "challenge_group")]
		[Description("Group of the challenge completed")]
		public string ChallengeGroup { get; set; }

		// Token: 0x17001641 RID: 5697
		// (get) Token: 0x0600B638 RID: 46648 RVA: 0x00440A93 File Offset: 0x0043EC93
		// (set) Token: 0x0600B639 RID: 46649 RVA: 0x00440A9B File Offset: 0x0043EC9B
		[JsonProperty(PropertyName = "challenge_category")]
		[Description("Category of the challenge completed")]
		public string ChallengeCategory { get; set; }

		// Token: 0x17001642 RID: 5698
		// (get) Token: 0x0600B63A RID: 46650 RVA: 0x00440AA4 File Offset: 0x0043ECA4
		// (set) Token: 0x0600B63B RID: 46651 RVA: 0x00440AAC File Offset: 0x0043ECAC
		[JsonProperty(PropertyName = "is_forced_completion")]
		[Description("If the challenge was force completed")]
		public bool IsForcedCompletion { get; set; }

		// Token: 0x17001643 RID: 5699
		// (get) Token: 0x0600B63C RID: 46652 RVA: 0x00440AB5 File Offset: 0x0043ECB5
		// (set) Token: 0x0600B63D RID: 46653 RVA: 0x00440ABD File Offset: 0x0043ECBD
		[JsonProperty(PropertyName = "player_location")]
		[Description("Location of the player at the time of completion")]
		public string PlayerLocation { get; set; }
	}
}
