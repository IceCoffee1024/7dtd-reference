using System;
using UnityEngine.Scripting;

// Token: 0x02000F39 RID: 3897
[Preserve]
public class XUiC_Creative2WindowGroup : XUiController
{
	// Token: 0x060079A5 RID: 31141 RVA: 0x002E1FF8 File Offset: 0x002E01F8
	public override void OnOpen()
	{
		base.OnOpen();
		this.xui.playerUI.windowManager.Open("windowpaging", false);
		XUiC_WindowSelector childByType = this.xui.FindWindowGroupByName("windowpaging").GetChildByType<XUiC_WindowSelector>();
		if (childByType == null)
		{
			return;
		}
		childByType.SetSelected("creative2");
	}

	// Token: 0x060079A6 RID: 31142 RVA: 0x002E008C File Offset: 0x002DE28C
	public override void OnClose()
	{
		base.OnClose();
		this.xui.playerUI.windowManager.Close("windowpaging");
	}
}
