using System;
using System.Xml.Linq;

// Token: 0x0200069C RID: 1692
public class IsLookingAtBlock : RequirementBase
{
	// Token: 0x060035B4 RID: 13748 RVA: 0x001625DE File Offset: 0x001607DE
	public override bool IsValid(MinEventParams _params)
	{
		return base.IsValid(_params);
	}

	// Token: 0x060035B5 RID: 13749 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void raycast()
	{
	}

	// Token: 0x060035B6 RID: 13750 RVA: 0x001625EC File Offset: 0x001607EC
	public override bool ParseXAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXAttribute(_attribute);
		if (!flag)
		{
			string localName = _attribute.Name.LocalName;
			if (localName == "tags")
			{
				this.tagsToCompare = FastTags<TagGroup.Global>.Parse(_attribute.Value);
				return true;
			}
			if (localName == "has_all_tags")
			{
				this.hasAllTags = StringParsers.ParseBool(_attribute.Value, 0, -1, true);
				return true;
			}
		}
		return flag;
	}

	// Token: 0x04002B6C RID: 11116
	[PublicizedFrom(EAccessModifier.Private)]
	public FastTags<TagGroup.Global> tagsToCompare;

	// Token: 0x04002B6D RID: 11117
	[PublicizedFrom(EAccessModifier.Private)]
	public bool hasAllTags;
}
