using System;
using UnityEngine.Scripting;

// Token: 0x02000F02 RID: 3842
[Preserve]
public class XUiC_CharacterSheetWindowGroup : XUiController
{
	// Token: 0x0600780C RID: 30732 RVA: 0x002D74A1 File Offset: 0x002D56A1
	public override void Init()
	{
		base.Init();
		this.buffList = base.GetChildByType<XUiC_ActiveBuffList>();
	}

	// Token: 0x0600780D RID: 30733 RVA: 0x002D74B8 File Offset: 0x002D56B8
	public override void OnOpen()
	{
		base.OnOpen();
		if (this.buffList != null)
		{
			this.buffList.setFirstEntry = true;
		}
		this.xui.playerUI.windowManager.Open("windowpaging", false);
		XUiC_WindowSelector childByType = this.xui.FindWindowGroupByName("windowpaging").GetChildByType<XUiC_WindowSelector>();
		if (childByType != null)
		{
			childByType.SetSelected("character");
		}
		if (this.xui.PlayerEquipment != null)
		{
			this.xui.PlayerEquipment.IsOpen = true;
		}
	}

	// Token: 0x0600780E RID: 30734 RVA: 0x002D753C File Offset: 0x002D573C
	public override void OnClose()
	{
		base.OnClose();
		this.xui.playerUI.windowManager.Close("windowpaging");
		if (this.xui.PlayerEquipment != null)
		{
			this.xui.PlayerEquipment.IsOpen = false;
		}
	}

	// Token: 0x040058FA RID: 22778
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ActiveBuffList buffList;
}
