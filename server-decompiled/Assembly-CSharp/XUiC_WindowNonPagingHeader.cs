using System;
using UnityEngine.Scripting;

// Token: 0x020010DA RID: 4314
[Preserve]
public class XUiC_WindowNonPagingHeader : XUiController
{
	// Token: 0x06008936 RID: 35126 RVA: 0x00349478 File Offset: 0x00347678
	public override void Init()
	{
		base.Init();
		XUiController childById = base.GetChildById("lblWindowName");
		if (childById != null)
		{
			this.lblWindowName = (XUiV_Label)childById.ViewComponent;
		}
	}

	// Token: 0x06008937 RID: 35127 RVA: 0x003494AB File Offset: 0x003476AB
	public void SetHeader(string name)
	{
		if (this.lblWindowName != null)
		{
			this.lblWindowName.Text = name;
		}
	}

	// Token: 0x06008938 RID: 35128 RVA: 0x003494C1 File Offset: 0x003476C1
	public override void OnOpen()
	{
		base.OnOpen();
		XUiC_FocusedBlockHealth.SetData(this.xui.playerUI, null, 0f);
		this.xui.DragAndDropWindow.InMenu = true;
	}

	// Token: 0x06008939 RID: 35129 RVA: 0x003494F0 File Offset: 0x003476F0
	public override void OnClose()
	{
		base.OnClose();
		this.xui.DragAndDropWindow.InMenu = false;
		if (this.xui.CurrentSelectedEntry != null)
		{
			this.xui.CurrentSelectedEntry.IsSelected = false;
		}
	}

	// Token: 0x04006642 RID: 26178
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Label lblWindowName;
}
