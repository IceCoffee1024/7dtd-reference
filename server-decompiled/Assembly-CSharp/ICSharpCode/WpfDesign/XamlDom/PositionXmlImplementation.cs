using System;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom
{
	// Token: 0x02001667 RID: 5735
	public class PositionXmlImplementation : XmlImplementation
	{
		// Token: 0x0600B399 RID: 45977 RVA: 0x004309C5 File Offset: 0x0042EBC5
		public override XmlDocument CreateDocument()
		{
			return new PositionXmlDocument();
		}
	}
}
