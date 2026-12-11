using System;
using System.Collections.Generic;
using System.Xml.Linq;
using MusicUtils.Enums;

namespace DynamicMusic
{
	// Token: 0x02001ADD RID: 6877
	public interface IConfiguration
	{
		// Token: 0x17001A1A RID: 6682
		// (get) Token: 0x0600CFB8 RID: 53176
		IList<SectionType> Sections { get; }

		// Token: 0x0600CFB9 RID: 53177
		int CountFor(LayerType _layer);

		// Token: 0x0600CFBA RID: 53178
		void ParseFromXml(XElement _xmlNode);
	}
}
