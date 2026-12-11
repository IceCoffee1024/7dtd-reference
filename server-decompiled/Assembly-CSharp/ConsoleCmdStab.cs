using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020002AB RID: 683
[Preserve]
public class ConsoleCmdStab : ConsoleCmdAbstract
{
	// Token: 0x060013BA RID: 5050 RVA: 0x00078773 File Offset: 0x00076973
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "stab" };
	}

	// Token: 0x060013BB RID: 5051 RVA: 0x00078783 File Offset: 0x00076983
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "stability";
	}

	// Token: 0x060013BC RID: 5052 RVA: 0x00032197 File Offset: 0x00030397
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "";
	}

	// Token: 0x060013BD RID: 5053 RVA: 0x0007878C File Offset: 0x0007698C
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Running stability");
		GameManager.Instance.CreateStabilityViewer();
		if (_params.Count == 0)
		{
			GameManager.Instance.stabilityViewer.StartSearch(100);
			return;
		}
		if (_params.Count != 1)
		{
			return;
		}
		if (_params[0].EqualsCaseInsensitive("Clear"))
		{
			GameManager.Instance.ClearStabilityViewer();
			return;
		}
		if (_params[0].EqualsCaseInsensitive("Redo"))
		{
			GameManager.Instance.stabilityViewer.StartSearch(100);
			return;
		}
		int num = 31;
		int.TryParse(_params[0], out num);
		GameManager.Instance.stabilityViewer.StartSearch(num);
	}
}
