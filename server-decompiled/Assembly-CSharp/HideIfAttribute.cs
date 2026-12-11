using System;
using UnityEngine;

// Token: 0x0200056F RID: 1391
[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
public class HideIfAttribute : PropertyAttribute
{
	// Token: 0x06002CF5 RID: 11509 RVA: 0x001201A7 File Offset: 0x0011E3A7
	public HideIfAttribute(string conditionField, object compareValue)
	{
		this.ConditionField = conditionField;
		this.CompareValue = compareValue;
	}

	// Token: 0x04002361 RID: 9057
	public readonly string ConditionField;

	// Token: 0x04002362 RID: 9058
	public readonly object CompareValue;
}
