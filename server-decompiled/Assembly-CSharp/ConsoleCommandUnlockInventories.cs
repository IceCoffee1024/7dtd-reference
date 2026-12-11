using System;
using System.Collections.Generic;
using Platform;
using UnityEngine.Scripting;

// Token: 0x020002BD RID: 701
[Preserve]
public class ConsoleCommandUnlockInventories : ConsoleCmdAbstract
{
	// Token: 0x17000229 RID: 553
	// (get) Token: 0x06001422 RID: 5154 RVA: 0x00060627 File Offset: 0x0005E827
	public override DeviceFlag AllowedDeviceTypes
	{
		get
		{
			return DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5;
		}
	}

	// Token: 0x1700022A RID: 554
	// (get) Token: 0x06001423 RID: 5155 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool IsExecuteOnClient
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06001424 RID: 5156 RVA: 0x0007A50C File Offset: 0x0007870C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Force unlock inventories for everyone or a specific player.";
	}

	// Token: 0x06001425 RID: 5157 RVA: 0x0007A513 File Offset: 0x00078713
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "Usage:\n  unlock\n  unlock <player id>\n";
	}

	// Token: 0x06001426 RID: 5158 RVA: 0x0007A51A File Offset: 0x0007871A
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "unlock" };
	}

	// Token: 0x06001427 RID: 5159 RVA: 0x0007A52C File Offset: 0x0007872C
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		int num = -1;
		if (_params.Count == 2 && !int.TryParse(_params[1], out num))
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Failed to parse int for player id.");
			return;
		}
		if (num == -1)
		{
			LockManager.Instance.ForceUnlockAll();
			return;
		}
		LockManager.Instance.ForceUnlockByPlayer(num);
	}
}
