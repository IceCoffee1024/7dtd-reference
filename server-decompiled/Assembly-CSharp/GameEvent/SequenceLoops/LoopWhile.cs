using System;
using GameEvent.SequenceActions;
using UnityEngine.Scripting;

namespace GameEvent.SequenceLoops
{
	// Token: 0x020019BB RID: 6587
	[Preserve]
	public class LoopWhile : BaseLoop
	{
		// Token: 0x1700199B RID: 6555
		// (get) Token: 0x0600CA6B RID: 51819 RVA: 0x00010C96 File Offset: 0x0000EE96
		public override bool UseRequirements
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600CA6C RID: 51820 RVA: 0x0049D80C File Offset: 0x0049BA0C
		public override BaseAction.ActionCompleteStates OnPerformAction()
		{
			if (!this.runLoop)
			{
				this.runLoop = this.CheckCondition();
			}
			if (this.runLoop)
			{
				if (base.HandleActions() == BaseAction.ActionCompleteStates.Complete)
				{
					this.CurrentPhase = 0;
					for (int i = 0; i < this.Actions.Count; i++)
					{
						this.Actions[i].Reset();
					}
					this.runLoop = false;
				}
				return BaseAction.ActionCompleteStates.InComplete;
			}
			return BaseAction.ActionCompleteStates.Complete;
		}

		// Token: 0x0600CA6D RID: 51821 RVA: 0x0049D878 File Offset: 0x0049BA78
		[PublicizedFrom(EAccessModifier.Private)]
		public bool CheckCondition()
		{
			if (this.Requirements != null)
			{
				LoopWhile.ConditionTypes conditionType = this.ConditionType;
				if (conditionType == LoopWhile.ConditionTypes.Any)
				{
					bool flag = false;
					for (int i = 0; i < this.Requirements.Count; i++)
					{
						if (this.Requirements[i].CanPerform(base.Owner.Target))
						{
							flag = true;
							break;
						}
					}
					return flag;
				}
				if (conditionType == LoopWhile.ConditionTypes.All)
				{
					for (int j = 0; j < this.Requirements.Count; j++)
					{
						if (!this.Requirements[j].CanPerform(base.Owner.Target))
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x0600CA6E RID: 51822 RVA: 0x0049D918 File Offset: 0x0049BB18
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseEnum<LoopWhile.ConditionTypes>(LoopWhile.PropConditionType, ref this.ConditionType);
		}

		// Token: 0x0600CA6F RID: 51823 RVA: 0x0049D932 File Offset: 0x0049BB32
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseAction CloneChildSettings()
		{
			return new LoopWhile
			{
				ConditionType = this.ConditionType
			};
		}

		// Token: 0x0400984B RID: 38987
		public LoopWhile.ConditionTypes ConditionType = LoopWhile.ConditionTypes.All;

		// Token: 0x0400984C RID: 38988
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropConditionType = "condition_type";

		// Token: 0x0400984D RID: 38989
		[PublicizedFrom(EAccessModifier.Private)]
		public bool runLoop;

		// Token: 0x020019BC RID: 6588
		public enum ConditionTypes
		{
			// Token: 0x0400984F RID: 38991
			Any,
			// Token: 0x04009850 RID: 38992
			All
		}
	}
}
