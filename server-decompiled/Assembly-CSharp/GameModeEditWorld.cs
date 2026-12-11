using System;
using UnityEngine.Scripting;

// Token: 0x020011FC RID: 4604
[Preserve]
public class GameModeEditWorld : GameModeAbstract
{
	// Token: 0x060092F5 RID: 37621 RVA: 0x00377DF1 File Offset: 0x00375FF1
	public override string GetName()
	{
		return "gmEditWorld";
	}

	// Token: 0x060092F6 RID: 37622 RVA: 0x00377DF8 File Offset: 0x00375FF8
	public override string GetDescription()
	{
		return "gmEditWorldDesc";
	}

	// Token: 0x060092F7 RID: 37623 RVA: 0x000817E9 File Offset: 0x0007F9E9
	public override int GetID()
	{
		return 8;
	}

	// Token: 0x060092F8 RID: 37624 RVA: 0x00377E00 File Offset: 0x00376000
	public override GameMode.ModeGamePref[] GetSupportedGamePrefsInfo()
	{
		return new GameMode.ModeGamePref[]
		{
			new GameMode.ModeGamePref(EnumGamePrefs.GameDifficulty, GamePrefs.EnumType.Int, 1, null),
			new GameMode.ModeGamePref(EnumGamePrefs.ServerIsPublic, GamePrefs.EnumType.Bool, false, null),
			new GameMode.ModeGamePref(EnumGamePrefs.ServerVisibility, GamePrefs.EnumType.Int, 1, null),
			new GameMode.ModeGamePref(EnumGamePrefs.ServerMaxPlayerCount, GamePrefs.EnumType.Int, 8, null)
		};
	}

	// Token: 0x060092F9 RID: 37625 RVA: 0x00377E70 File Offset: 0x00376070
	public override void Init()
	{
		base.Init();
		GameStats.Set(EnumGameStats.ShowSpawnWindow, false);
		GameStats.Set(EnumGameStats.TimeLimitActive, false);
		GameStats.Set(EnumGameStats.DayLimitActive, false);
		GameStats.Set(EnumGameStats.IsSpawnNearOtherPlayer, true);
		GameStats.Set(EnumGameStats.ShowWindow, "");
		GameStats.Set(EnumGameStats.TimeOfDayIncPerSec, 0);
		GameStats.Set(EnumGameStats.IsSpawnEnemies, false);
		GameStats.Set(EnumGameStats.IsTeleportEnabled, true);
		GameStats.Set(EnumGameStats.IsFlyingEnabled, true);
		GameStats.Set(EnumGameStats.IsCreativeMenuEnabled, true);
		GameStats.Set(EnumGameStats.IsPlayerDamageEnabled, false);
		GameStats.Set(EnumGameStats.AirDropFrequency, 0);
		GameStats.Set(EnumGameStats.AutoParty, true);
		GamePrefs.Set(EnumGamePrefs.DynamicSpawner, "");
	}

	// Token: 0x060092FA RID: 37626 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override int GetRoundCount()
	{
		return 1;
	}

	// Token: 0x060092FB RID: 37627 RVA: 0x00377A80 File Offset: 0x00375C80
	public override void StartRound(int _idx)
	{
		GameStats.Set(EnumGameStats.GameState, 1);
	}

	// Token: 0x060092FC RID: 37628 RVA: 0x000027FC File Offset: 0x000009FC
	public override void EndRound(int _idx)
	{
	}

	// Token: 0x060092FD RID: 37629 RVA: 0x00377EF8 File Offset: 0x003760F8
	public override string GetAdditionalGameInfo(World _world)
	{
		switch (GamePrefs.GetInt(EnumGamePrefs.SelectionOperationMode))
		{
		case 0:
			return "Player move";
		case 1:
			return "Selection move " + ((GamePrefs.GetInt(EnumGamePrefs.SelectionContextMode) == 0) ? "absolute" : "relative");
		case 2:
			return "Selection size";
		default:
			return "";
		}
	}

	// Token: 0x04006C91 RID: 27793
	public static readonly string TypeName = typeof(GameModeEditWorld).Name;
}
