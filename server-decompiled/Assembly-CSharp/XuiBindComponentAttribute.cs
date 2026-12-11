using System;
using JetBrains.Annotations;

// Token: 0x02001144 RID: 4420
[AttributeUsage(AttributeTargets.Field)]
[MeansImplicitUse]
public class XuiBindComponentAttribute : Attribute
{
	// Token: 0x06008B88 RID: 35720 RVA: 0x003543EF File Offset: 0x003525EF
	public XuiBindComponentAttribute(bool _required = true)
	{
		this.Required = _required;
	}

	// Token: 0x06008B89 RID: 35721 RVA: 0x003543FE File Offset: 0x003525FE
	public XuiBindComponentAttribute(string _xmlElementName, bool _required = true)
	{
		this.XmlElementName = _xmlElementName;
		this.Required = _required;
	}

	// Token: 0x04006788 RID: 26504
	public readonly string XmlElementName;

	// Token: 0x04006789 RID: 26505
	public readonly bool Required;
}
