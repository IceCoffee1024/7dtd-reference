using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace CoverClippingTool
{
	// Token: 0x020016AF RID: 5807
	public class ShapeDataSet
	{
		// Token: 0x0600B583 RID: 46467 RVA: 0x0043EC70 File Offset: 0x0043CE70
		public ShapeDataSet(DataSource source)
		{
			this.Source = source;
		}

		// Token: 0x040087F6 RID: 34806
		public readonly DataSource Source;

		// Token: 0x040087F7 RID: 34807
		public readonly Dictionary<string, XElement> Data = new Dictionary<string, XElement>(StringComparer.OrdinalIgnoreCase);
	}
}
