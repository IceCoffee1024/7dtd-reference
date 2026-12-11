using System;
using System.Collections.Generic;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000218 RID: 536
[Preserve]
public class ConsoleCmdFallingBlocks : ConsoleCmdAbstract
{
	// Token: 0x06001037 RID: 4151 RVA: 0x000673B7 File Offset: 0x000655B7
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "fallingblocks", "fb" };
	}

	// Token: 0x17000170 RID: 368
	// (get) Token: 0x06001038 RID: 4152 RVA: 0x00060627 File Offset: 0x0005E827
	public override DeviceFlag AllowedDeviceTypes
	{
		get
		{
			return DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5;
		}
	}

	// Token: 0x17000171 RID: 369
	// (get) Token: 0x06001039 RID: 4153 RVA: 0x00060627 File Offset: 0x0005E827
	public override DeviceFlag AllowedDeviceTypesClient
	{
		get
		{
			return DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5;
		}
	}

	// Token: 0x0600103A RID: 4154 RVA: 0x000673CF File Offset: 0x000655CF
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "FallingBlocks WIP Settings";
	}

	// Token: 0x17000172 RID: 370
	// (get) Token: 0x0600103B RID: 4155 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000173 RID: 371
	// (get) Token: 0x0600103C RID: 4156 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000174 RID: 372
	// (get) Token: 0x0600103D RID: 4157 RVA: 0x000618E2 File Offset: 0x0005FAE2
	public override int DefaultPermissionLevel
	{
		get
		{
			return 1000;
		}
	}

	// Token: 0x0600103E RID: 4158 RVA: 0x000673D8 File Offset: 0x000655D8
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (_params[0].ToLowerInvariant() == "enable")
		{
			EntityFallingBlocks.Enabled = !EntityFallingBlocks.Enabled;
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Format("EntityFallingBlocks Feature Enabled: {0}", EntityFallingBlocks.Enabled));
			return;
		}
	}

	// Token: 0x04000CB0 RID: 3248
	public static bool ClientVerification = true;

	// Token: 0x04000CB1 RID: 3249
	public static bool AllowSendToPeer = true;

	// Token: 0x04000CB2 RID: 3250
	public static bool AllowReceiveFromPeer = true;

	// Token: 0x04000CB3 RID: 3251
	public static bool DisablePeerAction = false;
}
