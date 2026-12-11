using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions
{
	// Token: 0x02001A24 RID: 6692
	[Preserve]
	public class ActionSetEventFlag : ActionBaseTargetAction
	{
		// Token: 0x0600CC42 RID: 52290 RVA: 0x004AA1E9 File Offset: 0x004A83E9
		public override BaseAction.ActionCompleteStates PerformTargetAction(Entity target)
		{
			GameEventManager.Current.SetGameEventFlag(this.eventFlag, this.enable, GameEventManager.GetFloatValue(target as EntityAlive, this.durationText, 0f), false);
			return BaseAction.ActionCompleteStates.Complete;
		}

		// Token: 0x0600CC43 RID: 52291 RVA: 0x004AA219 File Offset: 0x004A8419
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseEnum<GameEventManager.GameEventFlagTypes>(ActionSetEventFlag.PropEventFlag, ref this.eventFlag);
			properties.ParseBool(ActionSetEventFlag.PropEnable, ref this.enable);
			properties.ParseString(ActionSetEventFlag.PropDuration, ref this.durationText);
		}

		// Token: 0x0600CC44 RID: 52292 RVA: 0x004AA255 File Offset: 0x004A8455
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseAction CloneChildSettings()
		{
			return new ActionSetEventFlag
			{
				targetGroup = this.targetGroup,
				eventFlag = this.eventFlag,
				enable = this.enable,
				durationText = this.durationText
			};
		}

		// Token: 0x04009ACD RID: 39629
		[PublicizedFrom(EAccessModifier.Protected)]
		public GameEventManager.GameEventFlagTypes eventFlag = GameEventManager.GameEventFlagTypes.Invalid;

		// Token: 0x04009ACE RID: 39630
		[PublicizedFrom(EAccessModifier.Protected)]
		public bool enable;

		// Token: 0x04009ACF RID: 39631
		[PublicizedFrom(EAccessModifier.Protected)]
		public string durationText;

		// Token: 0x04009AD0 RID: 39632
		public static string PropEventFlag = "event_flag";

		// Token: 0x04009AD1 RID: 39633
		public static string PropEnable = "enable";

		// Token: 0x04009AD2 RID: 39634
		public static string PropDuration = "duration";
	}
}
