using System;
using System.Globalization;

// Token: 0x0200127A RID: 4730
public static class ILaunchPrefExtensions
{
	// Token: 0x06009627 RID: 38439 RVA: 0x0038CB81 File Offset: 0x0038AD81
	[PublicizedFrom(EAccessModifier.Private)]
	public static string CreateCommandLineArgument(ILaunchPref pref, string value)
	{
		return "-" + pref.Name + "=" + value;
	}

	// Token: 0x06009628 RID: 38440 RVA: 0x0038CB99 File Offset: 0x0038AD99
	public static string ToCommandLine(this ILaunchPref<string> pref, string value)
	{
		return ILaunchPrefExtensions.CreateCommandLineArgument(pref, value);
	}

	// Token: 0x06009629 RID: 38441 RVA: 0x0038CBA2 File Offset: 0x0038ADA2
	public static string ToCommandLine(this ILaunchPref<long> pref, long value)
	{
		return ILaunchPrefExtensions.CreateCommandLineArgument(pref, value.ToString(CultureInfo.InvariantCulture));
	}

	// Token: 0x0600962A RID: 38442 RVA: 0x0038CBB6 File Offset: 0x0038ADB6
	public static string ToCommandLine(this ILaunchPref<bool> pref, bool value)
	{
		return ILaunchPrefExtensions.CreateCommandLineArgument(pref, value.ToString(CultureInfo.InvariantCulture));
	}
}
