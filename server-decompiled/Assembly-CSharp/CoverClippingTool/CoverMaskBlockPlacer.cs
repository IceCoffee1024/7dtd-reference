using System;
using UnityEngine;

namespace CoverClippingTool
{
	// Token: 0x020016AB RID: 5803
	public class CoverMaskBlockPlacer : MonoBehaviour
	{
		// Token: 0x0600B57A RID: 46458 RVA: 0x0043EA0A File Offset: 0x0043CC0A
		public void UpdateSelectedMultiBlock(string value)
		{
			this.editMultiBlock = !value.Equals("All", StringComparison.OrdinalIgnoreCase);
			this.selectedMultiBlock = (this.editMultiBlock ? StringParsers.ParseVector3i(value, 0, -1, false) : Vector3i.zero);
		}

		// Token: 0x040087E7 RID: 34791
		public static readonly string PropCoverMask = "CoverMask";

		// Token: 0x040087E8 RID: 34792
		public static readonly string PropCoverMaskMulti = "CoverMaskMulti";

		// Token: 0x040087E9 RID: 34793
		public static readonly string PropCoverOffset = "CoverOffset";

		// Token: 0x040087EA RID: 34794
		[SerializeField]
		public SelectedBlockInfo selectedModel = new SelectedBlockInfo(0);

		// Token: 0x040087EB RID: 34795
		[SerializeField]
		public Vector3i selectedMultiBlock;

		// Token: 0x040087EC RID: 34796
		[SerializeField]
		public bool editMultiBlock;

		// Token: 0x040087ED RID: 34797
		[SerializeField]
		public string searchFilter;
	}
}
