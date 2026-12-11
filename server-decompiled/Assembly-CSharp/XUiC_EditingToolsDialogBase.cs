using System;
using UnityEngine.Scripting;

// Token: 0x02000E22 RID: 3618
[Preserve]
public abstract class XUiC_EditingToolsDialogBase : XUiController
{
	// Token: 0x06006E39 RID: 28217 RVA: 0x002B0B1A File Offset: 0x002AED1A
	[XuiBindEvent("OnPress", "btnBack")]
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Event_BackOnPress(XUiController _sender, int _mouseButton)
	{
		this.close();
	}

	// Token: 0x06006E3A RID: 28218 RVA: 0x002B0B24 File Offset: 0x002AED24
	public override void OnOpen()
	{
		this.xui.GetChildByType<XUiC_EditingTools>().SetWindow(this.windowGroup.Id);
		base.OnOpen();
		this.windowGroup.isEscClosable = false;
		this.xui.playerUI.windowManager.Close(XUiC_MainMenu.ID);
		this.xui.playerUI.windowManager.Open(XUiC_EditingTools.ID, false);
	}

	// Token: 0x06006E3B RID: 28219 RVA: 0x002B0B93 File Offset: 0x002AED93
	public override void OnClose()
	{
		base.OnClose();
		this.xui.playerUI.windowManager.Close(XUiC_EditingTools.ID);
		this.xui.playerUI.windowManager.Open(XUiC_MainMenu.ID, true);
	}

	// Token: 0x06006E3C RID: 28220 RVA: 0x002B0BD0 File Offset: 0x002AEDD0
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (base.handleDirtyUpdateDefault())
		{
			this.onDirtyUpdate();
		}
		if (XUiUtils.HotkeysAllowedFor(this.viewComponent ?? this.children[0].ViewComponent, false) && this.xui.playerUI.playerInput.PermanentActions.Cancel.WasReleased)
		{
			this.close();
		}
	}

	// Token: 0x06006E3D RID: 28221 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void onDirtyUpdate()
	{
	}

	// Token: 0x06006E3E RID: 28222 RVA: 0x00089A5D File Offset: 0x00087C5D
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void close()
	{
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
	}

	// Token: 0x06006E3F RID: 28223 RVA: 0x00089A49 File Offset: 0x00087C49
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_EditingToolsDialogBase()
	{
	}

	// Token: 0x0400541C RID: 21532
	[XuiBindComponent("btnBack", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnBack;
}
