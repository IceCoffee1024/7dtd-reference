using System;
using UnityEngine.Scripting;

// Token: 0x020011FA RID: 4602
[Preserve]
public class GameModeCreative : GameModeAbstract
{
	// Token: 0x060092E0 RID: 37600 RVA: 0x00377972 File Offset: 0x00375B72
	public override string GetName()
	{
		return "gmCreative";
	}

	// Token: 0x060092E1 RID: 37601 RVA: 0x00377979 File Offset: 0x00375B79
	public override string GetDescription()
	{
		return "gmCreativeDesc";
	}

	// Token: 0x060092E2 RID: 37602 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override int GetID()
	{
		return 2;
	}

	// Token: 0x060092E3 RID: 37603 RVA: 0x00377980 File Offset: 0x00375B80
	public override GameMode.ModeGamePref[] GetSupportedGamePrefsInfo()
	{
		return new GameMode.ModeGamePref[]
		{
			new GameMode.ModeGamePref(EnumGamePrefs.ServerIsPublic, GamePrefs.EnumType.Bool, false, null),
			new GameMode.ModeGamePref(EnumGamePrefs.DayNightLength, GamePrefs.EnumType.Int, 60, null),
			new GameMode.ModeGamePref(EnumGamePrefs.DayLightLength, GamePrefs.EnumType.Int, 18, null)
		};
	}

	// Token: 0x060092E4 RID: 37604 RVA: 0x003779D8 File Offset: 0x00375BD8
	public override void Init()
	{
		base.Init();
		GameStats.Set(EnumGameStats.ShowSpawnWindow, false);
		GameStats.Set(EnumGameStats.TimeLimitActive, false);
		GameStats.Set(EnumGameStats.DayLimitActive, false);
		GameStats.Set(EnumGameStats.IsSpawnNearOtherPlayer, true);
		GameStats.Set(EnumGameStats.ShowWindow, "");
		GameStats.Set(EnumGameStats.TimeOfDayIncPerSec, 4);
		GameStats.Set(EnumGameStats.IsSpawnEnemies, false);
		GameStats.Set(EnumGameStats.ShowAllPlayersOnMap, true);
		GameStats.Set(EnumGameStats.ZombieHordeMeter, false);
		GameStats.Set(EnumGameStats.DeathPenalty, 0);
		GameStats.Set(EnumGameStats.DropOnDeath, 0);
		GameStats.Set(EnumGameStats.DropOnQuit, 0);
		GameStats.Set(EnumGameStats.IsTeleportEnabled, true);
		GameStats.Set(EnumGameStats.IsFlyingEnabled, true);
		GameStats.Set(EnumGameStats.IsCreativeMenuEnabled, true);
		GameStats.Set(EnumGameStats.IsPlayerDamageEnabled, false);
		GameStats.Set(EnumGameStats.AutoParty, false);
		GamePrefs.Set(EnumGamePrefs.DynamicSpawner, "");
	}

	// Token: 0x060092E5 RID: 37605 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override int GetRoundCount()
	{
		return 1;
	}

	// Token: 0x060092E6 RID: 37606 RVA: 0x00377A80 File Offset: 0x00375C80
	public override void StartRound(int _idx)
	{
		GameStats.Set(EnumGameStats.GameState, 1);
	}

	// Token: 0x060092E7 RID: 37607 RVA: 0x000027FC File Offset: 0x000009FC
	public override void EndRound(int _idx)
	{
	}

	// Token: 0x060092E8 RID: 37608 RVA: 0x00377A8C File Offset: 0x00375C8C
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

	// Token: 0x04006C8F RID: 27791
	public static readonly string TypeName = typeof(GameModeCreative).Name;
}
