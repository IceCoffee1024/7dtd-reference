using System;
using System.Xml.Linq;

namespace CoverClippingTool
{
	// Token: 0x020016AC RID: 5804
	public struct PropertyValue
	{
		// Token: 0x0600B57D RID: 46461 RVA: 0x0043EA73 File Offset: 0x0043CC73
		public PropertyValue(XElement element, string value)
		{
			this.Element = element;
			this.Value = value;
		}

		// Token: 0x0600B57E RID: 46462 RVA: 0x0043EA83 File Offset: 0x0043CC83
		public PropertyValue Clone()
		{
			return new PropertyValue(this.Element, this.Value);
		}

		// Token: 0x040087EE RID: 34798
		public readonly string Value;

		// Token: 0x040087EF RID: 34799
		public readonly XElement Element;
	}
}
