using System;
using System.Collections.Generic;

namespace GearVariants
{
	// Token: 0x02001755 RID: 5973
	[Serializable]
	public class GearFitEntry
	{
		// Token: 0x04008AEE RID: 35566
		public string wornKey = "";

		// Token: 0x04008AEF RID: 35567
		public string wornGuid = "";

		// Token: 0x04008AF0 RID: 35568
		public List<BodyFit> fits = new List<BodyFit>();
	}
}
