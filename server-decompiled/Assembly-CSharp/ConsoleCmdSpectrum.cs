using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020002A5 RID: 677
[Preserve]
public class ConsoleCmdSpectrum : ConsoleCmdAbstract
{
	// Token: 0x0600139C RID: 5020 RVA: 0x00077E0A File Offset: 0x0007600A
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "spectrum" };
	}

	// Token: 0x0600139D RID: 5021 RVA: 0x00077E1A File Offset: 0x0007601A
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Force a particular lighting spectrum.";
	}

	// Token: 0x0600139E RID: 5022 RVA: 0x00077E21 File Offset: 0x00076021
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "spectrum <Auto, Biome, BloodMoon, Foggy, Rainy, Stormy, Snowy>\n";
	}

	// Token: 0x17000211 RID: 529
	// (get) Token: 0x0600139F RID: 5023 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060013A0 RID: 5024 RVA: 0x00077E28 File Offset: 0x00076028
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		bool isDedicatedServer = GameManager.IsDedicatedServer;
	}
}
