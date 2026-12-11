using System;
using UnityEngine.Scripting;

// Token: 0x02000E21 RID: 3617
[Preserve]
public class XUiC_EditingTools : XUiController
{
	// Token: 0x06006E33 RID: 28211 RVA: 0x002B0A5C File Offset: 0x002AEC5C
	[XuiBindEvent("WindowSelected", "parentSelector")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void onWindowSelected(XUiC_WindowSelector _sender, string _windowId)
	{
		GUIWindowManager windowManager = this.xui.playerUI.windowManager;
		if (!(_windowId == "rwgPreviewer"))
		{
			if (_windowId == "poiEditor")
			{
				windowManager.Open(XUiC_EditingToolsPoiEditor.ID, true);
				return;
			}
			if (!(_windowId == "worldEditor"))
			{
				return;
			}
			windowManager.Open(XUiC_WorldEditor.ID, true);
		}
		else if (!XUiC_WorldGenerationWindow.IsWindowOpen(this.xui))
		{
			XUiC_WorldGenerationWindow.Open(this.xui, XUiC_MainMenu.ID);
			return;
		}
	}

	// Token: 0x06006E34 RID: 28212 RVA: 0x002B0AD9 File Offset: 0x002AECD9
	public override void Init()
	{
		base.Init();
		XUiC_EditingTools.ID = base.WindowGroup.Id;
	}

	// Token: 0x06006E35 RID: 28213 RVA: 0x002B0AF1 File Offset: 0x002AECF1
	public override void Update(float _dt)
	{
		base.Update(_dt);
		base.RefreshBindings();
	}

	// Token: 0x06006E36 RID: 28214 RVA: 0x002B0B00 File Offset: 0x002AED00
	public void SetWindow(string _windowName)
	{
		this.parentSelector.SetSelected(_windowName);
	}

	// Token: 0x0400541A RID: 21530
	public static string ID = "";

	// Token: 0x0400541B RID: 21531
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_WindowSelector parentSelector;
}
