using System;
using MusicUtils.Enums;
using UnityEngine.Scripting;

namespace DynamicMusic.Factories
{
	// Token: 0x02001B15 RID: 6933
	public static class Factory
	{
		// Token: 0x0600D0A8 RID: 53416 RVA: 0x004B81A2 File Offset: 0x004B63A2
		[Preserve]
		public static Conductor CreateConductor()
		{
			return new Conductor();
		}

		// Token: 0x0600D0A9 RID: 53417 RVA: 0x004B81A9 File Offset: 0x004B63A9
		[Preserve]
		public static ISectionSelector CreateSectionSelector()
		{
			return new SectionSelector();
		}

		// Token: 0x0600D0AA RID: 53418 RVA: 0x004B81B0 File Offset: 0x004B63B0
		[Preserve]
		public static IThreatLevel CreateThreatLevel()
		{
			return default(ThreatLevel);
		}

		// Token: 0x0600D0AB RID: 53419 RVA: 0x004B81CB File Offset: 0x004B63CB
		[Preserve]
		public static IFilter<SectionType> CreatePlayerTracker()
		{
			return new PlayerTracker();
		}

		// Token: 0x0600D0AC RID: 53420 RVA: 0x004B81D2 File Offset: 0x004B63D2
		[Preserve]
		public static DayTimeTracker CreateDayTimeTracker()
		{
			return new DayTimeTracker();
		}

		// Token: 0x0600D0AD RID: 53421 RVA: 0x004B81D9 File Offset: 0x004B63D9
		[Preserve]
		public static IMultiNotifiableFilter CreateMusicTimeTracker()
		{
			return new MusicTimeTracker();
		}

		// Token: 0x0600D0AE RID: 53422 RVA: 0x004B81E0 File Offset: 0x004B63E0
		[Preserve]
		public static ISection CreateSection<T>(SectionType _sectionType) where T : ISection, new()
		{
			T t = new T();
			t.Sect = _sectionType;
			t.Init();
			return t;
		}

		// Token: 0x0600D0AF RID: 53423 RVA: 0x004B8214 File Offset: 0x004B6414
		[Preserve]
		public static IConfiguration CreateConfiguration()
		{
			return new Configuration();
		}
	}
}
