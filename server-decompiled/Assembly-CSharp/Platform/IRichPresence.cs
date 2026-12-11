using System;

namespace Platform
{
	// Token: 0x02001C12 RID: 7186
	public interface IRichPresence
	{
		// Token: 0x0600D621 RID: 54817
		void Init(IPlatform _owner);

		// Token: 0x0600D622 RID: 54818
		void UpdateRichPresence(IRichPresence.PresenceStates _state);

		// Token: 0x02001C13 RID: 7187
		public enum PresenceStates
		{
			// Token: 0x0400A308 RID: 41736
			Menu,
			// Token: 0x0400A309 RID: 41737
			Loading,
			// Token: 0x0400A30A RID: 41738
			Connecting,
			// Token: 0x0400A30B RID: 41739
			InGame
		}
	}
}
