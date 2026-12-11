using System;
using System.Collections.Generic;

// Token: 0x0200066C RID: 1644
public sealed class RequirementGroup
{
	// Token: 0x06003535 RID: 13621 RVA: 0x001604FE File Offset: 0x0015E6FE
	public RequirementGroup(RequirementGroup.Op _op, List<IRequirement> _reqs, List<RequirementGroup> _groups)
	{
		this.op = _op;
		this.reqs = _reqs;
		this.groups = _groups;
	}

	// Token: 0x06003536 RID: 13622 RVA: 0x0016051C File Offset: 0x0015E71C
	public bool IsValid(MinEventParams _params)
	{
		RequirementGroup.Op op = this.op;
		bool flag;
		if (op != RequirementGroup.Op.And)
		{
			if (op != RequirementGroup.Op.Or)
			{
				flag = this.EvalAnd(_params);
			}
			else
			{
				flag = this.EvalOr(_params);
			}
		}
		else
		{
			flag = this.EvalAnd(_params);
		}
		return flag;
	}

	// Token: 0x06003537 RID: 13623 RVA: 0x00160558 File Offset: 0x0015E758
	public void GetInfoStrings(ref List<string> list)
	{
		if (this.reqs != null)
		{
			for (int i = 0; i < this.reqs.Count; i++)
			{
				string description = this.reqs[i].GetDescription();
				if (string.IsNullOrEmpty(description))
				{
					this.reqs[i].GetInfoStrings(ref list);
				}
				else
				{
					list.Add(description);
				}
			}
		}
		if (this.groups != null)
		{
			for (int j = 0; j < this.groups.Count; j++)
			{
				this.groups[j].GetInfoStrings(ref list);
			}
		}
	}

	// Token: 0x06003538 RID: 13624 RVA: 0x001605EC File Offset: 0x0015E7EC
	[PublicizedFrom(EAccessModifier.Private)]
	public bool EvalAnd(MinEventParams _params)
	{
		if ((this.reqs == null || this.reqs.Count == 0) && (this.groups == null || this.groups.Count == 0))
		{
			return true;
		}
		if (this.reqs != null)
		{
			for (int i = 0; i < this.reqs.Count; i++)
			{
				if (!this.reqs[i].IsValid(_params))
				{
					return false;
				}
			}
		}
		if (this.groups != null)
		{
			for (int j = 0; j < this.groups.Count; j++)
			{
				if (!this.groups[j].IsValid(_params))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06003539 RID: 13625 RVA: 0x00160690 File Offset: 0x0015E890
	[PublicizedFrom(EAccessModifier.Private)]
	public bool EvalOr(MinEventParams _params)
	{
		bool flag = false;
		if (this.reqs != null)
		{
			flag |= this.reqs.Count > 0;
			for (int i = 0; i < this.reqs.Count; i++)
			{
				if (this.reqs[i].IsValid(_params))
				{
					return true;
				}
			}
		}
		if (this.groups != null)
		{
			flag |= this.groups.Count > 0;
			for (int j = 0; j < this.groups.Count; j++)
			{
				if (this.groups[j].IsValid(_params))
				{
					return true;
				}
			}
		}
		return !flag;
	}

	// Token: 0x04002B2D RID: 11053
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly RequirementGroup.Op op;

	// Token: 0x04002B2E RID: 11054
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<IRequirement> reqs;

	// Token: 0x04002B2F RID: 11055
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<RequirementGroup> groups;

	// Token: 0x0200066D RID: 1645
	public enum Op
	{
		// Token: 0x04002B31 RID: 11057
		And,
		// Token: 0x04002B32 RID: 11058
		Or
	}
}
