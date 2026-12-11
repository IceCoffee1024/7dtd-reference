using System;
using JetBrains.Annotations;

// Token: 0x02001148 RID: 4424
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false)]
[MeansImplicitUse]
public class XuiXmlAttributeAttribute : Attribute
{
	// Token: 0x06008B8F RID: 35727 RVA: 0x0035448D File Offset: 0x0035268D
	public XuiXmlAttributeAttribute(string _attributeName, bool _override = false)
	{
		this.AttributeName = _attributeName;
		this.Override = _override;
	}

	// Token: 0x0400678E RID: 26510
	public readonly string AttributeName;

	// Token: 0x0400678F RID: 26511
	public readonly bool Override;
}
