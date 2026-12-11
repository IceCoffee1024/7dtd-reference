using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x0200062B RID: 1579
[Preserve]
public class BaseOperationLootEntryRequirement : BaseLootEntryRequirement
{
	// Token: 0x06003372 RID: 13170 RVA: 0x0014DE78 File Offset: 0x0014C078
	public override void Init(XElement e)
	{
		base.Init(e);
		string text = "";
		if (e.ParseAttribute("operation", ref text))
		{
			this.operation = Enum.Parse<BaseOperationLootEntryRequirement.OperationTypes>(text);
		}
	}

	// Token: 0x06003373 RID: 13171 RVA: 0x0014DEB4 File Offset: 0x0014C0B4
	public override bool CheckRequirement(EntityPlayer player)
	{
		float num = this.LeftSide(player);
		float num2 = this.RightSide(player);
		switch (this.operation)
		{
		case BaseOperationLootEntryRequirement.OperationTypes.Equals:
		case BaseOperationLootEntryRequirement.OperationTypes.EQ:
		case BaseOperationLootEntryRequirement.OperationTypes.E:
			return num == num2;
		case BaseOperationLootEntryRequirement.OperationTypes.NotEquals:
		case BaseOperationLootEntryRequirement.OperationTypes.NEQ:
		case BaseOperationLootEntryRequirement.OperationTypes.NE:
			return num != num2;
		case BaseOperationLootEntryRequirement.OperationTypes.Less:
		case BaseOperationLootEntryRequirement.OperationTypes.LessThan:
		case BaseOperationLootEntryRequirement.OperationTypes.LT:
			return num < num2;
		case BaseOperationLootEntryRequirement.OperationTypes.Greater:
		case BaseOperationLootEntryRequirement.OperationTypes.GreaterThan:
		case BaseOperationLootEntryRequirement.OperationTypes.GT:
			return num > num2;
		case BaseOperationLootEntryRequirement.OperationTypes.LessOrEqual:
		case BaseOperationLootEntryRequirement.OperationTypes.LessThanOrEqualTo:
		case BaseOperationLootEntryRequirement.OperationTypes.LTE:
			return num <= num2;
		case BaseOperationLootEntryRequirement.OperationTypes.GreaterOrEqual:
		case BaseOperationLootEntryRequirement.OperationTypes.GreaterThanOrEqualTo:
		case BaseOperationLootEntryRequirement.OperationTypes.GTE:
			return num >= num2;
		default:
			return true;
		}
	}

	// Token: 0x06003374 RID: 13172 RVA: 0x0003D30A File Offset: 0x0003B50A
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual float LeftSide(EntityPlayer player)
	{
		return 0f;
	}

	// Token: 0x06003375 RID: 13173 RVA: 0x0003D30A File Offset: 0x0003B50A
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual float RightSide(EntityPlayer player)
	{
		return 0f;
	}

	// Token: 0x040028DF RID: 10463
	[PublicizedFrom(EAccessModifier.Protected)]
	public BaseOperationLootEntryRequirement.OperationTypes operation = BaseOperationLootEntryRequirement.OperationTypes.Equals;

	// Token: 0x040028E0 RID: 10464
	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropOperation = "operation";

	// Token: 0x0200062C RID: 1580
	[PublicizedFrom(EAccessModifier.Protected)]
	public enum OperationTypes
	{
		// Token: 0x040028E2 RID: 10466
		None,
		// Token: 0x040028E3 RID: 10467
		Equals,
		// Token: 0x040028E4 RID: 10468
		EQ,
		// Token: 0x040028E5 RID: 10469
		E,
		// Token: 0x040028E6 RID: 10470
		NotEquals,
		// Token: 0x040028E7 RID: 10471
		NEQ,
		// Token: 0x040028E8 RID: 10472
		NE,
		// Token: 0x040028E9 RID: 10473
		Less,
		// Token: 0x040028EA RID: 10474
		LessThan,
		// Token: 0x040028EB RID: 10475
		LT,
		// Token: 0x040028EC RID: 10476
		Greater,
		// Token: 0x040028ED RID: 10477
		GreaterThan,
		// Token: 0x040028EE RID: 10478
		GT,
		// Token: 0x040028EF RID: 10479
		LessOrEqual,
		// Token: 0x040028F0 RID: 10480
		LessThanOrEqualTo,
		// Token: 0x040028F1 RID: 10481
		LTE,
		// Token: 0x040028F2 RID: 10482
		GreaterOrEqual,
		// Token: 0x040028F3 RID: 10483
		GreaterThanOrEqualTo,
		// Token: 0x040028F4 RID: 10484
		GTE
	}
}
