using System;
using UnityEngine.Scripting;

namespace RaycastPathing
{
	// Token: 0x0200193E RID: 6462
	[Preserve]
	public class FloodFillNodeScore
	{
		// Token: 0x1700193C RID: 6460
		// (get) Token: 0x0600C6D7 RID: 50903 RVA: 0x0048FBF0 File Offset: 0x0048DDF0
		public float F
		{
			get
			{
				return this.G + this.H;
			}
		}

		// Token: 0x04009656 RID: 38486
		public float G;

		// Token: 0x04009657 RID: 38487
		public float H;
	}
}
