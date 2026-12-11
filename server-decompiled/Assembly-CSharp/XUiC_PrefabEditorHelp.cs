using System;
using UnityEngine.Scripting;

// Token: 0x02000FE0 RID: 4064
[Preserve]
public class XUiC_PrefabEditorHelp : XUiController
{
	// Token: 0x06008001 RID: 32769 RVA: 0x0030C23A File Offset: 0x0030A43A
	public override void Init()
	{
		base.Init();
		XUiC_PrefabEditorHelp.ID = base.WindowGroup.Id;
		base.GetChildById("outclick").OnPress += this.Close_OnPress;
	}

	// Token: 0x06008002 RID: 32770 RVA: 0x00089A5D File Offset: 0x00087C5D
	[PublicizedFrom(EAccessModifier.Private)]
	public void Close_OnPress(XUiController _sender, int _mouseButton)
	{
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
	}

	// Token: 0x04005F16 RID: 24342
	public static string ID = "";
}
