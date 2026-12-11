using System;
using System.Collections.Generic;

namespace DynamicMusic
{
	// Token: 0x02001AE1 RID: 6881
	public interface IFilter<T>
	{
		// Token: 0x0600CFBF RID: 53183
		List<T> Filter(List<T> _list);
	}
}
