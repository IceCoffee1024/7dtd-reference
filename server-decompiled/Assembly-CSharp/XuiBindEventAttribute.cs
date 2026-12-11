using System;
using JetBrains.Annotations;

// Token: 0x02001146 RID: 4422
[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = true)]
[MeansImplicitUse]
public class XuiBindEventAttribute : Attribute
{
	// Token: 0x06008B8B RID: 35723 RVA: 0x00354423 File Offset: 0x00352623
	public XuiBindEventAttribute(string _targetEvent, string _componentFieldName = null)
	{
		this.ComponentFieldName = _componentFieldName;
		this.TargetEvent = _targetEvent;
	}

	// Token: 0x0400678B RID: 26507
	public readonly string ComponentFieldName;

	// Token: 0x0400678C RID: 26508
	public readonly string TargetEvent;
}
