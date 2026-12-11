using System;
using System.Collections.Generic;

namespace WorldGenerationEngineFinal
{
	// Token: 0x020017D9 RID: 6105
	public class TownshipData
	{
		// Token: 0x0600BD02 RID: 48386 RVA: 0x0045FDB8 File Offset: 0x0045DFB8
		public TownshipData(string _name, int _id)
		{
			this.Name = _name;
			this.Id = _id;
			if (_name.EndsWith("roadside"))
			{
				this.Category = TownshipData.eCategory.Roadside;
			}
			else if (_name.EndsWith("rural"))
			{
				this.Category = TownshipData.eCategory.Rural;
			}
			else if (_name.EndsWith("wilderness"))
			{
				this.Category = TownshipData.eCategory.Wilderness;
			}
			WorldBuilderStatic.idToTownshipData[this.Id] = this;
		}

		// Token: 0x04008D8E RID: 36238
		public string Name;

		// Token: 0x04008D8F RID: 36239
		public int Id;

		// Token: 0x04008D90 RID: 36240
		public List<string> SpawnableTerrain = new List<string>();

		// Token: 0x04008D91 RID: 36241
		public bool SpawnCustomSizes;

		// Token: 0x04008D92 RID: 36242
		public bool SpawnTrader = true;

		// Token: 0x04008D93 RID: 36243
		public bool SpawnGateway = true;

		// Token: 0x04008D94 RID: 36244
		public string OutskirtDistrict;

		// Token: 0x04008D95 RID: 36245
		public float OutskirtDistrictPercent;

		// Token: 0x04008D96 RID: 36246
		public FastTags<TagGroup.Poi> Biomes;

		// Token: 0x04008D97 RID: 36247
		public readonly TownshipData.eCategory Category;

		// Token: 0x020017DA RID: 6106
		public enum eCategory
		{
			// Token: 0x04008D99 RID: 36249
			Normal,
			// Token: 0x04008D9A RID: 36250
			Roadside,
			// Token: 0x04008D9B RID: 36251
			Rural,
			// Token: 0x04008D9C RID: 36252
			Wilderness
		}
	}
}
