using System;

// Token: 0x0200114D RID: 4429
public interface IXUiElement
{
	// Token: 0x17001054 RID: 4180
	// (get) Token: 0x06008B98 RID: 35736
	XUiController Controller { get; }

	// Token: 0x06008B99 RID: 35737
	string GetXuiHierarchy();
}
