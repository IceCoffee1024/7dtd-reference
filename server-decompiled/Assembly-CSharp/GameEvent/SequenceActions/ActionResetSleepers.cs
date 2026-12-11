using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions
{
	// Token: 0x02001A20 RID: 6688
	[Preserve]
	public class ActionResetSleepers : BaseAction
	{
		// Token: 0x0600CC2D RID: 52269 RVA: 0x004A98FA File Offset: 0x004A7AFA
		public override BaseAction.ActionCompleteStates OnPerformAction()
		{
			GameManager.Instance.World.ResetSleeperVolumes();
			Log.Out("Reset all sleeper volumes");
			return BaseAction.ActionCompleteStates.Complete;
		}

		// Token: 0x0600CC2E RID: 52270 RVA: 0x004A9916 File Offset: 0x004A7B16
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseAction CloneChildSettings()
		{
			return new ActionResetSleepers();
		}
	}
}
