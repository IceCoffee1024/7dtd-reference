using System;

namespace DynamicMusic
{
	// Token: 0x02001AE8 RID: 6888
	public interface INotifiable<T>
	{
		// Token: 0x0600CFC8 RID: 53192
		void Notify(T _state);
	}
}
