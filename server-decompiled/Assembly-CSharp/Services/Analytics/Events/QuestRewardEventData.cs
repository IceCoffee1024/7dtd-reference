using System;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016E2 RID: 5858
	[EventTitle("QuestReward")]
	public class QuestRewardEventData : BaseEventData
	{
		// Token: 0x170016F4 RID: 5876
		// (get) Token: 0x0600B7A3 RID: 47011 RVA: 0x004418FC File Offset: 0x0043FAFC
		public override string EventType
		{
			get
			{
				return "quest_reward";
			}
		}

		// Token: 0x0600B7A4 RID: 47012 RVA: 0x00441904 File Offset: 0x0043FB04
		public static QuestRewardEventData.RewardData BaseRewardToRewardData(BaseReward reward)
		{
			ItemStack rewardItem = reward.GetRewardItem();
			QuestRewardEventData.RewardData rewardData;
			if (reward is RewardExp)
			{
				rewardData = new QuestRewardEventData.RewardData
				{
					reward_type = "XP",
					reward_id = null,
					reward_count = new int?(Convert.ToInt32(reward.Value))
				};
				return rewardData;
			}
			if (reward is RewardItem || reward is RewardLootItem || reward is RewardTreasureItem)
			{
				rewardData = new QuestRewardEventData.RewardData
				{
					reward_type = "Item",
					reward_id = rewardItem.itemValue.ItemClass.Name,
					reward_count = new int?(rewardItem.count)
				};
				return rewardData;
			}
			if (reward is RewardLevel)
			{
				rewardData = new QuestRewardEventData.RewardData
				{
					reward_type = "Level",
					reward_id = null,
					reward_count = new int?(Convert.ToInt32(reward.Value))
				};
				return rewardData;
			}
			if (reward is RewardQuest)
			{
				rewardData = new QuestRewardEventData.RewardData
				{
					reward_type = "Quest",
					reward_id = reward.ID,
					reward_count = null
				};
				return rewardData;
			}
			if (reward is RewardRecipe)
			{
				rewardData = new QuestRewardEventData.RewardData
				{
					reward_type = "Recipe",
					reward_id = reward.ID,
					reward_count = null
				};
				return rewardData;
			}
			if (reward is RewardShowMessageWindow)
			{
				rewardData = new QuestRewardEventData.RewardData
				{
					reward_type = "MessageWindow",
					reward_id = null,
					reward_count = null
				};
				return rewardData;
			}
			if (reward is RewardSkill)
			{
				rewardData = new QuestRewardEventData.RewardData
				{
					reward_type = "Skill",
					reward_id = reward.ID,
					reward_count = null
				};
				return rewardData;
			}
			if (!(reward is RewardSkillPoints))
			{
				throw new ArgumentOutOfRangeException("reward");
			}
			rewardData = new QuestRewardEventData.RewardData
			{
				reward_type = "SkillPoint",
				reward_id = null,
				reward_count = new int?(Convert.ToInt32(reward.Value))
			};
			return rewardData;
		}

		// Token: 0x04008950 RID: 35152
		[JsonProperty(PropertyName = "server_id")]
		public string ServerId;

		// Token: 0x04008951 RID: 35153
		[JsonProperty(PropertyName = "save_id")]
		[Description("Save/world identity")]
		public string SaveId;

		// Token: 0x04008952 RID: 35154
		[JsonProperty(PropertyName = "quest_reward_ts")]
		[DateTimeFormat]
		public string QuestRewardTimestamp;

		// Token: 0x04008953 RID: 35155
		[JsonProperty(PropertyName = "quest_instance_id")]
		[Description("Primary join key — unique per accepted instance; identical across quest_started → quest_progression → quest_removed.")]
		public string QuestInstanceId;

		// Token: 0x04008954 RID: 35156
		[JsonProperty(PropertyName = "quest_id")]
		[Description("Quest ID")]
		public string QuestId;

		// Token: 0x04008955 RID: 35157
		[JsonProperty(PropertyName = "quest_name")]
		[Description("English localization of the quest name")]
		public string QuestName;

		// Token: 0x04008956 RID: 35158
		[JsonProperty(PropertyName = "quest_group")]
		[Description("The quest group (will most likely be used when story mode gets more fleshed out).)")]
		public string QuestGroup;

		// Token: 0x04008957 RID: 35159
		[JsonProperty(PropertyName = "quest_category")]
		[Description("The category of the quest.")]
		public string QuestCategory;

		// Token: 0x04008958 RID: 35160
		[JsonProperty(PropertyName = "quest_tier")]
		[Description("Quest difficulty tier.")]
		public int? QuestTier;

		// Token: 0x04008959 RID: 35161
		[JsonProperty(PropertyName = "items")]
		[Description("The list of items awarded automatically. Typically XP and Dukes.")]
		public object Items;

		// Token: 0x0400895A RID: 35162
		[JsonProperty(PropertyName = "available_rewards")]
		[Description("The list of rewards the player must choose from.")]
		public object AvailableRewards;

		// Token: 0x0400895B RID: 35163
		[JsonProperty(PropertyName = "count_choices")]
		[Description("The number of choices the player gets. ie if Choose 2 it should return 2.")]
		public int CountChoices;

		// Token: 0x0400895C RID: 35164
		[JsonProperty(PropertyName = "rewards_chosen")]
		[Description("The reward(s) chosen by the player")]
		public object RewardsChosen;

		// Token: 0x020016E3 RID: 5859
		[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
		public struct RewardData
		{
			// Token: 0x0400895D RID: 35165
			public string reward_type;

			// Token: 0x0400895E RID: 35166
			public string reward_id;

			// Token: 0x0400895F RID: 35167
			public int? reward_count;
		}
	}
}
