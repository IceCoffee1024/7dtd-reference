using System;
using System.Xml.Linq;

// Token: 0x02000713 RID: 1811
public interface IMinEventAction
{
	// Token: 0x06003758 RID: 14168
	bool CanExecute(MinEventTypes _eventType, MinEventParams _params);

	// Token: 0x06003759 RID: 14169
	void Execute(MinEventParams _params);

	// Token: 0x0600375A RID: 14170
	bool ParseXmlAttribute(XAttribute _attribute);

	// Token: 0x0600375B RID: 14171
	void ParseXMLPostProcess();
}
