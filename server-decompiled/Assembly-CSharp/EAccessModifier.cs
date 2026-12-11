using System;
using System.Runtime.InteropServices;

// Token: 0x02001E1E RID: 7710
[StructLayout(LayoutKind.Auto, CharSet = CharSet.Auto)]
public enum EAccessModifier
{
	// Token: 0x0400AFC3 RID: 44995
	Unknown,
	// Token: 0x0400AFC4 RID: 44996
	Public,
	// Token: 0x0400AFC5 RID: 44997
	Private,
	// Token: 0x0400AFC6 RID: 44998
	Protected,
	// Token: 0x0400AFC7 RID: 44999
	Internal,
	// Token: 0x0400AFC8 RID: 45000
	ProtectedInternal,
	// Token: 0x0400AFC9 RID: 45001
	PrivateProtected
}
