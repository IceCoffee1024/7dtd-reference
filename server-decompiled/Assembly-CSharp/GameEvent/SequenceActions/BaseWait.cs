using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions
{
	// Token: 0x02001A76 RID: 6774
	[Preserve]
	public class BaseWait : BaseAction
	{
		// Token: 0x170019C0 RID: 6592
		// (get) Token: 0x0600CDC5 RID: 52677 RVA: 0x00010C96 File Offset: 0x0000EE96
		public override bool UseRequirements
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600CDC6 RID: 52678 RVA: 0x004B0520 File Offset: 0x004AE720
		public override BaseAction.ActionCompleteStates OnPerformAction()
		{
			if (this.Requirements != null)
			{
				BaseWait.ConditionTypes conditionType = this.ConditionType;
				if (conditionType == BaseWait.ConditionTypes.Any)
				{
					for (int i = 0; i < this.Requirements.Count; i++)
					{
						if (this.Requirements[i].CanPerform(base.Owner.Target))
						{
							return BaseAction.ActionCompleteStates.InComplete;
						}
					}
					return BaseAction.ActionCompleteStates.Complete;
				}
				if (conditionType == BaseWait.ConditionTypes.All)
				{
					for (int j = 0; j < this.Requirements.Count; j++)
					{
						if (!this.Requirements[j].CanPerform(base.Owner.Target))
						{
							return BaseAction.ActionCompleteStates.Complete;
						}
					}
					return BaseAction.ActionCompleteStates.InComplete;
				}
			}
			return BaseAction.ActionCompleteStates.Complete;
		}

		// Token: 0x0600CDC7 RID: 52679 RVA: 0x004B05B9 File Offset: 0x004AE7B9
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseEnum<BaseWait.ConditionTypes>(BaseWait.PropConditionType, ref this.ConditionType);
		}

		// Token: 0x0600CDC8 RID: 52680 RVA: 0x004B05D3 File Offset: 0x004AE7D3
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseAction CloneChildSettings()
		{
			return new BaseWait
			{
				ConditionType = this.ConditionType
			};
		}

		// Token: 0x04009C38 RID: 39992
		public BaseWait.ConditionTypes ConditionType = BaseWait.ConditionTypes.All;

		// Token: 0x04009C39 RID: 39993
		public static string PropConditionType = "condition_type";

		// Token: 0x02001A77 RID: 6775
		public enum ConditionTypes
		{
			// Token: 0x04009C3B RID: 39995
			Any,
			// Token: 0x04009C3C RID: 39996
			All
		}
	}
}
