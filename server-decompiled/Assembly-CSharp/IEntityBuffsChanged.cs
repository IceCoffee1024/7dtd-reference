using System;

// Token: 0x020001CE RID: 462
public interface IEntityBuffsChanged
{
	// Token: 0x06000E46 RID: 3654
	void EntityBuffAdded(BuffValue _buff);

	// Token: 0x06000E47 RID: 3655
	void EntityBuffRemoved(BuffValue _buff);
}
