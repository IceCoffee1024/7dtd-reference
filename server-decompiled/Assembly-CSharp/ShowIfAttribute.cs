using System;
using UnityEngine;

// Token: 0x02000571 RID: 1393
[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
public class ShowIfAttribute : PropertyAttribute
{
	// Token: 0x06002CF7 RID: 11511 RVA: 0x001201C5 File Offset: 0x0011E3C5
	public ShowIfAttribute(string conditionField, object compareValue)
	{
		this.ConditionField = conditionField;
		this.CompareValue = compareValue;
	}

	// Token: 0x04002363 RID: 9059
	public readonly string ConditionField;

	// Token: 0x04002364 RID: 9060
	public readonly object CompareValue;
}
