using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions
{
	// Token: 0x02001A2D RID: 6701
	[Preserve]
	public class ActionSetStorm : BaseAction
	{
		// Token: 0x0600CC65 RID: 52325 RVA: 0x004AA988 File Offset: 0x004A8B88
		public override BaseAction.ActionCompleteStates OnPerformAction()
		{
			float floatValue = GameEventManager.GetFloatValue(base.Owner.Target as EntityAlive, this.timeText, 1f);
			WeatherManager.Instance.SetStorm(null, (int)(floatValue * 1000f));
			WeatherManager.Instance.TriggerUpdate();
			return BaseAction.ActionCompleteStates.Complete;
		}

		// Token: 0x0600CC66 RID: 52326 RVA: 0x004AA9D4 File Offset: 0x004A8BD4
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseString(ActionSetStorm.PropTime, ref this.timeText);
		}

		// Token: 0x0600CC67 RID: 52327 RVA: 0x004AA9EE File Offset: 0x004A8BEE
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseAction CloneChildSettings()
		{
			return new ActionSetStorm
			{
				timeText = this.timeText
			};
		}

		// Token: 0x04009AF2 RID: 39666
		[PublicizedFrom(EAccessModifier.Protected)]
		public string timeText;

		// Token: 0x04009AF3 RID: 39667
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropTime = "hours";
	}
}
