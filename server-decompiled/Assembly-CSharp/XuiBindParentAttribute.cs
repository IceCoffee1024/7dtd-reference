using System;
using JetBrains.Annotations;

// Token: 0x02001145 RID: 4421
[AttributeUsage(AttributeTargets.Field)]
[MeansImplicitUse]
public class XuiBindParentAttribute : Attribute
{
	// Token: 0x06008B8A RID: 35722 RVA: 0x00354414 File Offset: 0x00352614
	public XuiBindParentAttribute(bool _required = true)
	{
		this.Required = _required;
	}

	// Token: 0x0400678A RID: 26506
	public readonly bool Required;
}
