using System;
using System.Collections.Generic;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016DE RID: 5854
	[EventTitle("QuestAdded")]
	public class QuestAddedEventData : BaseEventData
	{
		// Token: 0x170016C3 RID: 5827
		// (get) Token: 0x0600B73E RID: 46910 RVA: 0x004413C1 File Offset: 0x0043F5C1
		public override string EventType
		{
			get
			{
				return "quest_added";
			}
		}

		// Token: 0x170016C4 RID: 5828
		// (get) Token: 0x0600B73F RID: 46911 RVA: 0x004413C8 File Offset: 0x0043F5C8
		// (set) Token: 0x0600B740 RID: 46912 RVA: 0x004413D0 File Offset: 0x0043F5D0
		[JsonProperty(PropertyName = "server_id")]
		[Description("Server identity")]
		public string ServerId { get; set; }

		// Token: 0x170016C5 RID: 5829
		// (get) Token: 0x0600B741 RID: 46913 RVA: 0x004413D9 File Offset: 0x0043F5D9
		// (set) Token: 0x0600B742 RID: 46914 RVA: 0x004413E1 File Offset: 0x0043F5E1
		[JsonProperty(PropertyName = "save_id")]
		[Description("Save/world identity")]
		public string SaveId { get; set; }

		// Token: 0x170016C6 RID: 5830
		// (get) Token: 0x0600B743 RID: 46915 RVA: 0x004413EA File Offset: 0x0043F5EA
		// (set) Token: 0x0600B744 RID: 46916 RVA: 0x004413F2 File Offset: 0x0043F5F2
		[JsonProperty(PropertyName = "add_source")]
		[Description("How the player acquired this new quest.")]
		public string AddSource { get; set; }

		// Token: 0x170016C7 RID: 5831
		// (get) Token: 0x0600B745 RID: 46917 RVA: 0x004413FB File Offset: 0x0043F5FB
		// (set) Token: 0x0600B746 RID: 46918 RVA: 0x00441403 File Offset: 0x0043F603
		[JsonProperty(PropertyName = "quest_instance_id")]
		[Description("Primary join key — unique per accepted instance; identical across quest_started → quest_progression → quest_reward.")]
		public string QuestInstanceId { get; set; }

		// Token: 0x170016C8 RID: 5832
		// (get) Token: 0x0600B747 RID: 46919 RVA: 0x0044140C File Offset: 0x0043F60C
		// (set) Token: 0x0600B748 RID: 46920 RVA: 0x00441414 File Offset: 0x0043F614
		[JsonProperty(PropertyName = "quest_id")]
		[Description("Quest ID.")]
		public string QuestId { get; set; }

		// Token: 0x170016C9 RID: 5833
		// (get) Token: 0x0600B749 RID: 46921 RVA: 0x0044141D File Offset: 0x0043F61D
		// (set) Token: 0x0600B74A RID: 46922 RVA: 0x00441425 File Offset: 0x0043F625
		[JsonProperty(PropertyName = "quest_name")]
		[Description("English localization of the quest name.")]
		public string QuestName { get; set; }

		// Token: 0x170016CA RID: 5834
		// (get) Token: 0x0600B74B RID: 46923 RVA: 0x0044142E File Offset: 0x0043F62E
		// (set) Token: 0x0600B74C RID: 46924 RVA: 0x00441436 File Offset: 0x0043F636
		[JsonProperty(PropertyName = "quest_group")]
		[Description("The quest group (will most likely be used when story mode gets more fleshed out).")]
		public string QuestGroup { get; set; }

		// Token: 0x170016CB RID: 5835
		// (get) Token: 0x0600B74D RID: 46925 RVA: 0x0044143F File Offset: 0x0043F63F
		// (set) Token: 0x0600B74E RID: 46926 RVA: 0x00441447 File Offset: 0x0043F647
		[JsonProperty(PropertyName = "quest_category")]
		[Description("The category of the quest.")]
		public string QuestCategory { get; set; }

		// Token: 0x170016CC RID: 5836
		// (get) Token: 0x0600B74F RID: 46927 RVA: 0x00441450 File Offset: 0x0043F650
		// (set) Token: 0x0600B750 RID: 46928 RVA: 0x00441458 File Offset: 0x0043F658
		[JsonProperty(PropertyName = "quest_tier")]
		[Description("Quest difficulty tier.")]
		public int? QuestTier { get; set; }

		// Token: 0x170016CD RID: 5837
		// (get) Token: 0x0600B751 RID: 46929 RVA: 0x00441461 File Offset: 0x0043F661
		// (set) Token: 0x0600B752 RID: 46930 RVA: 0x00441469 File Offset: 0x0043F669
		[JsonProperty(PropertyName = "quest_tags")]
		[Description("The quest’s associated tags")]
		public IEnumerable<string> QuestTags { get; set; }

		// Token: 0x170016CE RID: 5838
		// (get) Token: 0x0600B753 RID: 46931 RVA: 0x00441472 File Offset: 0x0043F672
		// (set) Token: 0x0600B754 RID: 46932 RVA: 0x0044147A File Offset: 0x0043F67A
		[JsonProperty(PropertyName = "is_shareable")]
		[Description("Boolean field indicating that the quest is shareable with party members.")]
		public bool IsShareable { get; set; }

		// Token: 0x170016CF RID: 5839
		// (get) Token: 0x0600B755 RID: 46933 RVA: 0x00441483 File Offset: 0x0043F683
		// (set) Token: 0x0600B756 RID: 46934 RVA: 0x0044148B File Offset: 0x0043F68B
		[JsonProperty(PropertyName = "completion_type")]
		[Description("the type of completion such as turn in to trader, or auto complete.")]
		public string CompletionType { get; set; }

		// Token: 0x170016D0 RID: 5840
		// (get) Token: 0x0600B757 RID: 46935 RVA: 0x00441494 File Offset: 0x0043F694
		// (set) Token: 0x0600B758 RID: 46936 RVA: 0x0044149C File Offset: 0x0043F69C
		[JsonProperty(PropertyName = "quest_giver_entity_id")]
		[Description("ID of the trader giving the quest\n\nNULL for challenges and treasure.")]
		public string QuestGiverEntityId { get; set; }

		// Token: 0x170016D1 RID: 5841
		// (get) Token: 0x0600B759 RID: 46937 RVA: 0x004414A5 File Offset: 0x0043F6A5
		// (set) Token: 0x0600B75A RID: 46938 RVA: 0x004414AD File Offset: 0x0043F6AD
		[JsonProperty(PropertyName = "quest_owner_provider_id")]
		[KrakenIdTransform("$.quest_owner_provider_id")]
		[Description("data_provider_user_id of the player who acquired the quest")]
		public string QuestOwnerProviderId { get; set; }

		// Token: 0x170016D2 RID: 5842
		// (get) Token: 0x0600B75B RID: 46939 RVA: 0x004414B6 File Offset: 0x0043F6B6
		// (set) Token: 0x0600B75C RID: 46940 RVA: 0x004414BE File Offset: 0x0043F6BE
		[JsonProperty(PropertyName = "trader_quest_tier")]
		[Description("The current tier level of that trader. NULL for non trader quests.")]
		public int? TraderQuestTier { get; set; }

		// Token: 0x170016D3 RID: 5843
		// (get) Token: 0x0600B75D RID: 46941 RVA: 0x004414C7 File Offset: 0x0043F6C7
		// (set) Token: 0x0600B75E RID: 46942 RVA: 0x004414CF File Offset: 0x0043F6CF
		[JsonProperty(PropertyName = "offered_quests")]
		[Description("Trader's quest list at the moment of selection, their tier and their distance")]
		public IEnumerable<QuestAddedEventData.OfferedQuest> OfferedQuests { get; set; }

		// Token: 0x170016D4 RID: 5844
		// (get) Token: 0x0600B75F RID: 46943 RVA: 0x004414D8 File Offset: 0x0043F6D8
		// (set) Token: 0x0600B760 RID: 46944 RVA: 0x004414E0 File Offset: 0x0043F6E0
		[JsonProperty(PropertyName = "quest_distance")]
		[Description("the distance of the quest at the time of adding it in the journal in meters. Mainly for trader quests.")]
		public float? QuestDistance { get; set; }

		// Token: 0x170016D5 RID: 5845
		// (get) Token: 0x0600B761 RID: 46945 RVA: 0x004414E9 File Offset: 0x0043F6E9
		// (set) Token: 0x0600B762 RID: 46946 RVA: 0x004414F1 File Offset: 0x0043F6F1
		[JsonProperty(PropertyName = "poi_assigned")]
		[Description("the name of the associated POI")]
		public string PoiAssigned { get; set; }

		// Token: 0x170016D6 RID: 5846
		// (get) Token: 0x0600B763 RID: 46947 RVA: 0x004414FA File Offset: 0x0043F6FA
		// (set) Token: 0x0600B764 RID: 46948 RVA: 0x00441502 File Offset: 0x0043F702
		[JsonProperty(PropertyName = "objective_count")]
		[Description("The number of objectives within the quest.")]
		public int ObjectiveCount { get; set; }

		// Token: 0x170016D7 RID: 5847
		// (get) Token: 0x0600B765 RID: 46949 RVA: 0x0044150B File Offset: 0x0043F70B
		// (set) Token: 0x0600B766 RID: 46950 RVA: 0x00441513 File Offset: 0x0043F713
		[JsonProperty(PropertyName = "active_quest_count")]
		[Description("The number of quests currently in the player's journal that are not completed or failed.\n\nExcludes the currently added quest")]
		public int ActiveQuestCount { get; set; }

		// Token: 0x170016D8 RID: 5848
		// (get) Token: 0x0600B767 RID: 46951 RVA: 0x0044151C File Offset: 0x0043F71C
		// (set) Token: 0x0600B768 RID: 46952 RVA: 0x00441524 File Offset: 0x0043F724
		[JsonProperty(PropertyName = "total_completed_quest_count")]
		[Description("The total quests in the journal that have been completed.")]
		public int TotalCompletedQuestCount { get; set; }

		// Token: 0x170016D9 RID: 5849
		// (get) Token: 0x0600B769 RID: 46953 RVA: 0x0044152D File Offset: 0x0043F72D
		// (set) Token: 0x0600B76A RID: 46954 RVA: 0x00441535 File Offset: 0x0043F735
		[JsonProperty(PropertyName = "total_quest_count")]
		[Description("The total quests in the journal, including greyed-out quests already completed or failed.\n\nExcludes the currently added quest")]
		public int TotalQuestCount { get; set; }

		// Token: 0x0600B76B RID: 46955 RVA: 0x00441540 File Offset: 0x0043F740
		public string QuestSourceToString(Quest.QuestSource source)
		{
			string text;
			switch (source)
			{
			case Quest.QuestSource.Debug:
				text = "debug";
				break;
			case Quest.QuestSource.ChallengeSystem:
				text = "challenge_system";
				break;
			case Quest.QuestSource.QuestSystem:
				text = "quest_system";
				break;
			case Quest.QuestSource.TreasureMap:
				text = "treasure_map_item";
				break;
			case Quest.QuestSource.Trader:
				text = "trader_list";
				break;
			case Quest.QuestSource.PartyShare:
				text = "party_share";
				break;
			case Quest.QuestSource.Load:
				text = "load";
				break;
			default:
				throw new ArgumentOutOfRangeException("source", source, null);
			}
			return text;
		}

		// Token: 0x0400891D RID: 35101
		public static FastTags<TagGroup.Global> IgnoreDistanceTags = FastTags<TagGroup.Global>.GetTag("tiercomplete");

		// Token: 0x04008920 RID: 35104
		[JsonProperty(PropertyName = "quest_added_ts")]
		[Description("The timestamp when the quest was added to the quest log.")]
		[DateTimeFormat]
		public string QuestAddedTimestamp;

		// Token: 0x020016DF RID: 5855
		public struct OfferedQuest
		{
			// Token: 0x04008935 RID: 35125
			public string quest_id;

			// Token: 0x04008936 RID: 35126
			public int quest_tier;

			// Token: 0x04008937 RID: 35127
			public float distance;
		}
	}
}
