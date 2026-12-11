using System;

// Token: 0x020014A2 RID: 5282
public static class OptionalParameterExtensions
{
	// Token: 0x0600A543 RID: 42307 RVA: 0x003DC15F File Offset: 0x003DA35F
	public static T OrIfNullThen<T>(this T element, T defaultValue) where T : class
	{
		if (element != null)
		{
			return element;
		}
		return defaultValue;
	}
}
