using System;
using UnityEngine.Scripting;

// Token: 0x0200046C RID: 1132
[Preserve]
public static class EnumEntityStunTypeExtensions
{
	// Token: 0x0600221A RID: 8730 RVA: 0x000CE60B File Offset: 0x000CC80B
	public static bool CanMove(this EnumEntityStunType type)
	{
		return type == EnumEntityStunType.None;
	}
}
