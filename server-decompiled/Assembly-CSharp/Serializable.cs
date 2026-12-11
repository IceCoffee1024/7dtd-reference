using System;

// Token: 0x020012FE RID: 4862
public interface Serializable
{
	// Token: 0x060099AE RID: 39342
	byte[] Serialize();

	// Token: 0x1700125F RID: 4703
	// (get) Token: 0x060099AF RID: 39343
	// (set) Token: 0x060099B0 RID: 39344
	bool IsDirty { get; set; }
}
