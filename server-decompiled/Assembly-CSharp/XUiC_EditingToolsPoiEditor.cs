using System;
using UnityEngine.Scripting;

// Token: 0x02000E23 RID: 3619
[Preserve]
public class XUiC_EditingToolsPoiEditor : XUiC_EditingToolsDialogBase
{
	// Token: 0x06006E40 RID: 28224 RVA: 0x002B0C3C File Offset: 0x002AEE3C
	[XuiBindEvent("OnPress", "btnStart")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnStart_OnPressed(XUiController _sender, int _mouseButton)
	{
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		GameUtils.StartSinglePrefabEditingWithMessage(null);
	}

	// Token: 0x06006E41 RID: 28225 RVA: 0x002B0C60 File Offset: 0x002AEE60
	public override void Init()
	{
		base.Init();
		XUiC_EditingToolsPoiEditor.ID = this.windowGroup.Id;
	}

	// Token: 0x06006E42 RID: 28226 RVA: 0x002B0C78 File Offset: 0x002AEE78
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (XUiUtils.HotkeysAllowedFor(this.viewComponent ?? this.children[0].ViewComponent, false) && this.xui.playerUI.playerInput.GUIActions.Apply.WasReleased)
		{
			this.BtnStart_OnPressed(null, 0);
		}
	}

	// Token: 0x0400541D RID: 21533
	public static string ID = "";

	// Token: 0x0400541E RID: 21534
	[XuiBindComponent("btnStart", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnStart;
}
