using System;
using UnityEngine;

namespace DynamicMusic.Legacy
{
	// Token: 0x02001B03 RID: 6915
	public class FrequencyManager
	{
		// Token: 0x17001A3E RID: 6718
		// (get) Token: 0x0600D024 RID: 53284 RVA: 0x004B65C4 File Offset: 0x004B47C4
		public float DailyTimePercentage
		{
			[PublicizedFrom(EAccessModifier.Private)]
			get
			{
				return GamePrefs.GetFloat(EnumGamePrefs.OptionsDynamicMusicDailyTime);
			}
		}

		// Token: 0x17001A3F RID: 6719
		// (get) Token: 0x0600D025 RID: 53285 RVA: 0x004B65D0 File Offset: 0x004B47D0
		public int MinutesPerDay
		{
			[PublicizedFrom(EAccessModifier.Private)]
			get
			{
				return GamePrefs.GetInt(EnumGamePrefs.DayNightLength);
			}
		}

		// Token: 0x17001A40 RID: 6720
		// (get) Token: 0x0600D026 RID: 53286 RVA: 0x004B65D9 File Offset: 0x004B47D9
		public bool IsMusicPlayingThisTick
		{
			[PublicizedFrom(EAccessModifier.Private)]
			get
			{
				return this.dynamicMusicManager.IsMusicPlayingThisTick;
			}
		}

		// Token: 0x17001A41 RID: 6721
		// (get) Token: 0x0600D027 RID: 53287 RVA: 0x004B65E6 File Offset: 0x004B47E6
		public bool MusicStarted
		{
			[PublicizedFrom(EAccessModifier.Private)]
			get
			{
				return this.dynamicMusicManager.MusicStarted;
			}
		}

		// Token: 0x17001A42 RID: 6722
		// (get) Token: 0x0600D028 RID: 53288 RVA: 0x004B65F3 File Offset: 0x004B47F3
		public bool MusicStopped
		{
			[PublicizedFrom(EAccessModifier.Private)]
			get
			{
				return this.dynamicMusicManager.MusicStopped;
			}
		}

		// Token: 0x17001A43 RID: 6723
		// (get) Token: 0x0600D029 RID: 53289 RVA: 0x004B6600 File Offset: 0x004B4800
		public bool IsMusicScheduled
		{
			[PublicizedFrom(EAccessModifier.Private)]
			get
			{
				return this.CanScheduleTrack && !this.IsInCoolDown;
			}
		}

		// Token: 0x17001A44 RID: 6724
		// (get) Token: 0x0600D02A RID: 53290 RVA: 0x004B6615 File Offset: 0x004B4815
		public bool DidDayChange
		{
			[PublicizedFrom(EAccessModifier.Private)]
			get
			{
				return this.currentDay != GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime);
			}
		}

		// Token: 0x17001A45 RID: 6725
		// (get) Token: 0x0600D02B RID: 53291 RVA: 0x004B6636 File Offset: 0x004B4836
		public float DailyTimeAllotted
		{
			[PublicizedFrom(EAccessModifier.Private)]
			get
			{
				return this.DailyTimePercentage * (float)this.MinutesPerDay;
			}
		}

		// Token: 0x17001A46 RID: 6726
		// (get) Token: 0x0600D02C RID: 53292 RVA: 0x004B6646 File Offset: 0x004B4846
		public bool HasExceededDailyAllotted
		{
			[PublicizedFrom(EAccessModifier.Private)]
			get
			{
				return this.DailyPlayTimeUsed >= this.DailyTimeAllotted;
			}
		}

		// Token: 0x17001A47 RID: 6727
		// (get) Token: 0x0600D02D RID: 53293 RVA: 0x004B6659 File Offset: 0x004B4859
		public float RealTimeInMinutes
		{
			get
			{
				return (float)(AudioSettings.dspTime / 60.0);
			}
		}

		// Token: 0x17001A48 RID: 6728
		// (get) Token: 0x0600D02E RID: 53294 RVA: 0x004B666B File Offset: 0x004B486B
		public bool IsInCoolDown
		{
			[PublicizedFrom(EAccessModifier.Private)]
			get
			{
				return this.RealTimeInMinutes < this.NextScheduleChance;
			}
		}

		// Token: 0x17001A49 RID: 6729
		// (get) Token: 0x0600D02F RID: 53295 RVA: 0x004B667B File Offset: 0x004B487B
		public float CoolDownTime
		{
			[PublicizedFrom(EAccessModifier.Private)]
			get
			{
				return DynamicMusicManager.Random.RandomRange(GamePrefs.GetFloat(EnumGamePrefs.OptionsPlayChanceFrequency) - 1f, GamePrefs.GetFloat(EnumGamePrefs.OptionsPlayChanceFrequency) + 1f);
			}
		}

