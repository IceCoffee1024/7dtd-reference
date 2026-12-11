using System;
using MusicUtils.Enums;

namespace DynamicMusic
{
	// Token: 0x02001AAB RID: 6827
	public class LayerState : ICountable
	{
		// Token: 0x170019E9 RID: 6633
		// (get) Token: 0x0600CEA6 RID: 52902 RVA: 0x0001FF61 File Offset: 0x0001E161
		public int Count
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0600CEA7 RID: 52903 RVA: 0x004B2D3F File Offset: 0x004B0F3F
		public LayerState(Func<float, LayerStateType> _getFunc)
		{
			this.Get = _getFunc;
		}

		// Token: 0x04009D09 RID: 40201
		public readonly Func<float, LayerStateType> Get;
	}
}
