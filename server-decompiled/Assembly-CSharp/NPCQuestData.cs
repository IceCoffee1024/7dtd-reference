using System;
using System.Collections.Generic;

// Token: 0x020009F8 RID: 2552
public class NPCQuestData
{
	// Token: 0x04003BB4 RID: 15284
	public Dictionary<int, NPCQuestData.PlayerQuestData> PlayerQuestList = new Dictionary<int, NPCQuestData.PlayerQuestData>();

	// Token: 0x020009F9 RID: 2553
	public class PlayerQuestData
	{
		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06004B68 RID: 19304 RVA: 0x001D6BC2 File Offset: 0x001D4DC2
		// (set) Token: 0x06004B69 RID: 19305 RVA: 0x001D6BCA File Offset: 0x001D4DCA
		public List<Quest> QuestList
		{
			get
			{
				return this.questList;
			}
			set
			{
				this.questList = value;
				this.LastUpdate = GameManager.Instance.World.GetWorldTime() / 24000UL * 24000UL;
			}
		}

		// Token: 0x06004B6A RID: 19306 RVA: 0x001D6BF6 File Offset: 0x001D4DF6
		public PlayerQuestData(List<Quest> questList)
		{
			this.QuestList = questList;
		}

		// Token: 0x04003BB5 RID: 15285
		[PublicizedFrom(EAccessModifier.Private)]
		public List<Quest> questList;

		// Token: 0x04003BB6 RID: 15286
		public ulong LastUpdate;
	}
}