		// Token: 0x17001A4A RID: 6730
		// (get) Token: 0x0600D030 RID: 53296 RVA: 0x004B66A7 File Offset: 0x004B48A7
		// (set) Token: 0x0600D031 RID: 53297 RVA: 0x004B66AF File Offset: 0x004B48AF
		public bool CanScheduleTrack
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x0600D032 RID: 53298 RVA: 0x004B66B8 File Offset: 0x004B48B8
		public static void Init(DynamicMusicManager _dynamicMusicManager)
		{
			_dynamicMusicManager.FrequencyManager = new FrequencyManager();
			_dynamicMusicManager.FrequencyManager.dynamicMusicManager = _dynamicMusicManager;
			_dynamicMusicManager.FrequencyManager.CanScheduleTrack = false;
			FrequencyManager.PlayChance = GamePrefs.GetFloat(EnumGamePrefs.OptionsPlayChanceProbability);
		}

		// Token: 0x0600D033 RID: 53299 RVA: 0x004B66EC File Offset: 0x004B48EC
		public void Tick()
		{
			this.CanScheduleTrack = !this.IsMusicPlayingThisTick && !this.IsInCoolDown && this.RollIsSuccessful;
			if (this.IsMusicPlayingThisTick)
			{
				this.RollIsSuccessful = false;
			}
			if (this.DidDayChange)
			{
				this.currentDay = GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime);
				this.DailyPlayTimeUsed = 0f;
				if (this.IsMusicPlayingThisTick)
				{
					this.musicStartTime = this.RealTimeInMinutes;
				}
				else if (!this.CanScheduleTrack)
				{
					this.StartCoolDown();
				}
			}
			if (this.dynamicMusicManager.MusicStarted)
			{
				this.OnMusicStarted();
				return;
			}
			if (this.dynamicMusicManager.MusicStopped)
			{
				this.OnMusicStopped();
				return;
			}
			if (this.HasExceededDailyAllotted || this.IsInCoolDown || this.IsMusicPlayingThisTick || this.dynamicMusicManager.IsAfterDusk || !this.dynamicMusicManager.IsAfterDawn)
			{
				return;
			}
			if (!(this.RollIsSuccessful = DynamicMusicManager.Random.RandomRange(1f) < FrequencyManager.PlayChance))
			{
				this.StartCoolDown();
			}
		}

		// Token: 0x0600D034 RID: 53300 RVA: 0x004B67FA File Offset: 0x004B49FA
		public void OnPlayerFirstSpawned()
		{
			this.StartCoolDown();
		}

		// Token: 0x0600D035 RID: 53301 RVA: 0x004B6802 File Offset: 0x004B4A02
		public void StartCoolDown()
		{
			this.CanScheduleTrack = false;
			this.NextScheduleChance = this.RealTimeInMinutes + this.CoolDownTime;
		}

		// Token: 0x0600D036 RID: 53302 RVA: 0x004B681E File Offset: 0x004B4A1E
		[PublicizedFrom(EAccessModifier.Private)]
		public void OnMusicStarted()
		{
			this.musicStartTime = this.RealTimeInMinutes;
		}

		// Token: 0x0600D037 RID: 53303 RVA: 0x004B682C File Offset: 0x004B4A2C
		[PublicizedFrom(EAccessModifier.Private)]
		public void OnMusicStopped()
		{
			this.DailyPlayTimeUsed += this.RealTimeInMinutes - this.musicStartTime - this.PauseTime;
			this.StartCoolDown();
			this.PauseTime = 0f;
		}

		// Token: 0x0600D038 RID: 53304 RVA: 0x004B6860 File Offset: 0x004B4A60
		public void OnPause()
		{
			this.pauseStart = this.RealTimeInMinutes;
		}

		// Token: 0x0600D039 RID: 53305 RVA: 0x004B6870 File Offset: 0x004B4A70
		public void OnUnPause()
		{
			this.pauseEnd = this.RealTimeInMinutes;
			this.PauseTime += this.pauseEnd - this.pauseStart;
			this.pauseEnd = (this.pauseStart = 0f);
		}

		// Token: 0x04009DB3 RID: 40371
		[PublicizedFrom(EAccessModifier.Private)]
		public DynamicMusicManager dynamicMusicManager;

		// Token: 0x04009DB4 RID: 40372
		[PublicizedFrom(EAccessModifier.Private)]
		public static float PlayChance;

		// Token: 0x04009DB5 RID: 40373
		[PublicizedFrom(EAccessModifier.Private)]
		public int currentDay;

		// Token: 0x04009DB6 RID: 40374
		[PublicizedFrom(EAccessModifier.Private)]
		public float musicStartTime;

		// Token: 0x04009DB7 RID: 40375
		public float DailyPlayTimeUsed;

		// Token: 0x04009DB8 RID: 40376
		public float NextScheduleChance;

		// Token: 0x04009DB9 RID: 40377
		public float PauseTime;

		// Token: 0x04009DBA RID: 40378
		[PublicizedFrom(EAccessModifier.Private)]
		public float pauseStart;

		// Token: 0x04009DBB RID: 40379
		[PublicizedFrom(EAccessModifier.Private)]
		public float pauseEnd;

		// Token: 0x04009DBC RID: 40380
		[PublicizedFrom(EAccessModifier.Private)]
		public bool RollIsSuccessful;
	}
}
