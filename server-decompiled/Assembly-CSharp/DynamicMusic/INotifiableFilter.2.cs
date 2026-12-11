using System;

namespace DynamicMusic
{
	// Token: 0x02001AEA RID: 6890
	public interface INotifiableFilter<T1, T2> : INotifiable<T1>, IFilter<T2>
	{
	}
}
