using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D08 RID: 3336
public class FlatArea
{
	// Token: 0x17000AB0 RID: 2736
	// (get) Token: 0x06006588 RID: 25992 RVA: 0x0027ED1E File Offset: 0x0027CF1E
	public int Height
	{
		get
		{
			return this.position.y;
		}
	}

	// Token: 0x17000AB1 RID: 2737
	// (get) Token: 0x06006589 RID: 25993 RVA: 0x0027ED2B File Offset: 0x0027CF2B
	public int MinX
	{
		get
		{
			return this.position.x;
		}
	}

	// Token: 0x17000AB2 RID: 2738
	// (get) Token: 0x0600658A RID: 25994 RVA: 0x0027ED38 File Offset: 0x0027CF38
	public int MaxX
	{
		get
		{
			return this.position.x + this.size - 1;
		}
	}

	// Token: 0x17000AB3 RID: 2739
	// (get) Token: 0x0600658B RID: 25995 RVA: 0x0027ED4E File Offset: 0x0027CF4E
	public int MinZ
	{
		get
		{
			return this.position.z;
		}
	}

	// Token: 0x17000AB4 RID: 2740
	// (get) Token: 0x0600658C RID: 25996 RVA: 0x0027ED5B File Offset: 0x0027CF5B
	public int MaxZ
	{
		get
		{
			return this.position.z + this.size - 1;
		}
	}

	// Token: 0x17000AB5 RID: 2741
	// (get) Token: 0x0600658D RID: 25997 RVA: 0x0027ED71 File Offset: 0x0027CF71
	public Vector3 Center
	{
		get
		{
			return this.position + new Vector3((float)(this.size / 2), 0f, (float)(this.size / 2));
		}
	}

	// Token: 0x0600658E RID: 25998 RVA: 0x0027ED9F File Offset: 0x0027CF9F
	public FlatArea(Vector3i _position, int _size)
	{
		this.position = _position;
		this.size = _size;
	}

	// Token: 0x0600658F RID: 25999 RVA: 0x0027EDB8 File Offset: 0x0027CFB8
	public bool IsValid(World world, BiomeFilterTypes biomeFilter = BiomeFilterTypes.AnyBiome, string[] biomeNames = null, ChunkProtectionLevel maxAllowedChunkProtectionLevel = ChunkProtectionLevel.NearLandClaim)
	{
		this.maxChunkProtectionLevel = ChunkProtectionLevel.None;
		int num = this.MinX >> 4 << 4;
		int num2 = this.MaxX >> 4 << 4;
		int num3 = this.MinZ >> 4 << 4;
		int num4 = this.MaxZ >> 4 << 4;
		for (int i = num; i <= num2; i += 16)
		{
			for (int j = num3; j <= num4; j += 16)
			{
				ChunkProtectionLevel chunkProtectionLevel = world.ChunkCache.ChunkProvider.GetChunkProtectionLevel(new Vector3i(i, this.position.y, j));
				if (chunkProtectionLevel > this.maxChunkProtectionLevel)
				{
					this.maxChunkProtectionLevel = chunkProtectionLevel;
				}
			}
		}
		if (this.maxChunkProtectionLevel > maxAllowedChunkProtectionLevel)
		{
			return false;
		}
		if (biomeFilter != BiomeFilterTypes.AnyBiome)
		{
			BiomeDefinition biomeInWorld = GameManager.Instance.World.GetBiomeInWorld((int)this.Center.x, (int)this.Center.z);
			if (biomeInWorld == null)
			{
				return false;
			}
			if (biomeFilter == BiomeFilterTypes.OnlyBiome)
			{
				if (biomeInWorld.m_sBiomeName != biomeNames[0])
				{
					return false;
				}
			}
			else if (biomeFilter == BiomeFilterTypes.ExcludeBiome)
			{
				bool flag = false;
				for (int k = 0; k < biomeNames.Length; k++)
				{
					if (biomeInWorld.m_sBiomeName == biomeNames[k])
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					return false;
				}
			}
			else if (biomeFilter == BiomeFilterTypes.SameBiome && biomeInWorld.m_sBiomeName != biomeNames[0])
			{
				return false;
			}
		}
		return !world.ChunkCache.ChunkProvider.GetDynamicPrefabDecorator().HasPrefabsAtXZ(this.MinX, this.MaxX, this.MinZ, this.MaxZ);
	}

	// Token: 0x06006590 RID: 26000 RVA: 0x0027EF22 File Offset: 0x0027D122
	public bool IsInArea(int _x, int _z)
	{
		return _x >= this.MinX && _x <= this.MaxX && _z >= this.MinZ && _z <= this.MaxZ;
	}

	// Token: 0x06006591 RID: 26001 RVA: 0x0027EF50 File Offset: 0x0027D150
	public List<Vector2i> GetPositions()
	{
		List<Vector2i> list = new List<Vector2i>();
		for (int i = this.MinX; i <= this.MaxX; i++)
		{
			for (int j = this.MinZ; j <= this.MaxZ; j++)
			{
				list.Add(new Vector2i(i, j));
			}
		}
		return list;
	}

	// Token: 0x06006592 RID: 26002 RVA: 0x0027EFA0 File Offset: 0x0027D1A0
	public Vector3 GetRandomPosition(float margin = 0f)
	{
		return new Vector3(global::UnityEngine.Random.Range((float)this.MinX + margin, (float)this.MaxX - margin + 1f), (float)this.Height, global::UnityEngine.Random.Range((float)this.MinZ + margin, (float)this.MaxZ - margin + 1f));
	}

	// Token: 0x06006593 RID: 26003 RVA: 0x0027EFF4 File Offset: 0x0027D1F4
	public override bool Equals(object obj)
	{
		FlatArea flatArea = obj as FlatArea;
		return flatArea != null && this.position == flatArea.position && this.size == flatArea.size;
	}

	// Token: 0x06006594 RID: 26004 RVA: 0x0001100B File Offset: 0x0000F20B
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	// Token: 0x04004F3E RID: 20286
	public Vector3i position;

	// Token: 0x04004F3F RID: 20287
	public int size;

	// Token: 0x04004F40 RID: 20288
	public ChunkProtectionLevel maxChunkProtectionLevel;
}
