using System;
using System.Collections;
using System.Collections.Generic;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000260 RID: 608
[Preserve]
public class ConsoleCmdPIRS : ConsoleCmdAbstract
{
	// Token: 0x060011FD RID: 4605 RVA: 0x00070755 File Offset: 0x0006E955
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "pirs" };
	}

	// Token: 0x170001CC RID: 460
	// (get) Token: 0x060011FE RID: 4606 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060011FF RID: 4607 RVA: 0x00070765 File Offset: 0x0006E965
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "tbd";
	}

	// Token: 0x06001200 RID: 4608 RVA: 0x00070765 File Offset: 0x0006E965
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "tbd";
	}

	// Token: 0x06001201 RID: 4609 RVA: 0x0007076C File Offset: 0x0006E96C
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (_params.Count == 2 && _params[0] == "reset")
		{
			string saveGameDir = GameIO.GetSaveGameDir("Navezgane", _params[1], UserDataStorageType.DeviceLocal);
			if (SdFile.Exists(saveGameDir + "/auto.rec"))
			{
				SdFile.Delete(saveGameDir + "/auto.rec");
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Deleted auto.rec from " + saveGameDir);
				return;
			}
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Savegame had no recordings");
			return;
		}
		else
		{
			if (_params.Count == 1 && _params[0] == "play")
			{
				PlayerInputRecordingSystem.Instance.Reset(false);
				GameManager.bPlayRecordedSession = true;
				GameManager.bRecordNextSession = false;
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Start playing");
				return;
			}
			if (_params.Count == 1 && _params[0] == "record")
			{
				PlayerInputRecordingSystem.Instance.Reset(true);
				GameManager.bPlayRecordedSession = false;
				GameManager.bRecordNextSession = true;
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Start recording");
				return;
			}
			if (_params.Count == 1 && _params[0] == "stop")
			{
				if (GameManager.bPlayRecordedSession)
				{
					GameManager.bPlayRecordedSession = false;
				}
				if (GameManager.bRecordNextSession)
				{
					GameManager.bRecordNextSession = false;
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Stop recording");
				}
				return;
			}
			if (_params.Count == 2 && _params[0] == "save")
			{
				PlayerInputRecordingSystem.Instance.Save(_params[1]);
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Saving to " + _params[1]);
				return;
			}
			if (_params.Count == 2 && _params[0] == "load")
			{
				this.load(_params[1]);
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Loading from " + _params[1]);
				return;
			}
			if (GameManager.Instance.gameStateManager != null && GameManager.Instance.gameStateManager.IsGameStarted())
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Please start recording from the main menu");
				return;
			}
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsClient)
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Recording only possible in SP");
				return;
			}
			if (_params.Count != 1)
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Please specify the savegame name that you want to use as start. A copy will be made to record. Only Navezgane is supported for now");
				return;
			}
			string saveGameDir2 = GameIO.GetSaveGameDir("Navezgane", _params[0], UserDataStorageType.DeviceLocal);
			if (!SdDirectory.Exists(saveGameDir2))
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Format("The specified savegame folder {0} does not exist", saveGameDir2));
				return;
			}
			string text = saveGameDir2 + "_perftest";
			if (SdDirectory.Exists(text))
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Deleting existing game " + text);
				SdDirectory.Delete(text, true);
			}
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Copying savegame " + saveGameDir2 + " to " + text);
			GameIO.CopyDirectory(saveGameDir2, text);
			GamePrefs.Set(EnumGamePrefs.GameWorld, "Navezgane");
			GamePrefs.Set(EnumGamePrefs.GameMode, EnumGameMode.Survival.ToStringCached<EnumGameMode>());
			GamePrefs.Set(EnumGamePrefs.GameName, _params[0] + "_perftest");
			GamePrefs.Set(EnumGamePrefs.GameSaveStorageType, 0);
			GamePrefs.Set(EnumGamePrefs.GameWorldLocationType, 4);
			if (SdFile.Exists(saveGameDir2 + "/auto.rec"))
			{
				GameManager.bPlayRecordedSession = true;
				PlayerInputRecordingSystem.Instance.Reset(true);
				PlayerInputRecordingSystem.Instance.Load("auto");
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Playing...");
			}
			else
			{
				GameManager.bRecordNextSession = true;
				PlayerInputRecordingSystem.Instance.Reset(false);
				PlayerInputRecordingSystem.Instance.SetAutoSaveTo(saveGameDir2 + "/auto");
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Recording...");
			}
			SingletonMonoBehaviour<ConnectionManager>.Instance.StartServers(GamePrefs.GetString(EnumGamePrefs.ServerPassword), false);
			ThreadManager.StartCoroutine(this.onCloseConsoleLater());
			return;
		}
	}

	// Token: 0x06001202 RID: 4610 RVA: 0x00070B0D File Offset: 0x0006ED0D
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator onCloseConsoleLater()
	{
		yield return new WaitForSeconds(2f);
		GUIWindowConsole.Close();
		yield break;
	}

	// Token: 0x06001203 RID: 4611 RVA: 0x00070B15 File Offset: 0x0006ED15
	[PublicizedFrom(EAccessModifier.Private)]
	public void load(string _filename)
	{
		PlayerInputRecordingSystem.Instance.Load(_filename);
		PlayerInputRecordingSystem.Instance.SetStartPosition(GameManager.Instance.World.GetLocalPlayers()[0]);
	}

	// Token: 0x04000D04 RID: 3332
	[PublicizedFrom(EAccessModifier.Private)]
	public const string sGameSuffix = "_perftest";

	// Token: 0x04000D05 RID: 3333
	[PublicizedFrom(EAccessModifier.Private)]
	public static GameObject go;
}
