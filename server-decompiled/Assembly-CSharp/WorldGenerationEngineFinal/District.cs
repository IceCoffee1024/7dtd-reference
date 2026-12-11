using System;
using System.Collections.Generic;
using UnityEngine;

namespace WorldGenerationEngineFinal
{
	// Token: 0x02001762 RID: 5986
	public class District
	{
		// Token: 0x0600BA2D RID: 47661 RVA: 0x0044AE93 File Offset: 0x00449093
		public District()
		{
		}

		// Token: 0x0600BA2E RID: 47662 RVA: 0x0044AEB4 File Offset: 0x004490B4
		public District(District _other)
		{
			this.name = _other.name;
			this.prefabName = _other.prefabName;
			this.tag = _other.tag;
			this.townships = _other.townships;
			this.weight = _other.weight;
			this.preview_color = _other.preview_color;
			this.avoidedNeighborDistricts = _other.avoidedNeighborDistricts;
			this.Init();
		}

		// Token: 0x0600BA2F RID: 47663 RVA: 0x0044AF38 File Offset: 0x00449138
		public void Init()
		{
			this.type = District.Type.None;
			if (this.name.EndsWith("commercial"))
			{
				this.type = District.Type.Commercial;
				this.spawnOrder = 1f;
				return;
			}
			if (this.name.EndsWith("downtown"))
			{
				this.type = District.Type.Downtown;
				this.spawnOrder = 99f;
				return;
			}
			if (this.name.EndsWith("gateway"))
			{
				this.type = District.Type.Gateway;
				return;
			}
			if (this.name.EndsWith("industrial"))
			{
				this.type = District.Type.Industrial;
				return;
			}
			if (this.name.EndsWith("residential"))
			{
				this.type = District.Type.Residential;
				this.spawnOrder = -1f;
				return;
			}
			if (this.name.EndsWith("rural"))
			{
				this.type = District.Type.Rural;
			}
		}

		// Token: 0x04008B1D RID: 35613
		public string name;

		// Token: 0x04008B1E RID: 35614
		public string prefabName;

		// Token: 0x04008B1F RID: 35615
		public District.Type type;

		// Token: 0x04008B20 RID: 35616
		public FastTags<TagGroup.Poi> tag;

		// Token: 0x04008B21 RID: 35617
		public FastTags<TagGroup.Poi> townships;

		// Token: 0x04008B22 RID: 35618
		public float weight = 0.5f;

		// Token: 0x04008B23 RID: 35619
		public float spawnOrder;

		// Token: 0x04008B24 RID: 35620
		public Color preview_color;

		// Token: 0x04008B25 RID: 35621
		public bool spawnCustomSizePrefabs;

		// Token: 0x04008B26 RID: 35622
		public List<string> avoidedNeighborDistricts = new List<string>();

		// Token: 0x02001763 RID: 5987
		public enum Type
		{
			// Token: 0x04008B28 RID: 35624
			None,
			// Token: 0x04008B29 RID: 35625
			Commercial,
			// Token: 0x04008B2A RID: 35626
			Downtown,
			// Token: 0x04008B2B RID: 35627
			Gateway,
			// Token: 0x04008B2C RID: 35628
			Industrial,
			// Token: 0x04008B2D RID: 35629
			Residential,
			// Token: 0x04008B2E RID: 35630
			Rural
		}
	}
}
