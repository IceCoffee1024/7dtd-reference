using System;
using UnityEngine;

// Token: 0x02001156 RID: 4438
public class XUiM_Player : XUiModel
{
	// Token: 0x06008BC1 RID: 35777 RVA: 0x003569ED File Offset: 0x00354BED
	public static int GetLevel(EntityPlayer _player)
	{
		return _player.Progression.GetLevel();
	}

	// Token: 0x06008BC2 RID: 35778 RVA: 0x003569FA File Offset: 0x00354BFA
	public static float GetLevelPercent(EntityPlayer _player)
	{
		return _player.Progression.GetLevelProgressPercentage();
	}

	// Token: 0x06008BC3 RID: 35779 RVA: 0x00356A07 File Offset: 0x00354C07
	public static int GetXPToNextLevel(EntityPlayer _player)
	{
		return _player.Progression.ExpToNextLevel;
	}

	// Token: 0x06008BC4 RID: 35780 RVA: 0x00356A14 File Offset: 0x00354C14
	public static float GetFood(EntityPlayer _player)
	{
		return _player.Stats.Food.Value;
	}

	// Token: 0x06008BC5 RID: 35781 RVA: 0x00356A26 File Offset: 0x00354C26
	public static float GetModifiedCurrentFood(EntityPlayer _player)
	{
		return _player.Stats.Food.Value + _player.Buffs.GetCustomVar("$foodAmount");
	}

	// Token: 0x06008BC6 RID: 35782 RVA: 0x00356A49 File Offset: 0x00354C49
	public static float GetFoodPercent(EntityPlayer _player)
	{
		return 1f - _player.Stats.Food.Value / _player.Stats.Food.ModifiedMax;
	}

	// Token: 0x06008BC7 RID: 35783 RVA: 0x00356A72 File Offset: 0x00354C72
	public static int GetFoodMax(EntityPlayer _player)
	{
		return (int)_player.Stats.Food.Max;
	}

	// Token: 0x06008BC8 RID: 35784 RVA: 0x00356A85 File Offset: 0x00354C85
	public static float GetWater(EntityPlayer _player)
	{
		return _player.Stats.Water.Value;
	}

	// Token: 0x06008BC9 RID: 35785 RVA: 0x00356A97 File Offset: 0x00354C97
	public static float GetModifiedCurrentWater(EntityPlayer _player)
	{
		return _player.Stats.Water.Value + _player.Buffs.GetCustomVar("$waterAmount");
	}

	// Token: 0x06008BCA RID: 35786 RVA: 0x00356ABA File Offset: 0x00354CBA
	public static float GetWaterPercent(EntityPlayer _player)
	{
		return _player.Stats.Water.ValuePercentUI * 100f;
	}

	// Token: 0x06008BCB RID: 35787 RVA: 0x00356AD2 File Offset: 0x00354CD2
	public static int GetWaterMax(EntityPlayer _player)
	{
		return (int)_player.Stats.Water.Max;
	}

	// Token: 0x06008BCC RID: 35788 RVA: 0x00356AE5 File Offset: 0x00354CE5
	public static string GetCoreTemp(EntityPlayer _player)
	{
		return ValueDisplayFormatters.Temperature(_player.Buffs.GetCustomVar("_coretemp"), -1);
	}

	// Token: 0x06008BCD RID: 35789 RVA: 0x00356AFD File Offset: 0x00354CFD
	public static string GetOutsideTemp(EntityPlayer _player)
	{
		return ValueDisplayFormatters.Temperature(_player.Buffs.GetCustomVar("_outsidetemp"), -1);
	}

	// Token: 0x06008BCE RID: 35790 RVA: 0x00356B15 File Offset: 0x00354D15
	public static int GetZombieKills(EntityPlayer _player)
	{
		return _player.KilledZombies;
	}

	// Token: 0x06008BCF RID: 35791 RVA: 0x00356B1D File Offset: 0x00354D1D
	public static int GetPlayerKills(EntityPlayer _player)
	{
		return _player.KilledPlayers;
	}

	// Token: 0x06008BD0 RID: 35792 RVA: 0x00356B25 File Offset: 0x00354D25
	public static int GetDeaths(EntityPlayer _player)
	{
		return _player.Died;
	}

	// Token: 0x06008BD1 RID: 35793 RVA: 0x00356B2D File Offset: 0x00354D2D
	public static string GetKMTraveled(EntityPlayer _player)
	{
		return (_player.distanceWalked / 1000f).ToCultureInvariantString("0.00") + " KM";
	}

