using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

namespace XMLData
{
	// Token: 0x0200166E RID: 5742
	[Preserve]
	public class ColorMappingData : IXMLData
	{
		// Token: 0x17001556 RID: 5462
		// (get) Token: 0x0600B3AB RID: 45995 RVA: 0x00430E87 File Offset: 0x0042F087
		public static ColorMappingData Instance
		{
			get
			{
				ColorMappingData colorMappingData;
				if ((colorMappingData = ColorMappingData.instance) == null)
				{
					colorMappingData = (ColorMappingData.instance = new ColorMappingData());
				}
				return colorMappingData;
			}
		}

		// Token: 0x0600B3AC RID: 45996 RVA: 0x00430E9D File Offset: 0x0042F09D
		[PublicizedFrom(EAccessModifier.Private)]
		public ColorMappingData()
		{
			this.IDFromName = new Dictionary<string, int>();
			this.NameFromID = new Dictionary<int, string>();
			this.ColorFromID = new Dictionary<int, Color>();
		}

		// Token: 0x040086DC RID: 34524
		[PublicizedFrom(EAccessModifier.Private)]
		public static ColorMappingData instance;

		// Token: 0x040086DD RID: 34525
		public Dictionary<string, int> IDFromName;

		// Token: 0x040086DE RID: 34526
		public Dictionary<int, string> NameFromID;

		// Token: 0x040086DF RID: 34527
		public Dictionary<int, Color> ColorFromID;
	}
}
