using System;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016D1 RID: 5841
	[EventTitle("QuestAdded")]
	public class PlayerDeathEventData : BaseEventData
	{
		// Token: 0x1700166C RID: 5740
		// (get) Token: 0x0600B690 RID: 46736 RVA: 0x00440E2C File Offset: 0x0043F02C
		public override string EventType
		{
			get
			{
				return "player_death";
			}
		}

		// Token: 0x1700166D RID: 5741
		// (get) Token: 0x0600B691 RID: 46737 RVA: 0x00440E33 File Offset: 0x0043F033
		// (set) Token: 0x0600B692 RID: 46738 RVA: 0x00440E3B File Offset: 0x0043F03B
		[JsonProperty(PropertyName = "server_id")]
		[Description("Server identity")]
		public string ServerId { get; set; }

		// Token: 0x1700166E RID: 5742
		// (get) Token: 0x0600B693 RID: 46739 RVA: 0x00440E44 File Offset: 0x0043F044
		// (set) Token: 0x0600B694 RID: 46740 RVA: 0x00440E4C File Offset: 0x0043F04C
		[JsonProperty(PropertyName = "save_id")]
		[Description("Save/world identity")]
		public string SaveId { get; set; }

		// Token: 0x1700166F RID: 5743
		// (get) Token: 0x0600B695 RID: 46741 RVA: 0x00440E55 File Offset: 0x0043F055
		// (set) Token: 0x0600B696 RID: 46742 RVA: 0x00440E5D File Offset: 0x0043F05D
		[JsonProperty(PropertyName = "death_ts")]
		[Description("Time of event trigger")]
		[DateTimeFormat]
		public string DeathTimestamp { get; set; }

		// Token: 0x17001670 RID: 5744
		// (get) Token: 0x0600B697 RID: 46743 RVA: 0x00440E66 File Offset: 0x0043F066
		// (set) Token: 0x0600B698 RID: 46744 RVA: 0x00440E6E File Offset: 0x0043F06E
		[JsonProperty(PropertyName = "elapsed_time")]
		[Description("cumulative number of seconds online on this server at the time of death")]
		public uint ElapsedTime { get; set; }

		// Token: 0x17001671 RID: 5745
		// (get) Token: 0x0600B699 RID: 46745 RVA: 0x00440E77 File Offset: 0x0043F077
		// (set) Token: 0x0600B69A RID: 46746 RVA: 0x00440E7F File Offset: 0x0043F07F
		[JsonProperty(PropertyName = "cause_of_death")]
		[Description("the cause of death like heat, cold, the name of the disease, etc.")]
		public string CauseOfDeath { get; set; }

		// Token: 0x17001672 RID: 5746
		// (get) Token: 0x0600B69B RID: 46747 RVA: 0x00440E88 File Offset: 0x0043F088
		// (set) Token: 0x0600B69C RID: 46748 RVA: 0x00440E90 File Offset: 0x0043F090
		[JsonProperty(PropertyName = "cause_of_death_provider_id")]
		[KrakenIdTransform("$.cause_of_death_provider_id")]
		[Description("If cause of death is another player, this is the player's provider id, otherwise this field is null")]
		public string CauseOfDeathProviderId { get; set; }

		// Token: 0x17001673 RID: 5747
		// (get) Token: 0x0600B69D RID: 46749 RVA: 0x00440E99 File Offset: 0x0043F099
		// (set) Token: 0x0600B69E RID: 46750 RVA: 0x00440EA1 File Offset: 0x0043F0A1
		[JsonProperty(PropertyName = "damage_taken")]
		[Description("Damage value of ‘last hit'")]
		public int DamageTaken { get; set; }

		// Token: 0x17001674 RID: 5748
		// (get) Token: 0x0600B69F RID: 46751 RVA: 0x00440EAA File Offset: 0x0043F0AA
		// (set) Token: 0x0600B6A0 RID: 46752 RVA: 0x00440EB2 File Offset: 0x0043F0B2
		[JsonProperty(PropertyName = "count_foes_engaged")]
		[Description("The enemies around the player when they die.")]
		public int CountFoesEngaged { get; set; }

		// Token: 0x17001675 RID: 5749
		// (get) Token: 0x0600B6A1 RID: 46753 RVA: 0x00440EBB File Offset: 0x0043F0BB
		// (set) Token: 0x0600B6A2 RID: 46754 RVA: 0x00440EC3 File Offset: 0x0043F0C3
		[JsonProperty(PropertyName = "foes_engaged")]
		[Description("List of enemies currently in combat with the player at the time of death")]
		public object FoesEngaged { get; set; }

		// Token: 0x17001676 RID: 5750
		// (get) Token: 0x0600B6A3 RID: 46755 RVA: 0x00440ECC File Offset: 0x0043F0CC
		// (set) Token: 0x0600B6A4 RID: 46756 RVA: 0x00440ED4 File Offset: 0x0043F0D4
		[JsonProperty(PropertyName = "active_conditions")]
		[Description("the list of conditions currently affecting the player, their duration, their damage_type and so on.")]
		public object ActiveConditions { get; set; }

		// Token: 0x17001677 RID: 5751
		// (get) Token: 0x0600B6A5 RID: 46757 RVA: 0x00440EDD File Offset: 0x0043F0DD
		// (set) Token: 0x0600B6A6 RID: 46758 RVA: 0x00440EE5 File Offset: 0x0043F0E5
		[JsonProperty(PropertyName = "player_state")]
		[Description("For each of the character stats (Stamina, Health, Water, Food, Temperature):\n\nCurrent_Value (at the time of death), Max_Value,")]
		public object PlayerState { get; set; }

		// Token: 0x17001678 RID: 5752
		// (get) Token: 0x0600B6A7 RID: 46759 RVA: 0x00440EEE File Offset: 0x0043F0EE
		// (set) Token: 0x0600B6A8 RID: 46760 RVA: 0x00440EF6 File Offset: 0x0043F0F6
		[JsonProperty(PropertyName = "player_loc")]
		[Description("Coordinates of the player' location at the time of death.")]
		public string PlayerLocation { get; set; }

		// Token: 0x17001679 RID: 5753
		// (get) Token: 0x0600B6A9 RID: 46761 RVA: 0x00440EFF File Offset: 0x0043F0FF
		// (set) Token: 0x0600B6AA RID: 46762 RVA: 0x00440F07 File Offset: 0x0043F107
		[JsonProperty(PropertyName = "biome_id")]
		[Description("Id of the biome where they died")]
		public string BiomeId { get; set; }

		// Token: 0x1700167A RID: 5754
		// (get) Token: 0x0600B6AB RID: 46763 RVA: 0x00440F10 File Offset: 0x0043F110
		// (set) Token: 0x0600B6AC RID: 46764 RVA: 0x00440F18 File Offset: 0x0043F118
		[JsonProperty(PropertyName = "biome_name")]
		[Description("name of the biome where they died")]
		public string BiomeName { get; set; }

		// Token: 0x1700167B RID: 5755
		// (get) Token: 0x0600B6AD RID: 46765 RVA: 0x00440F21 File Offset: 0x0043F121
		// (set) Token: 0x0600B6AE RID: 46766 RVA: 0x00440F29 File Offset: 0x0043F129
		[JsonProperty(PropertyName = "poi_id")]
		[Description("POI ID if player died in a POI otherwise use biome location as shown in the HUD.")]
		public string PoiId { get; set; }

		// Token: 0x1700167C RID: 5756
		// (get) Token: 0x0600B6AF RID: 46767 RVA: 0x00440F32 File Offset: 0x0043F132
		// (set) Token: 0x0600B6B0 RID: 46768 RVA: 0x00440F3A File Offset: 0x0043F13A
		[JsonProperty(PropertyName = "poi_name")]
		[Description("POI name if player died in a POI otherwise use biome location as shown in the HUD.")]
		public string PoiName { get; set; }

		// Token: 0x1700167D RID: 5757
		// (get) Token: 0x0600B6B1 RID: 46769 RVA: 0x00440F43 File Offset: 0x0043F143
		// (set) Token: 0x0600B6B2 RID: 46770 RVA: 0x00440F4B File Offset: 0x0043F14B
		[JsonProperty(PropertyName = "party_loc")]
		[Description("Coordinates of the player's teammates at the time of their death.")]
		public object PartyLoc { get; set; }

		// Token: 0x1700167E RID: 5758
		// (get) Token: 0x0600B6B3 RID: 46771 RVA: 0x00440F54 File Offset: 0x0043F154
		// (set) Token: 0x0600B6B4 RID: 46772 RVA: 0x00440F5C File Offset: 0x0043F15C
		[JsonProperty(PropertyName = "player_inventory")]
		[Description("backpack: what the player was holding in their backback at the time of death.\n\ntoolbelt: what the player was holding in their toolbet at the time of death.\n\ngear: what the player had equipped at the time of death.")]
		public object PlayerInventory { get; set; }

		// Token: 0x040088B3 RID: 34995
		public const float EngagedFoeRange = 10f;

		// Token: 0x040088B9 RID: 35001
		[JsonProperty(PropertyName = "cause_of_death_buff_id")]
		[Description("If the death is caused by a buff, this is the buff's id")]
		public string CauseOfDeathBuffId;

		// Token: 0x040088BA RID: 35002
		[JsonProperty(PropertyName = "cause_of_death_item_id")]
		[Description("If the death is caused by an item, this is the item's id")]
		public string CauseOfDeathItemId;

		// Token: 0x040088BB RID: 35003
		[JsonProperty(PropertyName = "cause_of_death_entity_id")]
		[Description("This is the id of the entity that caused the death")]
		public string CauseOfDeathEntityId;

		// Token: 0x040088C9 RID: 35017
		[JsonProperty(PropertyName = "death_penalty")]
		[Description("What the penalty for that death was: XP loss, None, etc.")]
		public string DeathPenalty;

		// Token: 0x020016D2 RID: 5842
		public struct EngagedEnemyData
		{
			// Token: 0x1700167F RID: 5759
			// (get) Token: 0x0600B6B6 RID: 46774 RVA: 0x00440F65 File Offset: 0x0043F165
			// (set) Token: 0x0600B6B7 RID: 46775 RVA: 0x00440F6D File Offset: 0x0043F16D
			[JsonProperty(PropertyName = "entity_id")]
			public string EntityId { readonly get; set; }

			// Token: 0x17001680 RID: 5760
			// (get) Token: 0x0600B6B8 RID: 46776 RVA: 0x00440F76 File Offset: 0x0043F176
			// (set) Token: 0x0600B6B9 RID: 46777 RVA: 0x00440F7E File Offset: 0x0043F17E
			[JsonProperty(PropertyName = "count")]
			public int Count { readonly get; set; }
		}

		// Token: 0x020016D3 RID: 5843
		public struct ActiveConditionData
		{
			// Token: 0x17001681 RID: 5761
			// (get) Token: 0x0600B6BA RID: 46778 RVA: 0x00440F87 File Offset: 0x0043F187
			// (set) Token: 0x0600B6BB RID: 46779 RVA: 0x00440F8F File Offset: 0x0043F18F
			[JsonProperty(PropertyName = "condition_name")]
			public string ConditionName { readonly get; set; }
		}

		// Token: 0x020016D4 RID: 5844
		public struct PlayerStateData
		{
			// Token: 0x17001682 RID: 5762
			// (get) Token: 0x0600B6BC RID: 46780 RVA: 0x00440F98 File Offset: 0x0043F198
			// (set) Token: 0x0600B6BD RID: 46781 RVA: 0x00440FA0 File Offset: 0x0043F1A0
			[JsonProperty(PropertyName = "max_stamina")]
			public float MaxStamina { readonly get; set; }

			// Token: 0x17001683 RID: 5763
			// (get) Token: 0x0600B6BE RID: 46782 RVA: 0x00440FA9 File Offset: 0x0043F1A9
			// (set) Token: 0x0600B6BF RID: 46783 RVA: 0x00440FB1 File Offset: 0x0043F1B1
			[JsonProperty(PropertyName = "current_stamina")]
			public float CurrentStamina { readonly get; set; }

			// Token: 0x17001684 RID: 5764
			// (get) Token: 0x0600B6C0 RID: 46784 RVA: 0x00440FBA File Offset: 0x0043F1BA
			// (set) Token: 0x0600B6C1 RID: 46785 RVA: 0x00440FC2 File Offset: 0x0043F1C2
			[JsonProperty(PropertyName = "max_health")]
			public float MaxHealth { readonly get; set; }

			// Token: 0x17001685 RID: 5765
			// (get) Token: 0x0600B6C2 RID: 46786 RVA: 0x00440FCB File Offset: 0x0043F1CB
			// (set) Token: 0x0600B6C3 RID: 46787 RVA: 0x00440FD3 File Offset: 0x0043F1D3
			[JsonProperty(PropertyName = "current_health")]
			public float CurrentHealth { readonly get; set; }

			// Token: 0x17001686 RID: 5766
			// (get) Token: 0x0600B6C4 RID: 46788 RVA: 0x00440FDC File Offset: 0x0043F1DC
			// (set) Token: 0x0600B6C5 RID: 46789 RVA: 0x00440FE4 File Offset: 0x0043F1E4
			[JsonProperty(PropertyName = "max_water")]
			public float MaxWater { readonly get; set; }

			// Token: 0x17001687 RID: 5767
			// (get) Token: 0x0600B6C6 RID: 46790 RVA: 0x00440FED File Offset: 0x0043F1ED
			// (set) Token: 0x0600B6C7 RID: 46791 RVA: 0x00440FF5 File Offset: 0x0043F1F5
			[JsonProperty(PropertyName = "current_water")]
			public float CurrentWater { readonly get; set; }

			// Token: 0x17001688 RID: 5768
			// (get) Token: 0x0600B6C8 RID: 46792 RVA: 0x00440FFE File Offset: 0x0043F1FE
			// (set) Token: 0x0600B6C9 RID: 46793 RVA: 0x00441006 File Offset: 0x0043F206
			[JsonProperty(PropertyName = "max_food")]
			public float MaxFood { readonly get; set; }

			// Token: 0x17001689 RID: 5769
			// (get) Token: 0x0600B6CA RID: 46794 RVA: 0x0044100F File Offset: 0x0043F20F
			// (set) Token: 0x0600B6CB RID: 46795 RVA: 0x00441017 File Offset: 0x0043F217
			[JsonProperty(PropertyName = "current_food")]
			public float CurrentFood { readonly get; set; }

			// Token: 0x1700168A RID: 5770
			// (get) Token: 0x0600B6CC RID: 46796 RVA: 0x00441020 File Offset: 0x0043F220
			// (set) Token: 0x0600B6CD RID: 46797 RVA: 0x00441028 File Offset: 0x0043F228
			[JsonProperty(PropertyName = "temperature")]
			public float Temperature { readonly get; set; }
		}

		// Token: 0x020016D5 RID: 5845
		public struct PlayerInventoryData
		{
			// Token: 0x1700168B RID: 5771
			// (get) Token: 0x0600B6CE RID: 46798 RVA: 0x00441031 File Offset: 0x0043F231
			// (set) Token: 0x0600B6CF RID: 46799 RVA: 0x00441039 File Offset: 0x0043F239
			public object Inventory { readonly get; set; }

			// Token: 0x1700168C RID: 5772
			// (get) Token: 0x0600B6D0 RID: 46800 RVA: 0x00441042 File Offset: 0x0043F242
			// (set) Token: 0x0600B6D1 RID: 46801 RVA: 0x0044104A File Offset: 0x0043F24A
			public object Toolbelt { readonly get; set; }

			// Token: 0x1700168D RID: 5773
			// (get) Token: 0x0600B6D2 RID: 46802 RVA: 0x00441053 File Offset: 0x0043F253
			// (set) Token: 0x0600B6D3 RID: 46803 RVA: 0x0044105B File Offset: 0x0043F25B
			public object Gear { readonly get; set; }
		}

		// Token: 0x020016D6 RID: 5846
		[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
		public struct InventoryItemData
		{
			// Token: 0x1700168E RID: 5774
			// (get) Token: 0x0600B6D4 RID: 46804 RVA: 0x00441064 File Offset: 0x0043F264
			// (set) Token: 0x0600B6D5 RID: 46805 RVA: 0x0044106C File Offset: 0x0043F26C
			public int Slot { readonly get; set; }

			// Token: 0x1700168F RID: 5775
			// (get) Token: 0x0600B6D6 RID: 46806 RVA: 0x00441075 File Offset: 0x0043F275
			// (set) Token: 0x0600B6D7 RID: 46807 RVA: 0x0044107D File Offset: 0x0043F27D
			public bool? IsEncumberedSlot { readonly get; set; }

			// Token: 0x17001690 RID: 5776
			// (get) Token: 0x0600B6D8 RID: 46808 RVA: 0x00441086 File Offset: 0x0043F286
			// (set) Token: 0x0600B6D9 RID: 46809 RVA: 0x0044108E File Offset: 0x0043F28E
			public string ObjectName { readonly get; set; }

			// Token: 0x17001691 RID: 5777
			// (get) Token: 0x0600B6DA RID: 46810 RVA: 0x00441097 File Offset: 0x0043F297
			// (set) Token: 0x0600B6DB RID: 46811 RVA: 0x0044109F File Offset: 0x0043F29F
			public int Quantity { readonly get; set; }

			// Token: 0x17001692 RID: 5778
			// (get) Token: 0x0600B6DC RID: 46812 RVA: 0x004410A8 File Offset: 0x0043F2A8
			// (set) Token: 0x0600B6DD RID: 46813 RVA: 0x004410B0 File Offset: 0x0043F2B0
			public float Durability { readonly get; set; }
		}
	}
}
