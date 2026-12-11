using System;
using System.Runtime.CompilerServices;

// Token: 0x02000BE9 RID: 3049
public static class TileAreaUtils
{
	// Token: 0x06005B68 RID: 23400 RVA: 0x00235D4C File Offset: 0x00233F4C
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint MakeKey(int _tileX, int _tileZ)
	{
		return (uint)((_tileX << 16) | (_tileZ & 65535));
	}

	// Token: 0x06005B69 RID: 23401 RVA: 0x00235D5A File Offset: 0x00233F5A
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int GetTileXPos(uint _key)
	{
		return (int)_key >> 16;
	}

	// Token: 0x06005B6A RID: 23402 RVA: 0x00235D60 File Offset: 0x00233F60
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int GetTileZPos(uint _key)
	{
		return (int)((short)_key);
	}
}
