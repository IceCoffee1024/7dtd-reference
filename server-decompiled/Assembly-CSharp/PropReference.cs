using System;
using UnityEngine;

// Token: 0x02000194 RID: 404
public class PropReference : MonoBehaviour
{
	// Token: 0x170000EF RID: 239
	// (get) Token: 0x06000C3F RID: 3135 RVA: 0x0004C7B3 File Offset: 0x0004A9B3
	// (set) Token: 0x06000C40 RID: 3136 RVA: 0x0004C7C6 File Offset: 0x0004A9C6
	public Vector2i ChunkPos
	{
		get
		{
			return new Vector2i(this.ChunkX, this.ChunkZ);
		}
		set
		{
			this.ChunkX = value.x;
			this.ChunkZ = value.y;
		}
	}

	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x06000C41 RID: 3137 RVA: 0x0004C7E0 File Offset: 0x0004A9E0
	// (set) Token: 0x06000C42 RID: 3138 RVA: 0x0004C81B File Offset: 0x0004AA1B
	public PropRef PropRef
	{
		get
		{
			return new PropRef
			{
				ChunkPos = new Vector2i(this.ChunkX, this.ChunkZ),
				PropId = this.PropId
			};
		}
		set
		{
			this.ChunkX = value.ChunkPos.x;
			this.ChunkZ = value.ChunkPos.y;
			this.PropId = value.PropId;
		}
	}

	// Token: 0x06000C43 RID: 3139 RVA: 0x0004C84C File Offset: 0x0004AA4C
	public override string ToString()
	{
		return this.PropRef.ToString();
	}

	// Token: 0x04000B0D RID: 2829
	public int ChunkX;

	// Token: 0x04000B0E RID: 2830
	public int ChunkZ;

	// Token: 0x04000B0F RID: 2831
	public int PropId;
}
