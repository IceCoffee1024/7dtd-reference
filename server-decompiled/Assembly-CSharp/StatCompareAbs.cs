using System;
using System.Collections.Generic;
using System.Xml.Linq;

// Token: 0x02000675 RID: 1653
public abstract class StatCompareAbs : TargetedCompareRequirementBase
{
	// Token: 0x17000580 RID: 1408
	// (get) Token: 0x06003548 RID: 13640 RVA: 0x00160C34 File Offset: 0x0015EE34
	public EntityStats Stats
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			StatCompareAbs.StatSample statSample = this.sample;
			if (statSample == StatCompareAbs.StatSample.Current)
			{
				return this.target.Stats;
			}
			if (statSample != StatCompareAbs.StatSample.StartOfFrame)
			{
				return this.target.Stats;
			}
			return this.target.StartOfFrameStats;
		}
	}

	// Token: 0x06003549 RID: 13641 RVA: 0x00160C74 File Offset: 0x0015EE74
	public override bool IsValid(MinEventParams _params)
	{
		return base.IsValid(_params) && this.Compare(_params);
	}

	// Token: 0x0600354A RID: 13642
	public abstract bool Compare(MinEventParams _params);

	// Token: 0x0600354B RID: 13643 RVA: 0x00160C88 File Offset: 0x0015EE88
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("stat '{1}' {0} {2} {3}", new object[]
		{
			this.invert ? "NOT" : "",
			this.stat.ToStringCached<StatCompareAbs.StatTypes>(),
			this.operation.ToStringCached<RequirementBase.OperationTypes>(),
			this.value.ToCultureInvariantString()
		}));
	}

	// Token: 0x0600354C RID: 13644 RVA: 0x00160CF0 File Offset: 0x0015EEF0
	public override bool ParseXAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXAttribute(_attribute);
		if (!flag)
		{
			string localName = _attribute.Name.LocalName;
			if (localName == "stat")
			{
				this.stat = EnumUtils.Parse<StatCompareAbs.StatTypes>(_attribute.Value, true);
				return true;
			}
			if (localName == "sample")
			{
				this.sample = EnumUtils.Parse<StatCompareAbs.StatSample>(_attribute.Value, true);
				return true;
			}
		}
		return flag;
	}

	// Token: 0x0600354D RID: 13645 RVA: 0x0016090F File Offset: 0x0015EB0F
	[PublicizedFrom(EAccessModifier.Protected)]
	public StatCompareAbs()
	{
	}

	// Token: 0x04002B49 RID: 11081
	[PublicizedFrom(EAccessModifier.Protected)]
	public StatCompareAbs.StatTypes stat;

	// Token: 0x04002B4A RID: 11082
	[PublicizedFrom(EAccessModifier.Protected)]
	public StatCompareAbs.StatSample sample;

	// Token: 0x02000676 RID: 1654
	[PublicizedFrom(EAccessModifier.Protected)]
	public enum StatTypes
	{
		// Token: 0x04002B4C RID: 11084
		None,
		// Token: 0x04002B4D RID: 11085
		Health,
		// Token: 0x04002B4E RID: 11086
		Stamina,
		// Token: 0x04002B4F RID: 11087
		Food,
		// Token: 0x04002B50 RID: 11088
		Water,
		// Token: 0x04002B51 RID: 11089
		Armor
	}

	// Token: 0x02000677 RID: 1655
	[PublicizedFrom(EAccessModifier.Protected)]
	public enum StatSample
	{
		// Token: 0x04002B53 RID: 11091
		Current,
		// Token: 0x04002B54 RID: 11092
		StartOfFrame
	}
}
