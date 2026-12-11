using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions
{
	// Token: 0x02001A27 RID: 6695
	[Preserve]
	public class ActionSetHordeNight : BaseAction
	{
		// Token: 0x0600CC4C RID: 52300 RVA: 0x004AA389 File Offset: 0x004A8589
		public override BaseAction.ActionCompleteStates OnPerformAction()
		{
			if (GameManager.Instance != null && GameManager.Instance.World != null)
			{
				GameManager.Instance.World.aiDirector.BloodMoonComponent.SetForToday(this.keepBMDay);
			}
			return BaseAction.ActionCompleteStates.Complete;
		}

		// Token: 0x0600CC4D RID: 52301 RVA: 0x004AA3C5 File Offset: 0x004A85C5
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseBool(ActionSetHordeNight.PropKeepBMDay, ref this.keepBMDay);
		}

		// Token: 0x0600CC4E RID: 52302 RVA: 0x004AA3DF File Offset: 0x004A85DF
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseAction CloneChildSettings()
		{
			return new ActionSetHordeNight
			{
				keepBMDay = this.keepBMDay
			};
		}

		// Token: 0x04009AD8 RID: 39640
		[PublicizedFrom(EAccessModifier.Protected)]
		public bool keepBMDay = true;

		// Token: 0x04009AD9 RID: 39641
		public static string PropKeepBMDay = "keep_bm_day";
	}
}
