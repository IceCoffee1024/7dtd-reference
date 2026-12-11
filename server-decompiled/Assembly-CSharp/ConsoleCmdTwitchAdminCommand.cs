using System;
using System.Collections.Generic;
using Platform;
using Twitch;
using UnityEngine.Scripting;

// Token: 0x020002BA RID: 698
[Preserve]
public class ConsoleCmdTwitchAdminCommand : ConsoleCmdAbstract
{
	// Token: 0x0600140B RID: 5131 RVA: 0x0007A096 File Offset: 0x00078296
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "twitchadmin" };
	}

	// Token: 0x17000220 RID: 544
	// (get) Token: 0x0600140C RID: 5132 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000221 RID: 545
	// (get) Token: 0x0600140D RID: 5133 RVA: 0x00060627 File Offset: 0x0005E827
	public override DeviceFlag AllowedDeviceTypes
	{
		get
		{
			return DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5;
		}
	}

	// Token: 0x17000222 RID: 546
	// (get) Token: 0x0600140E RID: 5134 RVA: 0x00060627 File Offset: 0x0005E827
	public override DeviceFlag AllowedDeviceTypesClient
	{
		get
		{
			return DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5;
		}
	}

	// Token: 0x0600140F RID: 5135 RVA: 0x0007A0A8 File Offset: 0x000782A8
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (_params.Count < 1)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output(this.getHelp());
			return;
		}
		string text = _params[0];
		if (!(text == "cleanup"))
		{
			if (!(text == "export"))
			{
				if (!(text == "import"))
				{
					if (text == "pointstotal")
					{
						goto IL_0190;
					}
					if (!(text == "reset"))
					{
						return;
					}
					if (_params.Count != 3 || !(_params[1] == "all"))
					{
						return;
					}
					string text2 = _params[2];
					if (text2 == "both")
					{
						TwitchManager.Current.ViewerData.ResetAllPoints();
						SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Resetting all Twitch PP and SP");
						return;
					}
					if (text2 == "sp")
					{
						TwitchManager.Current.ViewerData.ResetAllSpecialPoints();
						SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Resetting all Twitch SP");
						return;
					}
					if (!(text2 == "pp"))
					{
						return;
					}
					TwitchManager.Current.ViewerData.ResetAllStandardPoints();
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Resetting all Twitch PP");
					return;
				}
			}
			else
			{
				if (!DeviceCapabilities.CanUserAccessFilesystem())
				{
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Viewer data import/export not supported on this device");
					return;
				}
				if (_params.Count != 2)
				{
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Export failed: file path required");
					return;
				}
				try
				{
					string text3 = _params[1];
					TwitchManager.Current.SaveExportViewerData(text3);
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Viewer data exported");
					return;
				}
				catch (Exception ex)
				{
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Export failed. " + ex.GetType().Name + ": " + ex.Message);
					return;
				}
			}
			if (!DeviceCapabilities.CanUserAccessFilesystem())
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Viewer data import/export not supported on this device");
				return;
			}
			if (_params.Count != 2)
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Import failed: file path required");
				return;
			}
			try
			{
				string text4 = _params[1];
				TwitchManager.Current.LoadExportViewerData(text4);
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Viewer data imported");
				return;
			}
			catch (Exception ex2)
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Import failed. " + ex2.GetType().Name + ": " + ex2.Message);
				return;
			}
			IL_0190:
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Twitch Viewer Data Point Totals:\n" + TwitchManager.Current.ViewerData.GetPointTotals());
			return;
		}
		TwitchManager.Current.ViewerData.Cleanup();
	}

	// Token: 0x06001410 RID: 5136 RVA: 0x0007A338 File Offset: 0x00078538
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Twitch Admin Commands";
	}

	// Token: 0x06001411 RID: 5137 RVA: 0x0007A33F File Offset: 0x0007853F
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "Usage:\n  1. twitchadmin cleanup\n  2. twitchadmin export <filepath>\n  3. twitchadmin import <filepath>\n  4. twitchadmin pointtotals\n  5. twitchadmin reset all both\n  6. twitchadmin reset all pp\n  7. twitchadmin reset all sp\n1. Cleans up duplicate Viewer Data.\n2. Export users, points, and credits to a file\n3. Import users, points, and credits from a file, replacing existing data\n4. Prints out the totals for PP, SP, and BitCredit\n5. Clears all PP and SP for all users\n6. Clears all PP for all users\n7. Clears all SP for all users";
	}
}
