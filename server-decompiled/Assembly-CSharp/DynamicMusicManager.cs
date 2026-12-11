using System;
using DynamicMusic.Legacy;
using DynamicMusic.Legacy.ObjectModel;

// Token: 0x020003C7 RID: 967
public class DynamicMusicManager : IGamePrefsChangedListener
{
	// Token: 0x17000364 RID: 868
	// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x000AEB37 File Offset: 0x000ACD37
	public bool MusicStarted
	{
		get
		{
			return this.IsMusicPlayingThisTick && !this.WasMusicPlayingLastTick;
		}
	}

	// Token: 0x17000365 RID: 869
	// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x000AEB4C File Offset: 0x000ACD4C
	public bool MusicStopped
	{
		get
		{
			return !this.IsMusicPlayingThisTick && this.WasMusicPlayingLastTick;
		}
	}

	// Token: 0x17000366 RID: 870
	// (get) Token: 0x06001CE8 RID: 7400 RVA: 0x000AEB5E File Offset: 0x000ACD5E
	public bool IsDynamicMusicPlaying
	{
		get
		{
			return this.IsMusicPlayingThisTick;
		}
	}

	// Token: 0x17000367 RID: 871
	// (get) Token: 0x06001CE9 RID: 7401 RVA: 0x000AEB66 File Offset: 0x000ACD66
	public bool IsBeforeDuskPlayBan
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return SkyManager.GetTimeOfDayAsMinutes() < SkyManager.GetDuskTimeAsMinutes() - DynamicMusicManager.PlayBanThreshold;
		}
	}

	// Token: 0x17000368 RID: 872
	// (get) Token: 0x06001CEA RID: 7402 RVA: 0x000AEB7A File Offset: 0x000ACD7A
	public bool IsAfterDusk
	{
		get
		{
			return SkyManager.TimeOfDay() > SkyManager.GetDuskTime();
		}
	}

	// Token: 0x17000369 RID: 873
	// (get) Token: 0x06001CEB RID: 7403 RVA: 0x000AEB88 File Offset: 0x000ACD88
	public bool IsAfterDuskWindow
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return SkyManager.GetTimeOfDayAsMinutes() > SkyManager.GetDuskTimeAsMinutes() + DynamicMusicManager.deadWindow;
		}
	}

	// Token: 0x1700036A RID: 874
	// (get) Token: 0x06001CEC RID: 7404 RVA: 0x000AEB9C File Offset: 0x000ACD9C
	public bool IsBeforeDawnPlayBan
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return SkyManager.GetTimeOfDayAsMinutes() < SkyManager.GetDawnTimeAsMinutes() - DynamicMusicManager.PlayBanThreshold;
		}
	}

	// Token: 0x1700036B RID: 875
	// (get) Token: 0x06001CED RID: 7405 RVA: 0x000AEBB0 File Offset: 0x000ACDB0
	public bool IsAfterDawn
	{
		get
		{
			return SkyManager.TimeOfDay() > SkyManager.GetDawnTime();
		}
	}

	// Token: 0x1700036C RID: 876
	// (get) Token: 0x06001CEE RID: 7406 RVA: 0x000AEBBE File Offset: 0x000ACDBE
	public bool IsAfterDawnWindow
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return SkyManager.GetTimeOfDayAsMinutes() > SkyManager.GetDawnTimeAsMinutes() + DynamicMusicManager.deadWindow;
		}
	}

	// Token: 0x1700036D RID: 877
	// (get) Token: 0x06001CEF RID: 7407 RVA: 0x000AEBD2 File Offset: 0x000ACDD2
	// (set) Token: 0x06001CF0 RID: 7408 RVA: 0x000AEBDA File Offset: 0x000ACDDA
	public bool IsInDeadWindow
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700036E RID: 878
	// (get) Token: 0x06001CF1 RID: 7409 RVA: 0x000AEBE3 File Offset: 0x000ACDE3
	// (set) Token: 0x06001CF2 RID: 7410 RVA: 0x000AEBEB File Offset: 0x000ACDEB
	public bool IsPlayAllowed
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700036F RID: 879
	// (get) Token: 0x06001CF3 RID: 7411 RVA: 0x000AEBF4 File Offset: 0x000ACDF4
	// (set) Token: 0x06001CF4 RID: 7412 RVA: 0x000AEBFC File Offset: 0x000ACDFC
	public float DistanceFromDeadWindow
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000370 RID: 880
	// (get) Token: 0x06001CF5 RID: 7413 RVA: 0x000AEC05 File Offset: 0x000ACE05
	// (set) Token: 0x06001CF6 RID: 7414 RVA: 0x000AEC0D File Offset: 0x000ACE0D
	public bool IsPlayerInTraderStation
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x06001CF7 RID: 7415 RVA: 0x000AEC16 File Offset: 0x000ACE16
	[PublicizedFrom(EAccessModifier.Private)]
	public DynamicMusicManager()
	{
		this.UpdateConditions = default(DMSUpdateConditions);
		this.UpdateConditions.IsDMSEnabled = GamePrefs.GetBool(EnumGamePrefs.OptionsDynamicMusicEnabled);
		this.UpdateConditions.IsGameUnPaused = true;
	}

	// Token: 0x06001CF8 RID: 7416 RVA: 0x000AEC4C File Offset: 0x000ACE4C
	public static void Init(EntityPlayerLocal _epLocal)
	{
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Initializing Dynamic Music System");
		_epLocal.DynamicMusicManager = new DynamicMusicManager();
		GamePrefs.AddChangeListener(_epLocal.DynamicMusicManager);
		_epLocal.DynamicMusicManager.PrimaryLocalPlayer = _epLocal;
		DynamicMusicManager.Random = GameRandomManager.Instance.CreateGameRandom();
		ThreatLevelTracker.Init(_epLocal.DynamicMusicManager);
		FrequencyManager.Init(_epLocal.DynamicMusicManager);
		StreamerMaster.Init(_epLocal.DynamicMusicManager);
		TransitionManager.Init(_epLocal.DynamicMusicManager);
		_epLocal.DynamicMusicManager.UpdateConditions.IsDMSInitialized = true;
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Finished initializing Dynamic Music System");
	}

	// Token: 0x06001CF9 RID: 7417 RVA: 0x000AECE8 File Offset: 0x000ACEE8
	public void Tick()
	{
		if (this.UpdateConditions.CanUpdate)
		{
			if (StreamerMaster.currentStreamer != null)
			{
				this.IsMusicPlayingThisTick = StreamerMaster.currentStreamer.IsPlaying;
			}
			if (this.IsAfterDusk)
			{
				this.IsInDeadWindow = !(this.IsPlayAllowed = this.IsAfterDuskWindow);
				this.DistanceFromDeadWindow = (float)GamePrefs.GetInt(EnumGamePrefs.DayNightLength) - SkyManager.GetTimeOfDayAsMinutes() + SkyManager.GetDawnTimeAsMinutes();
			}
			else if (this.IsAfterDawn)
			{
				if (this.IsAfterDawnWindow)
				{
					this.DistanceFromDeadWindow = Utils.FastMax(SkyManager.GetDuskTimeAsMinutes() - DynamicMusicManager.deadWindow - SkyManager.GetTimeOfDayAsMinutes(), 0f);
					if (this.IsBeforeDuskPlayBan)
					{
						this.IsInDeadWindow = false;
						this.IsPlayAllowed = true;
					}
					else
					{
						this.IsPlayAllowed = false;
						this.IsInDeadWindow = this.DistanceFromDeadWindow == 0f;
					}
				}
			}
			else
			{
				this.DistanceFromDeadWindow = Utils.FastMax(SkyManager.GetDawnTimeAsMinutes() - DynamicMusicManager.deadWindow - SkyManager.GetTimeOfDayAsMinutes(), 0f);
				if (this.IsBeforeDawnPlayBan)
				{
					this.IsPlayAllowed = true;
					this.IsInDeadWindow = false;
				}
				else
				{
					this.IsPlayAllowed = false;
					this.IsInDeadWindow = this.DistanceFromDeadWindow == 0f;
				}
			}
			this.IsPlayerInTraderStation = this.IsPrimaryPlayerInTraderStation();
			this.ThreatLevelTracker.Tick();
			this.FrequencyManager.Tick();
			this.TransitionManager.Tick();
			this.StreamerMaster.Tick();
			this.WasMusicPlayingLastTick = this.IsMusicPlayingThisTick;
		}
	}

	// Token: 0x06001CFA RID: 7418 RVA: 0x000AEE5A File Offset: 0x000AD05A
	public void CleanUpDynamicMembers()
	{
		if (this.StreamerMaster != null)
		{
			this.StreamerMaster.Cleanup();
		}
		this.UpdateConditions.IsDMSInitialized = false;
	}

	// Token: 0x06001CFB RID: 7419 RVA: 0x000AEE7B File Offset: 0x000AD07B
	public static void Cleanup()
	{
		MusicGroup.Cleanup();
		ConfigSet.Cleanup();
	}

	// Token: 0x06001CFC RID: 7420 RVA: 0x000AEE88 File Offset: 0x000AD088
	public void Event(MinEventTypes _eventType, MinEventParams _eventParms)
	{
		if (_eventType <= MinEventTypes.onSelfDied)
		{
			switch (_eventType)
			{
			case MinEventTypes.onOtherDamagedSelf:
				this.ThreatLevelTracker.Event(_eventType, _eventParms);
				return;
			case MinEventTypes.onOtherAttackedSelf:
				this.ThreatLevelTracker.Event(_eventType, _eventParms);
				return;
			case MinEventTypes.onOtherHealedSelf:
				break;
			case MinEventTypes.onSelfDamagedOther:
				this.ThreatLevelTracker.Event(_eventType, _eventParms);
				return;
			case MinEventTypes.onSelfAttackedOther:
				this.ThreatLevelTracker.Event(_eventType, _eventParms);
				return;
			default:
				if (_eventType != MinEventTypes.onSelfDied)
				{
					return;
				}
				Log.Out("DMS Died!");
				this.UpdateConditions.DoesPlayerExist = false;
				return;
			}
		}
		else
		{
			switch (_eventType)
			{
			case MinEventTypes.onSelfRespawn:
				Log.Out("DMS Respawn!");
				this.UpdateConditions.DoesPlayerExist = true;
				return;
			case MinEventTypes.onSelfLeaveGame:
				Log.Out("DMS Left Game!");
				return;
			case MinEventTypes.onSelfEnteredGame:
				Log.Out("DMS Entered Game!");
				this.UpdateConditions.DoesPlayerExist = true;
				break;
			default:
				if (_eventType != MinEventTypes.onSelfEnteredBiome)
				{
					return;
				}
				break;
			}
		}
	}

	// Token: 0x06001CFD RID: 7421 RVA: 0x000AEF66 File Offset: 0x000AD166
	public void OnPlayerDeath()
	{
		this.StreamerMaster.Stop();
	}

	// Token: 0x06001CFE RID: 7422 RVA: 0x000AEF73 File Offset: 0x000AD173
	public void OnPlayerFirstSpawned()
	{
		this.FrequencyManager.OnPlayerFirstSpawned();
	}

	// Token: 0x06001CFF RID: 7423 RVA: 0x000AEF80 File Offset: 0x000AD180
	public void Pause()
	{
		this.UpdateConditions.IsGameUnPaused = false;
		this.StreamerMaster.Pause();
		this.FrequencyManager.OnPause();
	}

	// Token: 0x06001D00 RID: 7424 RVA: 0x000AEFA4 File Offset: 0x000AD1A4
	public void UnPause()
	{
		this.UpdateConditions.IsGameUnPaused = true;
		this.StreamerMaster.UnPause();
		this.FrequencyManager.OnUnPause();
	}

	// Token: 0x06001D01 RID: 7425 RVA: 0x000AEFC8 File Offset: 0x000AD1C8
	[PublicizedFrom(EAccessModifier.Private)]
	public bool IsPrimaryPlayerInTraderStation()
	{
		return GameManager.Instance.World.IsWithinTraderArea(this.PrimaryLocalPlayer.GetBlockPosition());
	}

	// Token: 0x06001D02 RID: 7426 RVA: 0x000AEFE4 File Offset: 0x000AD1E4
	public bool IsInDawnOrDuskRange(float _dawnOrDuskTime, float _currentTime)
	{
		return this.DistanceFromDawnOrDusk(_dawnOrDuskTime, _currentTime) <= DynamicMusicManager.deadWindow;
	}

	// Token: 0x06001D03 RID: 7427 RVA: 0x000AEFF8 File Offset: 0x000AD1F8
	public float DistanceFromDawnOrDusk(float _dawnOrDuskTime, float _currentTime)
	{
		return Math.Abs(_dawnOrDuskTime - _currentTime);
	}

	// Token: 0x06001D04 RID: 7428 RVA: 0x000AF004 File Offset: 0x000AD204
	[PublicizedFrom(EAccessModifier.Private)]
	public void IGamePrefsChangedListener.OnGamePrefChanged(EnumGamePrefs _enum)
	{
		if (_enum == EnumGamePrefs.OptionsDynamicMusicEnabled && !(this.UpdateConditions.IsDMSEnabled = GamePrefs.GetBool(EnumGamePrefs.OptionsDynamicMusicEnabled)))
		{
			this.StreamerMaster.Stop();
		}
	}

	// Token: 0x17000371 RID: 881
	// (get) Token: 0x06001D05 RID: 7429 RVA: 0x000AF03E File Offset: 0x000AD23E
	public float TimeToNextDayEvent
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return (SkyManager.IsDark() ? SkyManager.GetDawnTimeAsMinutes() : SkyManager.GetDuskTimeAsMinutes()) - SkyManager.GetTimeOfDayAsMinutes();
		}
	}

	// Token: 0x040012E8 RID: 4840
	public EntityPlayerLocal PrimaryLocalPlayer;

	// Token: 0x040012E9 RID: 4841
	public ThreatLevelTracker ThreatLevelTracker;

	// Token: 0x040012EA RID: 4842
	public FrequencyManager FrequencyManager;

	// Token: 0x040012EB RID: 4843
	public TransitionManager TransitionManager;

	// Token: 0x040012EC RID: 4844
	public StreamerMaster StreamerMaster;

	// Token: 0x040012ED RID: 4845
	public bool IsMusicPlayingThisTick;

	// Token: 0x040012EE RID: 4846
	public bool WasMusicPlayingLastTick;

	// Token: 0x040012EF RID: 4847
	public static readonly float PlayBanThreshold = 1f;

	// Token: 0x040012F0 RID: 4848
	public static readonly float deadWindow = 0.16666667f;

	// Token: 0x040012F1 RID: 4849
	public static GameRandom Random;

	// Token: 0x040012F2 RID: 4850
	public DMSUpdateConditions UpdateConditions;
}
