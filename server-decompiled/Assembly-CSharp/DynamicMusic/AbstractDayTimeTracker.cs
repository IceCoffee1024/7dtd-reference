using System;
using MusicUtils.Enums;

namespace DynamicMusic
{
	// Token: 0x02001A92 RID: 6802
	public abstract class AbstractDayTimeTracker : AbstractFilter, IFilter<SectionType>
	{
		// Token: 0x0600CE02 RID: 52738
		[PublicizedFrom(EAccessModifier.Protected)]
		public abstract int GetCurrentDay();

		// Token: 0x0600CE03 RID: 52739
		[PublicizedFrom(EAccessModifier.Protected)]
		public abstract float GetCurrentTime();

		// Token: 0x0600CE04 RID: 52740 RVA: 0x004B1033 File Offset: 0x004AF233
		[PublicizedFrom(EAccessModifier.Protected)]
		public AbstractDayTimeTracker()
		{
		}

		// Token: 0x04009CA6 RID: 40102
		[PublicizedFrom(EAccessModifier.Protected)]
		public AbstractDayTimeTracker.DayPeriodType dayPeriod;

		// Token: 0x04009CA7 RID: 40103
		[PublicizedFrom(EAccessModifier.Protected)]
		public int currentDay;

		// Token: 0x04009CA8 RID: 40104
		[PublicizedFrom(EAccessModifier.Protected)]
		public float currentTime;

		// Token: 0x04009CA9 RID: 40105
		[PublicizedFrom(EAccessModifier.Protected)]
		public float dawnTime;

		// Token: 0x04009CAA RID: 40106
		[PublicizedFrom(EAccessModifier.Protected)]
		public float duskTime;

		// Token: 0x02001A93 RID: 6803
		[PublicizedFrom(EAccessModifier.Protected)]
		public enum DayPeriodType : byte
		{
			// Token: 0x04009CAC RID: 40108
			Morning,
			// Token: 0x04009CAD RID: 40109
			Day,
			// Token: 0x04009CAE RID: 40110
			Night,
			// Token: 0x04009CAF RID: 40111
			Dusk,
			// Token: 0x04009CB0 RID: 40112
			Dawn
		}
	}
}
