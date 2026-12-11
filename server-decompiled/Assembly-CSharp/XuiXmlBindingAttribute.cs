using System;
using JetBrains.Annotations;

// Token: 0x0200114B RID: 4427
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false)]
[MeansImplicitUse]
public class XuiXmlBindingAttribute : Attribute
{
	// Token: 0x06008B92 RID: 35730 RVA: 0x003544A3 File Offset: 0x003526A3
	public XuiXmlBindingAttribute(string _bindingName)
	{
		this.BindingName = _bindingName;
	}

	// Token: 0x04006790 RID: 26512
	public readonly string BindingName;
}
