using System;

namespace Platform
{
	// Token: 0x02001C04 RID: 7172
	public struct PlayerInteraction
	{
		// Token: 0x0600D5EE RID: 54766 RVA: 0x004D2DBD File Offset: 0x004D0FBD
		public PlayerInteraction(PlayerData _playerData, PlayerInteractionType _type)
		{
			this.PlayerData = _playerData;
			this.Type = _type;
		}

		// Token: 0x0400A2F8 RID: 41720
		public PlayerData PlayerData;

		// Token: 0x0400A2F9 RID: 41721
		public PlayerInteractionType Type;
	}
}
