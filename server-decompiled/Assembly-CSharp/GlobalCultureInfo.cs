using System;
using System.Globalization;
using System.Threading;

// Token: 0x0200144B RID: 5195
public class GlobalCultureInfo
{
	// Token: 0x0600A2B2 RID: 41650 RVA: 0x003D21D9 File Offset: 0x003D03D9
	public static bool SetDefaultCulture(CultureInfo _culture)
	{
		Thread.CurrentThread.CurrentCulture = _culture;
		CultureInfo.DefaultThreadCurrentCulture = _culture;
		return true;
	}
}
