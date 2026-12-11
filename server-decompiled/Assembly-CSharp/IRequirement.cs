using System;
using System.Collections.Generic;
using System.Xml.Linq;

// Token: 0x02000669 RID: 1641
public interface IRequirement
{
	// Token: 0x06003524 RID: 13604
	bool IsValid(MinEventParams _params);

	// Token: 0x06003525 RID: 13605
	bool ParseXAttribute(XAttribute _attribute);

	// Token: 0x06003526 RID: 13606
	void GetInfoStrings(ref List<string> list);

	// Token: 0x06003527 RID: 13607
	string GetInfoString();

	// Token: 0x06003528 RID: 13608
	string GetDescription();

	// Token: 0x06003529 RID: 13609
	void SetDescription(string desc);
}
