using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x0200029A RID: 666
[Preserve]
public class ConsoleCmdSignEditorDebug : ConsoleCmdAbstract
{
	// Token: 0x06001359 RID: 4953 RVA: 0x00076856 File Offset: 0x00074A56
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "signeditordebug", "sed" };
	}

	// Token: 0x0600135A RID: 4954 RVA: 0x0007686E File Offset: 0x00074A6E
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Toggles visibility of the Sign Editor debug panel. ";
	}

	// Token: 0x0600135B RID: 4955 RVA: 0x00076875 File Offset: 0x00074A75
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "No params: Toggles visibility of the Sign Editor debug panel. ";
	}

	// Token: 0x17000209 RID: 521
	// (get) Token: 0x0600135C RID: 4956 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700020A RID: 522
	// (get) Token: 0x0600135D RID: 4957 RVA: 0x000618E2 File Offset: 0x0005FAE2
	public override int DefaultPermissionLevel
	{
		get
		{
			return 1000;
		}
	}

	// Token: 0x0600135E RID: 4958 RVA: 0x0007687C File Offset: 0x00074A7C
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		XUiC_SignEditorWindow.ShowDebugPanel = !XUiC_SignEditorWindow.ShowDebugPanel;
		Log.Out("[SignEditor] Set Sign Editor debug panel visibility to " + XUiC_SignEditorWindow.ShowDebugPanel.ToString() + ". Changes take effect the next time a layer is selected in the editor.");
	}
}
