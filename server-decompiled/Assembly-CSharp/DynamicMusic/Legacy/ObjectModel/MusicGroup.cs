using System;
using System.Collections.Generic;
using MusicUtils.Enums;

namespace DynamicMusic.Legacy.ObjectModel
{
	// Token: 0x02001B0A RID: 6922
	public class MusicGroup : EnumDictionary<ThreatLevelLegacyType, ThreatLevel>
	{
		// Token: 0x0600D082 RID: 53378 RVA: 0x004B7970 File Offset: 0x004B5B70
		public MusicGroup(int _sampleRate, byte _hbLength)
		{
			this.SampleRate = _sampleRate;
			this.HBLength = _hbLength;
			this.ConfigIDs = new List<int>();
		}

		// Token: 0x0600D083 RID: 53379 RVA: 0x004B7991 File Offset: 0x004B5B91
		public static void InitStatic()
		{
			MusicGroup.AllGroups = new List<MusicGroup>();
		}

		// Token: 0x0600D084 RID: 53380 RVA: 0x004B799D File Offset: 0x004B5B9D
		public static void Cleanup()
		{
			if (MusicGroup.AllGroups != null)
			{
				MusicGroup.AllGroups.Clear();
			}
		}

		// Token: 0x04009DE8 RID: 40424
		public static List<MusicGroup> AllGroups;

		// Token: 0x04009DE9 RID: 40425
		public List<int> ConfigIDs;

		// Token: 0x04009DEA RID: 40426
		public readonly int SampleRate;

		// Token: 0x04009DEB RID: 40427
		public readonly byte HBLength;
	}
}
