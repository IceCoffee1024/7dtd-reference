using System;
using System.Collections.Generic;

namespace WorldGenerationEngineFinal
{
	// Token: 0x020017AE RID: 6062
	public static class WorldBuilderStatic
	{
		// Token: 0x04008C6F RID: 35951
		public static readonly Dictionary<string, DynamicProperties> Properties = new Dictionary<string, DynamicProperties>();

		// Token: 0x04008C70 RID: 35952
		public static readonly Dictionary<string, Vector2i> WorldSizeMapper = new Dictionary<string, Vector2i>();

		// Token: 0x04008C71 RID: 35953
		public static readonly Dictionary<int, TownshipData> idToTownshipData = new Dictionary<int, TownshipData>();
	}
}
