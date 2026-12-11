using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020001F4 RID: 500
[Preserve]
public class ConsoleCmdCensor : ConsoleCmdAbstract
{
	// Token: 0x17000143 RID: 323
	// (get) Token: 0x06000F60 RID: 3936 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000F61 RID: 3937 RVA: 0x00063E33 File Offset: 0x00062033
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "testCensor", "tcc" };
	}

	// Token: 0x06000F62 RID: 3938 RVA: 0x00063E4B File Offset: 0x0006204B
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Censorship testing toggle.";
	}

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x06000F63 RID: 3939 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000F64 RID: 3940 RVA: 0x00063E52 File Offset: 0x00062052
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (!GamePrefs.GetBool(EnumGamePrefs.DebugMenuEnabled))
		{
			return;
		}
		if (_params.Count == 0)
		{
			GameManager.DebugCensorship = !GameManager.DebugCensorship;
			Log.Out("Censor testing enabled: " + GameManager.DebugCensorship.ToString());
			return;
		}
	}
}
