using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000DBC RID: 3516
[Preserve]
public class XUiC_OptionsBlockedPlayersList : XUiC_OptionsDialogBase
{
	// Token: 0x06006AB5 RID: 27317 RVA: 0x002A0B0F File Offset: 0x0029ED0F
	public override void Init()
	{
		base.Init();
		XUiC_OptionsBlockedPlayersList.ID = base.WindowGroup.Id;
	}

	// Token: 0x06006AB6 RID: 27318 RVA: 0x002A0B27 File Offset: 0x0029ED27
	public override void OnClose()
	{
		base.OnClose();
		BlockedPlayerList instance = BlockedPlayerList.Instance;
		if (instance == null)
		{
			return;
		}
		instance.MarkForWrite();
	}

	// Token: 0x17000B9F RID: 2975
	// (get) Token: 0x06006AB7 RID: 27319 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool SupportsDefaults
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return false;
		}
	}

	// Token: 0x040051B8 RID: 20920
	public static string ID = "";

	// Token: 0x040051B9 RID: 20921
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_BlockedPlayersList blockedPlayersList;
}