	// Token: 0x06008BD2 RID: 35794 RVA: 0x00356B4F File Offset: 0x00354D4F
	public static int GetItemsCrafted(EntityPlayer _player)
	{
		return (int)_player.totalItemsCrafted;
	}

	// Token: 0x06008BD3 RID: 35795 RVA: 0x00356B57 File Offset: 0x00354D57
	public static string GetLongestLife(EntityPlayer _player)
	{
		return XUiM_PlayerBuffs.GetTimeString((float)((int)_player.longestLife) * 60f);
	}

	// Token: 0x06008BD4 RID: 35796 RVA: 0x00356B6C File Offset: 0x00354D6C
	public static string GetCurrentLife(EntityPlayer _player)
	{
		return XUiM_PlayerBuffs.GetTimeString((float)((int)_player.currentLife) * 60f);
	}

	// Token: 0x06008BD5 RID: 35797 RVA: 0x00356B81 File Offset: 0x00354D81
	public static float GetHealth(EntityPlayer _player)
	{
		return _player.Stats.Health.Value;
	}

	// Token: 0x06008BD6 RID: 35798 RVA: 0x00356B93 File Offset: 0x00354D93
	public static float GetStamina(EntityPlayer _player)
	{
		return _player.Stats.Stamina.Value;
	}

	// Token: 0x06008BD7 RID: 35799 RVA: 0x00356BA5 File Offset: 0x00354DA5
	public static float GetMaxHealth(EntityPlayer _player)
	{
		return _player.Stats.Health.Max;
	}

	// Token: 0x06008BD8 RID: 35800 RVA: 0x00356BB7 File Offset: 0x00354DB7
	public static float GetMaxStamina(EntityPlayer _player)
	{
		return _player.Stats.Stamina.Max;
	}

	// Token: 0x06008BD9 RID: 35801 RVA: 0x00356BC9 File Offset: 0x00354DC9
	public static bool GetHasFullHealth(EntityPlayer _player)
	{
		return Mathf.Approximately(_player.Stats.Health.Max, _player.Stats.Health.Value);
	}

	// Token: 0x06008BDA RID: 35802 RVA: 0x00356BF0 File Offset: 0x00354DF0
	public static EntityPlayer GetPlayer()
	{
		return GameManager.Instance.World.GetPrimaryPlayer();
	}

	// Token: 0x06008BDB RID: 35803 RVA: 0x00356C01 File Offset: 0x00354E01
	public static EntityPlayer GetPlayer(int _id)
	{
		if (GameManager.Instance != null && GameManager.Instance.World != null)
		{
			return GameManager.Instance.World.GetEntity(_id) as EntityPlayer;
		}
		return null;
	}

	// Token: 0x06008BDC RID: 35804 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public void CalcDisplayProtectionValues()
	{
	}

	// Token: 0x06008BDD RID: 35805 RVA: 0x00356C34 File Offset: 0x00354E34
	public static string GetStatValue(PassiveEffects _effect, EntityPlayer _player, DisplayInfoEntry _entry, FastTags<TagGroup.Global> _overrideMovementTag)
	{
		FastTags<TagGroup.Global> fastTags = _player.generalTags;
		if (_entry.TagsSet)
		{
			fastTags = _entry.Tags;
		}
		if (_overrideMovementTag.IsEmpty)
		{
			fastTags |= EntityAlive.MovementTagRunning;
		}
		else
		{
			fastTags |= _overrideMovementTag;
		}
		float num = EffectManager.GetValue(_effect, null, 0f, _player, null, fastTags, true, true, true, true, true, 1, true, true);
		if (_entry.DisplayType == DisplayInfoEntry.DisplayTypes.Percent)
		{
			num *= 100f;
			num = Mathf.Floor(num);
			if (_entry.ShowInverted)
			{
				num -= 100f;
			}
			return num.ToString("0") + "%";
		}
		if (_entry.DisplayType == DisplayInfoEntry.DisplayTypes.Time)
		{
			return XUiM_PlayerBuffs.GetCVarValueAsTimeString(num);
		}
		if (_entry.DisplayType == DisplayInfoEntry.DisplayTypes.Integer)
		{
			num = Mathf.Floor(num);
		}
		else
		{
			num *= 100f;
			num = Mathf.Floor(num);
			num /= 100f;
		}
		if (_entry.ShowInverted)
		{
			num -= 1f;
		}
		return num.ToString("0.##");
	}
}
