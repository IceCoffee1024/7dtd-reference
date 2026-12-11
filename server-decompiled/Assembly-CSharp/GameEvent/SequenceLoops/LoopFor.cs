using System;
using GameEvent.SequenceActions;
using UnityEngine.Scripting;

namespace GameEvent.SequenceLoops
{
	// Token: 0x020019BA RID: 6586
	[Preserve]
	public class LoopFor : BaseLoop
	{
		// Token: 0x0600CA65 RID: 51813 RVA: 0x0049D718 File Offset: 0x0049B918
		public override BaseAction.ActionCompleteStates OnPerformAction()
		{
			if (this.loopCount == -1)
			{
				this.loopCount = GameEventManager.GetIntValue(base.Owner.Target as EntityAlive, this.loopCountText, 1);
			}
			if (base.HandleActions() == BaseAction.ActionCompleteStates.Complete)
			{
				this.currentLoop++;
				this.CurrentPhase = 0;
				for (int i = 0; i < this.Actions.Count; i++)
				{
					this.Actions[i].Reset();
				}
				if (this.currentLoop >= this.loopCount)
				{
					this.IsComplete = true;
					return BaseAction.ActionCompleteStates.Complete;
				}
			}
			return BaseAction.ActionCompleteStates.InComplete;
		}

		// Token: 0x0600CA66 RID: 51814 RVA: 0x0049D7AD File Offset: 0x0049B9AD
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void OnReset()
		{
			base.OnReset();
			this.loopCount = -1;
			this.currentLoop = 0;
		}

		// Token: 0x0600CA67 RID: 51815 RVA: 0x0049D7C3 File Offset: 0x0049B9C3
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseString(LoopFor.PropLoopCount, ref this.loopCountText);
		}

		// Token: 0x0600CA68 RID: 51816 RVA: 0x0049D7DD File Offset: 0x0049B9DD
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseAction CloneChildSettings()
		{
			return new LoopFor
			{
				loopCountText = this.loopCountText
			};
		}

		// Token: 0x04009847 RID: 38983
		[PublicizedFrom(EAccessModifier.Private)]
		public int loopCount = -1;

		// Token: 0x04009848 RID: 38984
		[PublicizedFrom(EAccessModifier.Private)]
		public int currentLoop;

		// Token: 0x04009849 RID: 38985
		public string loopCountText;

		// Token: 0x0400984A RID: 38986
		public static string PropLoopCount = "loop_count";
	}
}
