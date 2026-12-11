using System;
using System.Diagnostics;

// Token: 0x020014BA RID: 5306
public static class PreserveCheckPatch
{
	// Token: 0x0600A638 RID: 42552 RVA: 0x000027FC File Offset: 0x000009FC
	[Conditional("ENABLE_MONO")]
	public static void Enable()
	{
	}

	// Token: 0x0600A639 RID: 42553 RVA: 0x000027FC File Offset: 0x000009FC
	[Conditional("ENABLE_MONO")]
	public static void Disable()
	{
	}
}
