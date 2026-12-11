using System;
using System.Collections.Generic;

namespace CoverClippingTool
{
	// Token: 0x020016AE RID: 5806
	public class ShapeData
	{
		// Token: 0x0600B581 RID: 46465 RVA: 0x0043EB70 File Offset: 0x0043CD70
		public ShapeData(string name)
		{
			this.Name = name;
		}

		// Token: 0x0600B582 RID: 46466 RVA: 0x0043EBA0 File Offset: 0x0043CDA0
		public ShapeData Clone(string name)
		{
			ShapeData shapeData = new ShapeData(name);
			foreach (KeyValuePair<string, PropertyValue> keyValuePair in this.Properties)
			{
				shapeData.Properties[keyValuePair.Key] = keyValuePair.Value.Clone();
			}
			foreach (KeyValuePair<string, ArrayValue> keyValuePair2 in this.Arrays)
			{
				shapeData.Arrays[keyValuePair2.Key] = keyValuePair2.Value.Clone();
			}
			return shapeData;
		}

		// Token: 0x040087F2 RID: 34802
		public readonly string Name;

		// Token: 0x040087F3 RID: 34803
		public ShapeData Extends;

		// Token: 0x040087F4 RID: 34804
		public Dictionary<string, PropertyValue> Properties = new Dictionary<string, PropertyValue>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x040087F5 RID: 34805
		public Dictionary<string, ArrayValue> Arrays = new Dictionary<string, ArrayValue>(StringComparer.OrdinalIgnoreCase);
	}
}
