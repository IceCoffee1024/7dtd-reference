using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x0200183A RID: 6202
	[Serializable]
	public class ExtensionActionResponse
	{
		// Token: 0x04008F9D RID: 36765
		public List<ExtensionAction> standardActions;

		// Token: 0x04008F9E RID: 36766
		public List<ExtensionBitAction> bitActions;
	}
}
