using System;
using System.Diagnostics;

// Token: 0x02000BB8 RID: 3000
public static class RegionFileLog
{
	// Token: 0x06005A22 RID: 23074 RVA: 0x0022A7E7 File Offset: 0x002289E7
	[Conditional("DEBUG_REGIONLOG")]
	public static void Region(string _format = "", params object[] _args)
	{
		_format = string.Format("{0} Region {1}", GameManager.frameCount, _format);
		Log.Warning(_format, _args);
	}
}
