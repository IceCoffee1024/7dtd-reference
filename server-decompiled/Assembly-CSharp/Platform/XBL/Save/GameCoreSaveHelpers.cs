using System;
using System.Diagnostics;

namespace Platform.XBL.Save
{
	// Token: 0x02001CB4 RID: 7348
	public static class GameCoreSaveHelpers
	{
		// Token: 0x0600D967 RID: 55655 RVA: 0x004DE1D8 File Offset: 0x004DC3D8
		[Conditional("NEVER_DEFINED")]
		public static void TraceLogHR(int hr, string identifier)
		{
			XblHelpers.LogHR(hr, identifier, false);
		}

		// Token: 0x0600D968 RID: 55656 RVA: 0x004DE1D8 File Offset: 0x004DC3D8
		public static void NonTraceLogHR(int hr, string identifier)
		{
			XblHelpers.LogHR(hr, identifier, false);
		}
	}
}
