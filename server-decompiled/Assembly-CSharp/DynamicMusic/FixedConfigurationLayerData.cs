using System;
using System.Collections.Generic;
using MusicUtils.Enums;
using UnityEngine.Scripting;

namespace DynamicMusic
{
	// Token: 0x02001AAE RID: 6830
	[Preserve]
	public class FixedConfigurationLayerData : ICountable
	{
		// Token: 0x0600CEB4 RID: 52916 RVA: 0x004B2F96 File Offset: 0x004B1196
		public FixedConfigurationLayerData()
		{
			this.LayerInstances = new List<List<PlacementType>>();
		}

		// Token: 0x170019EC RID: 6636
		// (get) Token: 0x0600CEB5 RID: 52917 RVA: 0x004B2FA9 File Offset: 0x004B11A9
		public int Count
		{
			get
			{
				return this.LayerInstances.Count;
			}
		}

		// Token: 0x0600CEB6 RID: 52918 RVA: 0x004B2FB6 File Offset: 0x004B11B6
		public void Add(List<PlacementType> _list)
		{
			this.LayerInstances.Add(_list);
		}

		// Token: 0x04009D0C RID: 40204
		public List<List<PlacementType>> LayerInstances;
	}
}
