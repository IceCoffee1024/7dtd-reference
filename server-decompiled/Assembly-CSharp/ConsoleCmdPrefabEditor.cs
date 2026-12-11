using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x0200026D RID: 621
[Preserve]
public class ConsoleCmdPrefabEditor : ConsoleCmdAbstract
{
	// Token: 0x0600125B RID: 4699 RVA: 0x000730F6 File Offset: 0x000712F6
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "prefabeditor", "prefabedit", "predit" };
	}

	// Token: 0x170001DA RID: 474
	// (get) Token: 0x0600125C RID: 4700 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600125D RID: 4701 RVA: 0x00073116 File Offset: 0x00071316
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Open the Prefab Editor";
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x0007311D File Offset: 0x0007131D
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "prefabeditor";
	}

	// Token: 0x0600125F RID: 4703 RVA: 0x00073124 File Offset: 0x00071324
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (PrefabEditModeManager.Instance.IsActive())
		{
			Log.Out("You are already in the prefab editor.");
			return;
		}
		if (!GameManager.Instance.IsSafeToConnect())
		{
			Log.Warning("Please return to the main menu before using this command.");
			return;
		}
		GameUtils.StartSinglePrefabEditingWithMessage(null);
	}

	// Token: 0x04000D34 RID: 3380
	[PublicizedFrom(EAccessModifier.Private)]
	public bool m_connectingToPrefabEditor;
}
