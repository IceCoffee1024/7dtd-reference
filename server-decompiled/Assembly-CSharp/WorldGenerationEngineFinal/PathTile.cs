using System;

namespace WorldGenerationEngineFinal
{
	// Token: 0x02001783 RID: 6019
	public struct PathTile
	{
		// Token: 0x04008B93 RID: 35731
		public PathTile.PathTileStates TileState;

		// Token: 0x02001784 RID: 6020
		public enum PathTileStates : byte
		{
			// Token: 0x04008B95 RID: 35733
			Free,
			// Token: 0x04008B96 RID: 35734
			Blocked,
			// Token: 0x04008B97 RID: 35735
			Highway,
			// Token: 0x04008B98 RID: 35736
			Country
		}
	}
}
