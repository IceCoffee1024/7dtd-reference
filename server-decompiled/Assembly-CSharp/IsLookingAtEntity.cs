using System;
using System.Xml.Linq;

// Token: 0x0200069D RID: 1693
public class IsLookingAtEntity : IsLookingAtBlock
{
	// Token: 0x060035B8 RID: 13752 RVA: 0x00162658 File Offset: 0x00160858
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

	// Token: 0x04002B6E RID: 11118
	[PublicizedFrom(EAccessModifier.Private)]
	public new FastTags<TagGroup.Global> tagsToCompare;

	// Token: 0x04002B6F RID: 11119
	[PublicizedFrom(EAccessModifier.Private)]
	public new bool hasAllTags;
}
