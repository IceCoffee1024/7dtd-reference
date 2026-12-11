using System;

// Token: 0x0200015A RID: 346
public class BlockTextureData
{
	// Token: 0x0600098B RID: 2443 RVA: 0x00041D5A File Offset: 0x0003FF5A
	public static void InitStatic()
	{
		BlockTextureData.list = new BlockTextureData[256];
	}

	// Token: 0x0600098C RID: 2444 RVA: 0x00041D6B File Offset: 0x0003FF6B
	public void Init()
	{
		BlockTextureData.list[this.ID] = this;
	}

	// Token: 0x0600098D RID: 2445 RVA: 0x00041D7A File Offset: 0x0003FF7A
	public static void Cleanup()
	{
		BlockTextureData.list = null;
	}

	// Token: 0x0600098E RID: 2446 RVA: 0x00041D84 File Offset: 0x0003FF84
	public static BlockTextureData GetDataByTextureID(int textureID)
	{
		for (int i = 0; i < BlockTextureData.list.Length; i++)
		{
			if (BlockTextureData.list[i] != null && (int)BlockTextureData.list[i].TextureID == textureID)
			{
				return BlockTextureData.list[i];
			}
		}
		return null;
	}

	// Token: 0x0600098F RID: 2447 RVA: 0x00041DC4 File Offset: 0x0003FFC4
	public bool GetLocked(EntityPlayerLocal player)
	{
		if (this.LockedByPerk != "")
		{
			ProgressionValue progressionValue = player.Progression.GetProgressionValue(this.LockedByPerk);
			if (progressionValue != null && progressionValue.CalculatedLevel(player) >= (int)this.RequiredLevel)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x040009CE RID: 2510
	public static BlockTextureData[] list;

	// Token: 0x040009CF RID: 2511
	public int ID;

	// Token: 0x040009D0 RID: 2512
	public ushort TextureID;

	// Token: 0x040009D1 RID: 2513
	public string Name;

	// Token: 0x040009D2 RID: 2514
	public string LocalizedName;

	// Token: 0x040009D3 RID: 2515
	public string Group;

	// Token: 0x040009D4 RID: 2516
	public ushort PaintCost;

	// Token: 0x040009D5 RID: 2517
	public bool Hidden;

	// Token: 0x040009D6 RID: 2518
	public byte SortIndex = byte.MaxValue;

	// Token: 0x040009D7 RID: 2519
	public string LockedByPerk = "";

	// Token: 0x040009D8 RID: 2520
	public ushort RequiredLevel;
}
