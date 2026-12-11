using System;

namespace UnityEngine.Networking
{
	// Token: 0x02001958 RID: 6488
	public enum NetworkError
	{
		// Token: 0x040096AD RID: 38573
		Ok,
		// Token: 0x040096AE RID: 38574
		WrongHost,
		// Token: 0x040096AF RID: 38575
		WrongConnection,
		// Token: 0x040096B0 RID: 38576
		WrongChannel,
		// Token: 0x040096B1 RID: 38577
		NoResources,
		// Token: 0x040096B2 RID: 38578
		BadMessage,
		// Token: 0x040096B3 RID: 38579
		Timeout,
		// Token: 0x040096B4 RID: 38580
		MessageToLong,
		// Token: 0x040096B5 RID: 38581
		WrongOperation,
		// Token: 0x040096B6 RID: 38582
		VersionMismatch,
		// Token: 0x040096B7 RID: 38583
		CRCMismatch,
		// Token: 0x040096B8 RID: 38584
		DNSFailure,
		// Token: 0x040096B9 RID: 38585
		UsageError
	}
}
