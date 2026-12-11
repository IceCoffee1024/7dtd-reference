using System;
using System.Collections.Generic;
using Platform;
using UnityEngine.Scripting;

// Token: 0x0200024C RID: 588
[Preserve]
public class ConsoleCmdMeshDataManager : ConsoleCmdAbstract
{
	// Token: 0x170001B5 RID: 437
	// (get) Token: 0x06001186 RID: 4486 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170001B6 RID: 438
	// (get) Token: 0x06001187 RID: 4487 RVA: 0x000618E2 File Offset: 0x0005FAE2
	public override int DefaultPermissionLevel
	{
		get
		{
			return 1000;
		}
	}

	// Token: 0x170001B7 RID: 439
	// (get) Token: 0x06001188 RID: 4488 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170001B8 RID: 440
	// (get) Token: 0x06001189 RID: 4489 RVA: 0x00060627 File Offset: 0x0005E827
	public override DeviceFlag AllowedDeviceTypes
	{
		get
		{
			return DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5;
		}
	}

	// Token: 0x170001B9 RID: 441
	// (get) Token: 0x0600118A RID: 4490 RVA: 0x00060627 File Offset: 0x0005E827
	public override DeviceFlag AllowedDeviceTypesClient
	{
		get
		{
			return DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5;
		}
	}

	// Token: 0x0600118B RID: 4491 RVA: 0x0006F1A4 File Offset: 0x0006D3A4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "meshdatamanager", "mdm" };
	}

	// Token: 0x0600118C RID: 4492 RVA: 0x0006F1BC File Offset: 0x0006D3BC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Toggle the MeshDataManager";
	}

	// Token: 0x0600118D RID: 4493 RVA: 0x0006F1C3 File Offset: 0x0006D3C3
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "mdm";
	}

	// Token: 0x0600118E RID: 4494 RVA: 0x0006F1CA File Offset: 0x0006D3CA
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		MeshDataManager.Enabled = !MeshDataManager.Enabled;
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("MeshDataManager " + (MeshDataManager.Enabled ? "enabled" : "disabled") + ".");
	}
}
