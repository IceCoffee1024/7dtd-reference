using System;
using System.Collections.Generic;
using UnityEngine;

namespace WorldGenerationEngineFinal
{
	// Token: 0x020017AF RID: 6063
	public static class WorldBuilderConstants
	{
		// Token: 0x04008C72 RID: 35954
		public static readonly Color32 forestCol = new Color32(0, 64, 0, byte.MaxValue);

		// Token: 0x04008C73 RID: 35955
		public static readonly Color32 burntForestCol = new Color32(186, 0, byte.MaxValue, byte.MaxValue);

		// Token: 0x04008C74 RID: 35956
		public static readonly Color32 desertCol = new Color32(byte.MaxValue, 228, 119, byte.MaxValue);

		// Token: 0x04008C75 RID: 35957
		public static readonly Color32 snowCol = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		// Token: 0x04008C76 RID: 35958
		public static readonly Color32 wastelandCol = new Color32(byte.MaxValue, 168, 0, byte.MaxValue);

		// Token: 0x04008C77 RID: 35959
		public static readonly Color32 waterCol = new Color32(0, 0, 100, byte.MaxValue);

		// Token: 0x04008C78 RID: 35960
		public static readonly List<Color32> biomeColorList = new List<Color32>
		{
			WorldBuilderConstants.forestCol,
			WorldBuilderConstants.burntForestCol,
			WorldBuilderConstants.desertCol,
			WorldBuilderConstants.snowCol,
			WorldBuilderConstants.wastelandCol
		};

		// Token: 0x04008C79 RID: 35961
		public const int ForestBiomeWeightDefault = 13;

		// Token: 0x04008C7A RID: 35962
		public const int BurntForestBiomeWeightDefault = 18;

		// Token: 0x04008C7B RID: 35963
		public const int DesertBiomeWeightDefault = 22;

		// Token: 0x04008C7C RID: 35964
		public const int SnowBiomeWeightDefault = 23;

		// Token: 0x04008C7D RID: 35965
		public const int WastelandBiomeWeightDefault = 24;

		// Token: 0x04008C7E RID: 35966
		public static readonly int[] BiomeWeightDefaults = new int[] { 13, 18, 22, 23, 24 };

		// Token: 0x04008C7F RID: 35967
		public const int PlainsWeightDefault = 4;

		// Token: 0x04008C80 RID: 35968
		public const int HillsWeightDefault = 4;

		// Token: 0x04008C81 RID: 35969
		public const int MountainsWeightDefault = 2;
	}
}
