using System;

// Token: 0x02001278 RID: 4728
public interface ILaunchPref
{
	// Token: 0x17001208 RID: 4616
	// (get) Token: 0x06009624 RID: 38436
	string Name { get; }

	// Token: 0x06009625 RID: 38437
	bool TrySet(string stringRepresentation);
}
