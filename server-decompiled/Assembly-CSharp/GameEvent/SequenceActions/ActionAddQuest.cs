using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions
{
	// Token: 0x020019CF RID: 6607
	[Preserve]
	public class ActionAddQuest : ActionBaseClientAction
	{
		// Token: 0x0600CAC4 RID: 51908 RVA: 0x004A02D4 File Offset: 0x0049E4D4
		public override void OnClientPerform(Entity target)
		{
			EntityPlayer entityPlayer = target as EntityPlayer;
			if (entityPlayer != null)
			{
				Quest quest = QuestClass.CreateQuest(this.QuestID);
				entityPlayer.QuestJournal.AddQuest(quest, Quest.QuestSource.ChallengeSystem, this.Notify);
			}
		}

		// Token: 0x0600CAC5 RID: 51909 RVA: 0x004A030A File Offset: 0x0049E50A
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseString(ActionAddQuest.PropQuestID, ref this.QuestID);
			properties.ParseBool(ActionAddQuest.PropNotify, ref this.Notify);
		}

		// Token: 0x0600CAC6 RID: 51910 RVA: 0x004A0335 File Offset: 0x0049E535
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseAction CloneChildSettings()
		{
			return new ActionAddQuest
			{
				targetGroup = this.targetGroup,
				QuestID = this.QuestID,
				Notify = this.Notify
			};
		}

		// Token: 0x040098CC RID: 39116
		public string QuestID;

		// Token: 0x040098CD RID: 39117
		public bool Notify = true;

		// Token: 0x040098CE RID: 39118
		public static string PropQuestID = "quest";

		// Token: 0x040098CF RID: 39119
		public static string PropNotify = "notify";
	}
}
