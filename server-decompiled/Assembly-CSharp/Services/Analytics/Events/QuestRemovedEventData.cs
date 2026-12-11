using System;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016E1 RID: 5857
	[EventTitle("QuestRemoved")]
	public class QuestRemovedEventData : BaseEventData
	{
		// Token: 0x170016E8 RID: 5864
		// (get) Token: 0x0600B78B RID: 46987 RVA: 0x0044183A File Offset: 0x0043FA3A
		public override string EventType
		{
			get
			{
				return "quest_removed";
			}
		}

		// Token: 0x170016E9 RID: 5865
		// (get) Token: 0x0600B78C RID: 46988 RVA: 0x00441841 File Offset: 0x0043FA41
		// (set) Token: 0x0600B78D RID: 46989 RVA: 0x00441849 File Offset: 0x0043FA49
		[JsonProperty(PropertyName = "server_id")]
		[Description("Server identity")]
		public string ServerId { get; set; }

		// Token: 0x170016EA RID: 5866
		// (get) Token: 0x0600B78E RID: 46990 RVA: 0x00441852 File Offset: 0x0043FA52
		// (set) Token: 0x0600B78F RID: 46991 RVA: 0x0044185A File Offset: 0x0043FA5A
		[JsonProperty(PropertyName = "save_id")]
		[Description("Save/world identity")]
		public string SaveId { get; set; }

		// Token: 0x170016EB RID: 5867
		// (get) Token: 0x0600B790 RID: 46992 RVA: 0x00441863 File Offset: 0x0043FA63
		// (set) Token: 0x0600B791 RID: 46993 RVA: 0x0044186B File Offset: 0x0043FA6B
		[JsonProperty(PropertyName = "quest_removed_ts")]
		[Description("The timestamp when the quest was removed from the quest log.")]
		[DateTimeFormat]
		public string QuestRemovedTimestamp { get; set; }

		// Token: 0x170016EC RID: 5868
		// (get) Token: 0x0600B792 RID: 46994 RVA: 0x00441874 File Offset: 0x0043FA74
		// (set) Token: 0x0600B793 RID: 46995 RVA: 0x0044187C File Offset: 0x0043FA7C
		[JsonProperty(PropertyName = "remove_reason")]
		[Description("How the player removed this new quest from their quest journal.")]
		public string RemoveReason { get; set; }

		// Token: 0x170016ED RID: 5869
		// (get) Token: 0x0600B794 RID: 46996 RVA: 0x00441885 File Offset: 0x0043FA85
		// (set) Token: 0x0600B795 RID: 46997 RVA: 0x0044188D File Offset: 0x0043FA8D
		[JsonProperty(PropertyName = "quest_instance_id")]
		[Description("Primary join key — unique per accepted instance; identical across quest_started → quest_progression → quest_reward.")]
		public string QuestInstanceId { get; set; }

		// Token: 0x170016EE RID: 5870
		// (get) Token: 0x0600B796 RID: 46998 RVA: 0x00441896 File Offset: 0x0043FA96
		// (set) Token: 0x0600B797 RID: 46999 RVA: 0x0044189E File Offset: 0x0043FA9E
		[JsonProperty(PropertyName = "quest_id")]
		[Description("Quest ID.")]
		public string QuestId { get; set; }

		// Token: 0x170016EF RID: 5871
		// (get) Token: 0x0600B798 RID: 47000 RVA: 0x004418A7 File Offset: 0x0043FAA7
		// (set) Token: 0x0600B799 RID: 47001 RVA: 0x004418AF File Offset: 0x0043FAAF
		[JsonProperty(PropertyName = "quest_name")]
		[Description("English localization of the quest name.")]
		public string QuestName { get; set; }

		// Token: 0x170016F0 RID: 5872
		// (get) Token: 0x0600B79A RID: 47002 RVA: 0x004418B8 File Offset: 0x0043FAB8
		// (set) Token: 0x0600B79B RID: 47003 RVA: 0x004418C0 File Offset: 0x0043FAC0
		[JsonProperty(PropertyName = "quest_group")]
		[Description("The quest group (will most likely be used when story mode gets more fleshed out).")]
		public string QuestGroup { get; set; }

		// Token: 0x170016F1 RID: 5873
		// (get) Token: 0x0600B79C RID: 47004 RVA: 0x004418C9 File Offset: 0x0043FAC9
		// (set) Token: 0x0600B79D RID: 47005 RVA: 0x004418D1 File Offset: 0x0043FAD1
		[JsonProperty(PropertyName = "quest_category")]
		[Description("The category of the quest.")]
		public string QuestCategory { get; set; }

		// Token: 0x170016F2 RID: 5874
		// (get) Token: 0x0600B79E RID: 47006 RVA: 0x004418DA File Offset: 0x0043FADA
		// (set) Token: 0x0600B79F RID: 47007 RVA: 0x004418E2 File Offset: 0x0043FAE2
		[JsonProperty(PropertyName = "quest_tier")]
		[Description("Quest difficulty tier.")]
		public int? QuestTier { get; set; }

		// Token: 0x170016F3 RID: 5875
		// (get) Token: 0x0600B7A0 RID: 47008 RVA: 0x004418EB File Offset: 0x0043FAEB
		// (set) Token: 0x0600B7A1 RID: 47009 RVA: 0x004418F3 File Offset: 0x0043FAF3
		[JsonProperty(PropertyName = "quest_owner_provider_id")]
		[KrakenIdTransform("$.quest_owner_provider_id")]
		[Description("data_provider_user_id of the player who owns the quest")]
		public string QuestOwnerProviderId { get; set; }
	}
}
