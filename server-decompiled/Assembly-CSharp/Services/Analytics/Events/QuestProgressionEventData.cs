using System;
using System.Collections.Generic;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016E0 RID: 5856
	[EventTitle("QuestProgression")]
	public class QuestProgressionEventData : BaseEventData
	{
		// Token: 0x170016DA RID: 5850
		// (get) Token: 0x0600B76E RID: 46958 RVA: 0x004415CD File Offset: 0x0043F7CD
		public override string EventType
		{
			get
			{
				return "quest_progression";
			}
		}

		// Token: 0x170016DB RID: 5851
		// (get) Token: 0x0600B76F RID: 46959 RVA: 0x004415D4 File Offset: 0x0043F7D4
		// (set) Token: 0x0600B770 RID: 46960 RVA: 0x004415DC File Offset: 0x0043F7DC
		[JsonProperty(PropertyName = "server_id")]
		[Description("Server identity")]
		public string ServerId { get; set; }

		// Token: 0x170016DC RID: 5852
		// (get) Token: 0x0600B771 RID: 46961 RVA: 0x004415E5 File Offset: 0x0043F7E5
		// (set) Token: 0x0600B772 RID: 46962 RVA: 0x004415ED File Offset: 0x0043F7ED
		[JsonProperty(PropertyName = "save_id")]
		[Description("Save/world identity")]
		public string SaveId { get; set; }

		// Token: 0x170016DD RID: 5853
		// (get) Token: 0x0600B773 RID: 46963 RVA: 0x004415F6 File Offset: 0x0043F7F6
		// (set) Token: 0x0600B774 RID: 46964 RVA: 0x004415FE File Offset: 0x0043F7FE
		[JsonProperty(PropertyName = "quest_progression_ts")]
		[Description("the timestamp when the quest progressed to the next phase.")]
		[DateTimeFormat]
		public string QuestProgressionTimestamp { get; set; }

		// Token: 0x170016DE RID: 5854
		// (get) Token: 0x0600B775 RID: 46965 RVA: 0x00441607 File Offset: 0x0043F807
		// (set) Token: 0x0600B776 RID: 46966 RVA: 0x0044160F File Offset: 0x0043F80F
		[JsonProperty(PropertyName = "quest_instance_id")]
		[Description("Primary join key — unique per accepted instance; identical across quest_started → quest_progression → quest_reward.")]
		public string QuestInstanceId { get; set; }

		// Token: 0x170016DF RID: 5855
		// (get) Token: 0x0600B777 RID: 46967 RVA: 0x00441618 File Offset: 0x0043F818
		// (set) Token: 0x0600B778 RID: 46968 RVA: 0x00441620 File Offset: 0x0043F820
		[JsonProperty(PropertyName = "quest_id")]
		[Description("Quest ID.")]
		public string QuestId { get; set; }

		// Token: 0x170016E0 RID: 5856
		// (get) Token: 0x0600B779 RID: 46969 RVA: 0x00441629 File Offset: 0x0043F829
		// (set) Token: 0x0600B77A RID: 46970 RVA: 0x00441631 File Offset: 0x0043F831
		[JsonProperty(PropertyName = "quest_name")]
		[Description("English localization of the quest name.")]
		public string QuestName { get; set; }

		// Token: 0x170016E1 RID: 5857
		// (get) Token: 0x0600B77B RID: 46971 RVA: 0x0044163A File Offset: 0x0043F83A
		// (set) Token: 0x0600B77C RID: 46972 RVA: 0x00441642 File Offset: 0x0043F842
		[JsonProperty(PropertyName = "quest_group")]
		[Description("The quest group (will most likely be used when story mode gets more fleshed out).")]
		public string QuestGroup { get; set; }

		// Token: 0x170016E2 RID: 5858
		// (get) Token: 0x0600B77D RID: 46973 RVA: 0x0044164B File Offset: 0x0043F84B
		// (set) Token: 0x0600B77E RID: 46974 RVA: 0x00441653 File Offset: 0x0043F853
		[JsonProperty(PropertyName = "quest_category")]
		[Description("The category of the quest.")]
		public string QuestCategory { get; set; }

		// Token: 0x170016E3 RID: 5859
		// (get) Token: 0x0600B77F RID: 46975 RVA: 0x0044165C File Offset: 0x0043F85C
		// (set) Token: 0x0600B780 RID: 46976 RVA: 0x00441664 File Offset: 0x0043F864
		[JsonProperty(PropertyName = "quest_tier")]
		[Description("Quest difficulty tier.")]
		public int? QuestTier { get; set; }

		// Token: 0x170016E4 RID: 5860
		// (get) Token: 0x0600B781 RID: 46977 RVA: 0x0044166D File Offset: 0x0043F86D
		// (set) Token: 0x0600B782 RID: 46978 RVA: 0x00441675 File Offset: 0x0043F875
		[JsonProperty(PropertyName = "quest_owner_provider_id")]
		[KrakenIdTransform("$.quest_owner_provider_id")]
		[Description("data_provider_user_id of the player who owns the quest")]
		public string QuestOwnerProviderId { get; set; }

		// Token: 0x170016E5 RID: 5861
		// (get) Token: 0x0600B783 RID: 46979 RVA: 0x0044167E File Offset: 0x0043F87E
		// (set) Token: 0x0600B784 RID: 46980 RVA: 0x00441686 File Offset: 0x0043F886
		[JsonProperty(PropertyName = "progress_type")]
		[Description("The type of progress the player makes.")]
		public string ProgressType { get; set; }

		// Token: 0x170016E6 RID: 5862
		// (get) Token: 0x0600B785 RID: 46981 RVA: 0x0044168F File Offset: 0x0043F88F
		// (set) Token: 0x0600B786 RID: 46982 RVA: 0x00441697 File Offset: 0x0043F897
		[JsonProperty(PropertyName = "objective_type")]
		[Description("A quest’s subtask being progressed")]
		public string ObjectiveType { get; set; }

		// Token: 0x170016E7 RID: 5863
		// (get) Token: 0x0600B787 RID: 46983 RVA: 0x004416A0 File Offset: 0x0043F8A0
		// (set) Token: 0x0600B788 RID: 46984 RVA: 0x004416A8 File Offset: 0x0043F8A8
		[JsonProperty(PropertyName = "objective_parameters")]
		[Description("the subtask’s additional parameters such as the state (complete or failed),  the objective’s phase, the location, and more.\n\nlocation corresponds to the location of the objective or the location of the POI if not applicable.")]
		public object ObjectiveParameters { get; set; }

		// Token: 0x0600B789 RID: 46985 RVA: 0x004416B4 File Offset: 0x0043F8B4
		public QuestProgressionEventData(BaseObjective objective)
		{
			PersistentPlayerData persistentPlayerData = GameManager.Instance.persistentPlayers.GetPlayerDataFromEntityID(objective.OwnerQuest.SharedOwnerID) ?? objective.OwnerQuest.OwnerJournal.OwnerPlayer.PersistentPlayerData;
			this.ServerId = Helper.GetServerId();
			this.SaveId = Helper.GetSaveId();
			this.QuestProgressionTimestamp = DateTime.UtcNow.ToString("O");
			this.QuestInstanceId = objective.OwnerQuest.QuestUniqueId;
			this.QuestId = objective.OwnerQuest.ID;
			this.QuestName = objective.OwnerQuest.QuestClass.Properties.Values.GetValueOrDefault(QuestClass.PropNameKey);
			this.QuestGroup = objective.OwnerQuest.QuestClass.Properties.Values.GetValueOrDefault(QuestClass.PropGroupNameKey);
			this.QuestCategory = objective.OwnerQuest.QuestClass.Properties.Values.GetValueOrDefault(QuestClass.PropCategoryKey);
			this.QuestTier = ((objective.OwnerQuest.QuestClass.DifficultyTier != 0) ? new int?((int)objective.OwnerQuest.QuestClass.DifficultyTier) : null);
			this.QuestOwnerProviderId = persistentPlayerData.NativeId.ReadablePlatformUserIdentifier;
			this.ProgressType = (objective.Complete ? "Complete" : "Failed");
			this.ObjectiveType = objective.GetType().Name;
			this.ObjectiveParameters = objective.ToParametersDictionary();
		}

		// Token: 0x0600B78A RID: 46986 RVA: 0x00440929 File Offset: 0x0043EB29
		public QuestProgressionEventData()
		{
		}
	}
}
