using System;
using BhvrAnalyticsServices.Interfaces;
using Services;
using Services.Analytics;
using Services.Analytics.Events;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions
{
	// Token: 0x020019D1 RID: 6609
	[Preserve]
	public class ActionAddSkillPoints : ActionBaseClientAction
	{
		// Token: 0x0600CACE RID: 51918 RVA: 0x004A04E0 File Offset: 0x0049E6E0
		public override void OnClientPerform(Entity target)
		{
			EntityPlayer entityPlayer = target as EntityPlayer;
			if (entityPlayer != null)
			{
				int intValue = GameEventManager.GetIntValue(entityPlayer, this.skillPointsText, 1);
				if (intValue <= 0)
				{
					return;
				}
				int skillPoints = entityPlayer.Progression.SkillPoints;
				entityPlayer.Progression.SkillPoints += intValue;
				if (!Helper.IsEditingOrPlaytesting())
				{
					PlayerSkillPointEventData playerSkillPointEventData = new PlayerSkillPointEventData();
					playerSkillPointEventData.ServerId = Helper.GetServerId();
					playerSkillPointEventData.SaveId = Helper.GetSaveId();
					playerSkillPointEventData.TransactionTimestamp = DateTime.UtcNow.ToString("O");
					playerSkillPointEventData.ElapsedTime = (int)(entityPlayer.totalTimePlayed * 60f);
					playerSkillPointEventData.PlayerLevel = entityPlayer.Progression.Level;
					playerSkillPointEventData.InGameDays = GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime);
					playerSkillPointEventData.TransactionType = "Earn";
					playerSkillPointEventData.Amount = entityPlayer.Progression.SkillPoints - skillPoints;
					playerSkillPointEventData.BalanceBefore = skillPoints;
					playerSkillPointEventData.BalanceAfter = entityPlayer.Progression.SkillPoints;
					playerSkillPointEventData.TotalSpent = entityPlayer.Progression.GetAllTimeSkillPointSpent();
					GameEventActionSequence owner = base.Owner;
					playerSkillPointEventData.SPSource = ((owner != null) ? owner.Name : null);
					playerSkillPointEventData.SPTarget = null;
					playerSkillPointEventData.SPTargetDetail = null;
					playerSkillPointEventData.SPTargerLevel = null;
					PlayerSkillPointEventData playerSkillPointEventData2 = playerSkillPointEventData;
					ServiceProvider.Instance.Get<IAnalyticsService>().LogEvent(playerSkillPointEventData2);
				}
			}
		}

		// Token: 0x0600CACF RID: 51919 RVA: 0x004A0636 File Offset: 0x0049E836
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseString(ActionAddSkillPoints.PropSkillPoints, ref this.skillPointsText);
		}

		// Token: 0x0600CAD0 RID: 51920 RVA: 0x004A0650 File Offset: 0x0049E850
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseAction CloneChildSettings()
		{
			return new ActionAddSkillPoints
			{
				skillPointsText = this.skillPointsText
			};
		}

		// Token: 0x040098D6 RID: 39126
		[PublicizedFrom(EAccessModifier.Protected)]
		public string skillPointsText = "";

		// Token: 0x040098D7 RID: 39127
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropSkillPoints = "skill_points";
	}
}
