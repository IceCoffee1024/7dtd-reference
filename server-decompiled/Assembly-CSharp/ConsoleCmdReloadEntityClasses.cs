using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x0200027B RID: 635
[Preserve]
public class ConsoleCmdReloadEntityClasses : ConsoleCmdAbstract
{
	// Token: 0x170001E7 RID: 487
	// (get) Token: 0x060012B6 RID: 4790 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060012B7 RID: 4791 RVA: 0x00074D53 File Offset: 0x00072F53
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "reloadentityclasses", "rec" };
	}

	// Token: 0x060012B8 RID: 4792 RVA: 0x00074D6B File Offset: 0x00072F6B
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "reloads entityclasses xml data.";
	}

	// Token: 0x060012B9 RID: 4793 RVA: 0x00074D72 File Offset: 0x00072F72
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		WorldStaticData.Reset("entityclasses");
		WorldStaticData.Reset("entitybandits");
	}
}
