using System;
using System.Collections.Generic;
using MusicUtils.Enums;

namespace DynamicMusic
{
	// Token: 0x02001ADC RID: 6876
	public interface IConfigurable
	{
		// Token: 0x0600CFB7 RID: 53175
		void SetConfiguration(IList<PlacementType> _placements);
	}
}
