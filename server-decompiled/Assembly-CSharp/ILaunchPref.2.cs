using System;

// Token: 0x02001279 RID: 4729
public interface ILaunchPref<out T> : ILaunchPref
{
	// Token: 0x17001209 RID: 4617
	// (get) Token: 0x06009626 RID: 38438
	T Value { get; }
}
