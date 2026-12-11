using System;
using System.Reflection;
using UniLinq;

// Token: 0x0200142F RID: 5167
public static class EnumExtensions
{
	// Token: 0x0600A1B7 RID: 41399 RVA: 0x003CE194 File Offset: 0x003CC394
	public static string GetDocumentation(this Enum enumValue)
	{
		MemberInfo memberInfo = enumValue.GetType().GetMember(enumValue.ToString()).FirstOrDefault<MemberInfo>();
		string text;
		if (memberInfo == null)
		{
			text = null;
		}
		else
		{
			Documentation customAttribute = memberInfo.GetCustomAttribute<Documentation>();
			text = ((customAttribute != null) ? customAttribute.Text : null);
		}
		return text ?? enumValue.ToString();
	}
}
