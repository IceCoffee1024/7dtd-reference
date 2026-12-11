using System;

namespace SharpEXR.AttributeTypes
{
	// Token: 0x02001743 RID: 5955
	public struct TimeCode
	{
		// Token: 0x0600B9BE RID: 47550 RVA: 0x0044916B File Offset: 0x0044736B
		public TimeCode(uint timeAndFlags, uint userData)
		{
			this.TimeAndFlags = timeAndFlags;
			this.UserData = userData;
		}

		// Token: 0x04008ABD RID: 35517
		public readonly uint TimeAndFlags;

		// Token: 0x04008ABE RID: 35518
		public readonly uint UserData;
	}
}
