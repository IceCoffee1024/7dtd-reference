using System;

namespace DynamicMusic
{
	// Token: 0x02001AF6 RID: 6902
	public interface IThreatLevelTracker : ICleanable
	{
		// Token: 0x17001A2B RID: 6699
		// (get) Token: 0x0600CFE1 RID: 53217
		IThreatLevel ThreatLevel { get; }

		// Token: 0x0600CFE2 RID: 53218
		void Update(EntityPlayerLocal _player);
	}
}
