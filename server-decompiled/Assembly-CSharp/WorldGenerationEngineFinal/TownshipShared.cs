using System;

namespace WorldGenerationEngineFinal
{
	// Token: 0x020017A7 RID: 6055
	public class TownshipShared
	{
		// Token: 0x0600BBCD RID: 48077 RVA: 0x004579E4 File Offset: 0x00455BE4
		public TownshipShared(WorldBuilder _worldBuilder)
		{
			this.worldBuilder = _worldBuilder;
		}

		// Token: 0x04008C4B RID: 35915
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly WorldBuilder worldBuilder;

		// Token: 0x04008C4C RID: 35916
		public int NextId;

		// Token: 0x04008C4D RID: 35917
		public readonly Vector2i[] dir4way = new Vector2i[]
		{
			new Vector2i(0, 1),
			new Vector2i(1, 0),
			new Vector2i(0, -1),
			new Vector2i(-1, 0)
		};
	}
}
