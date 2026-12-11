using System;
using UnityEngine.Scripting;

// Token: 0x02000E4A RID: 3658
[Preserve]
public abstract class XUiC_PlayGameDialogBase : XUiController
{
	// Token: 0x06006FE5 RID: 28645 RVA: 0x002B71ED File Offset: 0x002B53ED
	[XuiBindEvent("OnPress", "btnBack")]
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Event_BackOnPress(XUiController _sender, int _mouseButton)
	{
		this.close();
	}

	// Token: 0x06006FE6 RID: 28646 RVA: 0x002B71F8 File Offset: 0x002B53F8
	public override void OnOpen()
	{
		this.xui.GetChildByType<XUiC_PlayGameMenu>().SetWindow(this.windowGroup.Id);
		base.OnOpen();
		this.windowGroup.isEscClosable = false;
		this.xui.playerUI.windowManager.Close(XUiC_MainMenu.ID);
		this.xui.playerUI.windowManager.Open(XUiC_PlayGameMenu.ID, false);
	}

	// Token: 0x06006FE7 RID: 28647 RVA: 0x002B7267 File Offset: 0x002B5467
	public override void OnClose()
	{
		base.OnClose();
		this.xui.playerUI.windowManager.Close(XUiC_PlayGameMenu.ID);
		this.xui.playerUI.windowManager.Open(XUiC_MainMenu.ID, true);
	}

	// Token: 0x06006FE8 RID: 28648 RVA: 0x002B72A4 File Offset: 0x002B54A4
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

	// Token: 0x06006FE9 RID: 28649 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void onDirtyUpdate()
	{
	}

	// Token: 0x06006FEA RID: 28650 RVA: 0x00089A5D File Offset: 0x00087C5D
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void close()
	{
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
	}

	// Token: 0x06006FEB RID: 28651 RVA: 0x00089A49 File Offset: 0x00087C49
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_PlayGameDialogBase()
	{
	}

	// Token: 0x040054EF RID: 21743
	[XuiBindComponent("btnBack", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnBack;
}
