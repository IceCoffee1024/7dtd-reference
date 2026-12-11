using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020002B8 RID: 696
[Preserve]
public class ConsoleCmdTransformDebug : ConsoleCmdAbstract
{
	// Token: 0x1700021E RID: 542
	// (get) Token: 0x060013FF RID: 5119 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700021F RID: 543
	// (get) Token: 0x06001400 RID: 5120 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001401 RID: 5121 RVA: 0x00079EBD File Offset: 0x000780BD
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "transformdebug", "tdbg" };
	}

	// Token: 0x06001402 RID: 5122 RVA: 0x00079ED5 File Offset: 0x000780D5
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Transform Debugging";
	}

	// Token: 0x06001403 RID: 5123 RVA: 0x00079EDC File Offset: 0x000780DC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "tdbg - Toggle Transform Debugging";
	}

	// Token: 0x06001404 RID: 5124 RVA: 0x00079EE3 File Offset: 0x000780E3
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (_params.Count == 0)
		{
			TransformDebug.SetEnabled(!TransformDebug.IsEnabled);
			return;
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output(this.getHelp());
	}
}
