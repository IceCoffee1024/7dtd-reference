using System;
using System.Collections.Generic;
using MusicUtils.Enums;

namespace DynamicMusic
{
	// Token: 0x02001ADE RID: 6878
	public interface IConfiguration<T> : IConfiguration
	{
		// Token: 0x17001A1B RID: 6683
		// (get) Token: 0x0600CFBB RID: 53179
		Dictionary<LayerType, T> Layers { get; }
	}
}
