using System;
using System.Collections.Generic;
using MusicUtils.Enums;

namespace DynamicMusic
{
	// Token: 0x02001A94 RID: 6804
	public abstract class AbstractFilter : IFilter<SectionType>
	{
		// Token: 0x0600CE05 RID: 52741
		public abstract List<SectionType> Filter(List<SectionType> _list);

		// Token: 0x0600CE06 RID: 52742 RVA: 0x0000640C File Offset: 0x0000460C
		[PublicizedFrom(EAccessModifier.Protected)]
		public AbstractFilter()
		{
		}
	}
}
