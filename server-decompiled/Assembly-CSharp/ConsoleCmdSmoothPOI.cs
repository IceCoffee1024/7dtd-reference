using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x0200029F RID: 671
[Preserve]
public class ConsoleCmdSmoothPOI : ConsoleCmdAbstract
{
	// Token: 0x0600137A RID: 4986 RVA: 0x00076E58 File Offset: 0x00075058
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "smoothpoi" };
	}

	// Token: 0x1700020F RID: 527
	// (get) Token: 0x0600137B RID: 4987 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool AllowedInMainMenu
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600137C RID: 4988 RVA: 0x00076E68 File Offset: 0x00075068
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (!PrefabEditModeManager.Instance.IsActive())
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Command can only be used in the prefab editor");
			return;
		}
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Command can only be used on the host");
			return;
		}
		string text = "land";
		if (_params.Count >= 1)
		{
			text = _params[0];
		}
		int num = 1;
		if (_params.Count == 2)
		{
			num = int.Parse(_params[1]);
		}
		bool flag = text.Equals("land");
		DateTime now = DateTime.Now;
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Starting POI smoothing pass");
		PrefabHelpers.SmoothPOI(num, flag);
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Finished POI smoothing at " + DateTime.Now.ToCultureInvariantString());
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Format("Smoothing action took {0} ms", (DateTime.Now - now).TotalMilliseconds));
	}

	// Token: 0x0600137D RID: 4989 RVA: 0x00076F4F File Offset: 0x0007514F
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Smoothens the POI";
	}

	// Token: 0x0600137E RID: 4990 RVA: 0x00076F56 File Offset: 0x00075156
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "\r\n\t\t\t|Usage:\r\n\t\t\t|  smoothpoi [mode] [passes]\r\n\t\t\t|Mode defaults to \"land\", also accepts \"air\".\r\n            |Passes defaults to 1.\r\n            |Smoothed area can be restricted with the blue selection.\r\n\t\t\t".Unindent(true);
	}
}
