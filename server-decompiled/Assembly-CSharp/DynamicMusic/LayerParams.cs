using System;

namespace DynamicMusic
{
	// Token: 0x02001ABE RID: 6846
	public class LayerParams
	{
		// Token: 0x0600CF09 RID: 53001 RVA: 0x004B3F72 File Offset: 0x004B2172
		public LayerParams(float _volume, float _mix)
		{
			this.Volume = _volume;
			this.Mix = _mix;
		}

		// Token: 0x04009D3D RID: 40253
		public float Volume;

		// Token: 0x04009D3E RID: 40254
		public float Mix;
	}
}
