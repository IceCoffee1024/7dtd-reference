using System;
using UnityEngine.Scripting;

// Token: 0x02000E26 RID: 3622
[Preserve]
public class XUiC_ExitingGame : XUiController
{
	// Token: 0x06006E5F RID: 28255 RVA: 0x002B12DB File Offset: 0x002AF4DB
	public override void Init()
	{
		base.Init();
		XUiC_ExitingGame.ID = base.WindowGroup.Id;
	}

	// Token: 0x06006E60 RID: 28256 RVA: 0x002B12F3 File Offset: 0x002AF4F3
	public override void OnOpen()
	{
		base.OnOpen();
		((XUiV_Window)this.viewComponent).ForceVisible(1f);
	}

	// Token: 0x04005434 RID: 21556
	public static string ID;
}
