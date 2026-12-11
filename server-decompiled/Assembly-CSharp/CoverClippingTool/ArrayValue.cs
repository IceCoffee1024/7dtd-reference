using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace CoverClippingTool
{
	// Token: 0x020016AD RID: 5805
	public class ArrayValue
	{
		// Token: 0x0600B57F RID: 46463 RVA: 0x0043EA96 File Offset: 0x0043CC96
		public ArrayValue(XElement element, List<Dictionary<string, PropertyValue>> items)
		{
			this.Element = element;
			this.Items = items;
		}

		// Token: 0x0600B580 RID: 46464 RVA: 0x0043EAAC File Offset: 0x0043CCAC
		public ArrayValue Clone()
		{
			ArrayValue arrayValue = new ArrayValue(this.Element, new List<Dictionary<string, PropertyValue>>());
			foreach (Dictionary<string, PropertyValue> dictionary in this.Items)
			{
				Dictionary<string, PropertyValue> dictionary2 = new Dictionary<string, PropertyValue>();
				foreach (KeyValuePair<string, PropertyValue> keyValuePair in dictionary)
				{
					dictionary2[keyValuePair.Key] = keyValuePair.Value.Clone();
				}
				arrayValue.Items.Add(dictionary2);
			}
			return arrayValue;
		}

		// Token: 0x040087F0 RID: 34800
		public readonly List<Dictionary<string, PropertyValue>> Items;

		// Token: 0x040087F1 RID: 34801
		public readonly XElement Element;
	}
}
