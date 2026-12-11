using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions
{
	// Token: 0x02001A23 RID: 6691
	[Preserve]
	public class ActionSetDayTime : BaseAction
	{
		// Token: 0x0600CC3D RID: 52285 RVA: 0x004AA0D0 File Offset: 0x004A82D0
		public override BaseAction.ActionCompleteStates OnPerformAction()
		{
			World world = GameManager.Instance.World;
			ulong worldTime = world.worldTime;
			int num = GameUtils.WorldTimeToDays(worldTime);
			int num2 = GameUtils.WorldTimeToHours(worldTime);
			int num3 = GameUtils.WorldTimeToMinutes(worldTime);
			ulong num4 = GameUtils.DayTimeToWorldTime((this.day < 1) ? num : this.day, (this.hours < 0) ? num2 : this.hours, (this.minutes < 0) ? num3 : this.minutes);
			world.SetTimeJump(num4, true);
			return BaseAction.ActionCompleteStates.Complete;
		}

		// Token: 0x0600CC3E RID: 52286 RVA: 0x004AA145 File Offset: 0x004A8345
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseInt(ActionSetDayTime.PropDay, ref this.day);
			properties.ParseInt(ActionSetDayTime.PropHours, ref this.hours);
			properties.ParseInt(ActionSetDayTime.PropMinutes, ref this.minutes);
		}

		// Token: 0x0600CC3F RID: 52287 RVA: 0x004AA181 File Offset: 0x004A8381
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseAction CloneChildSettings()
		{
			return new ActionSetDayTime
			{
				day = this.day,
				hours = this.hours,
				minutes = this.minutes
			};
		}

		// Token: 0x04009AC7 RID: 39623
		[PublicizedFrom(EAccessModifier.Protected)]
		public int day = -1;

		// Token: 0x04009AC8 RID: 39624
		[PublicizedFrom(EAccessModifier.Protected)]
		public int hours = -1;

		// Token: 0x04009AC9 RID: 39625
		[PublicizedFrom(EAccessModifier.Protected)]
		public int minutes = -1;

		// Token: 0x04009ACA RID: 39626
		public static string PropDay = "day";

		// Token: 0x04009ACB RID: 39627
		public static string PropHours = "hours";

		// Token: 0x04009ACC RID: 39628
		public static string PropMinutes = "minutes";
	}
}
