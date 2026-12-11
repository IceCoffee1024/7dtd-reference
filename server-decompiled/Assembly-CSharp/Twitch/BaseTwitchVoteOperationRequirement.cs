using System;

namespace Twitch
{
	// Token: 0x020018DF RID: 6367
	public class BaseTwitchVoteOperationRequirement : BaseTwitchVoteRequirement
	{
		// Token: 0x0600C410 RID: 50192 RVA: 0x000027FC File Offset: 0x000009FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void OnInit()
		{
		}

		// Token: 0x0600C411 RID: 50193 RVA: 0x00483FC0 File Offset: 0x004821C0
		public override bool CanPerform(EntityPlayer player)
		{
			float num = this.LeftSide(player);
			float num2 = this.RightSide(player);
			switch (this.operation)
			{
			case BaseTwitchVoteOperationRequirement.OperationTypes.Equals:
			case BaseTwitchVoteOperationRequirement.OperationTypes.EQ:
			case BaseTwitchVoteOperationRequirement.OperationTypes.E:
				return num == num2;
			case BaseTwitchVoteOperationRequirement.OperationTypes.NotEquals:
			case BaseTwitchVoteOperationRequirement.OperationTypes.NEQ:
			case BaseTwitchVoteOperationRequirement.OperationTypes.NE:
				return num != num2;
			case BaseTwitchVoteOperationRequirement.OperationTypes.Less:
			case BaseTwitchVoteOperationRequirement.OperationTypes.LessThan:
			case BaseTwitchVoteOperationRequirement.OperationTypes.LT:
				return num < num2;
			case BaseTwitchVoteOperationRequirement.OperationTypes.Greater:
			case BaseTwitchVoteOperationRequirement.OperationTypes.GreaterThan:
			case BaseTwitchVoteOperationRequirement.OperationTypes.GT:
				return num > num2;
			case BaseTwitchVoteOperationRequirement.OperationTypes.LessOrEqual:
			case BaseTwitchVoteOperationRequirement.OperationTypes.LessThanOrEqualTo:
			case BaseTwitchVoteOperationRequirement.OperationTypes.LTE:
				return num <= num2;
			case BaseTwitchVoteOperationRequirement.OperationTypes.GreaterOrEqual:
			case BaseTwitchVoteOperationRequirement.OperationTypes.GreaterThanOrEqualTo:
			case BaseTwitchVoteOperationRequirement.OperationTypes.GTE:
				return num >= num2;
			default:
				return true;
			}
		}

		// Token: 0x0600C412 RID: 50194 RVA: 0x0003D30A File Offset: 0x0003B50A
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual float LeftSide(EntityPlayer player)
		{
			return 0f;
		}

		// Token: 0x0600C413 RID: 50195 RVA: 0x0003D30A File Offset: 0x0003B50A
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual float RightSide(EntityPlayer player)
		{
			return 0f;
		}

		// Token: 0x0600C414 RID: 50196 RVA: 0x0048405E File Offset: 0x0048225E
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseEnum<BaseTwitchVoteOperationRequirement.OperationTypes>(BaseTwitchVoteOperationRequirement.PropOperation, ref this.operation);
		}

		// Token: 0x04009455 RID: 37973
		[PublicizedFrom(EAccessModifier.Protected)]
		public BaseTwitchVoteOperationRequirement.OperationTypes operation;

		// Token: 0x04009456 RID: 37974
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropOperation = "operation";

		// Token: 0x020018E0 RID: 6368
		[PublicizedFrom(EAccessModifier.Protected)]
		public enum OperationTypes
		{
			// Token: 0x04009458 RID: 37976
			None,
			// Token: 0x04009459 RID: 37977
			Equals,
			// Token: 0x0400945A RID: 37978
			EQ,
			// Token: 0x0400945B RID: 37979
			E,
			// Token: 0x0400945C RID: 37980
			NotEquals,
			// Token: 0x0400945D RID: 37981
			NEQ,
			// Token: 0x0400945E RID: 37982
			NE,
			// Token: 0x0400945F RID: 37983
			Less,
			// Token: 0x04009460 RID: 37984
			LessThan,
			// Token: 0x04009461 RID: 37985
			LT,
			// Token: 0x04009462 RID: 37986
			Greater,
			// Token: 0x04009463 RID: 37987
			GreaterThan,
			// Token: 0x04009464 RID: 37988
			GT,
			// Token: 0x04009465 RID: 37989
			LessOrEqual,
			// Token: 0x04009466 RID: 37990
			LessThanOrEqualTo,
			// Token: 0x04009467 RID: 37991
			LTE,
			// Token: 0x04009468 RID: 37992
			GreaterOrEqual,
			// Token: 0x04009469 RID: 37993
			GreaterThanOrEqualTo,
			// Token: 0x0400946A RID: 37994
			GTE
		}
	}
}
