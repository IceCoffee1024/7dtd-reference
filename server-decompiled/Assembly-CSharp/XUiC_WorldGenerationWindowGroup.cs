using System;
using UnityEngine.Scripting;

// Token: 0x02000E7D RID: 3709
[Preserve]
public class XUiC_WorldGenerationWindowGroup : XUiC_EditingToolsDialogBase
{
	// Token: 0x060071C4 RID: 29124 RVA: 0x002BEB89 File Offset: 0x002BCD89
	public override void Init()
	{
		base.Init();
		XUiC_WorldGenerationWindowGroup.ID = this.windowGroup.Id;
	}

	// Token: 0x060071C5 RID: 29125 RVA: 0x002BEBA1 File Offset: 0x002BCDA1
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void close()
	{
		this.window.StartClose();
	}

	// Token: 0x04005604 RID: 22020
	public static string ID = "";

	// Token: 0x04005605 RID: 22021
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_WorldGenerationWindow window;
}
