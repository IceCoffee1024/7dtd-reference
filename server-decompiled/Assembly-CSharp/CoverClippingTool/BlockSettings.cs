using System;
using UnityEngine;

namespace CoverClippingTool
{
	// Token: 0x020016B2 RID: 5810
	[Serializable]
	public class BlockSettings
	{
		// Token: 0x0600B58E RID: 46478 RVA: 0x0043F6BE File Offset: 0x0043D8BE
		public BlockSettings()
		{
			this.ResetToDefault();
		}

		// Token: 0x0600B58F RID: 46479 RVA: 0x0043F6CC File Offset: 0x0043D8CC
		public void ResetToDefault()
		{
			this.shapeModel = null;
			this.savedShapeInfo = null;
		}

		// Token: 0x04008810 RID: 34832
		public GameObject shapeModel;

		// Token: 0x04008811 RID: 34833
		public BlockShapeInfo savedShapeInfo;
	}
}
