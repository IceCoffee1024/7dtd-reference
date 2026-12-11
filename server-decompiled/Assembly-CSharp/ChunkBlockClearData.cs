using System;
using System.Collections.Generic;

// Token: 0x02000B2B RID: 2859
public class ChunkBlockClearData : ChunkCustomData
{
	// Token: 0x06005599 RID: 21913 RVA: 0x0020E5DC File Offset: 0x0020C7DC
	public ChunkBlockClearData()
	{
	}

	// Token: 0x0600559A RID: 21914 RVA: 0x0020E5EF File Offset: 0x0020C7EF
	public ChunkBlockClearData(string _key, ulong _expiresInWorldTime, bool _isSavedToNetwork, World _world)
		: base(_key, _expiresInWorldTime, _isSavedToNetwork)
	{
		this.World = _world;
	}

	// Token: 0x0600559B RID: 21915 RVA: 0x0020E610 File Offset: 0x0020C810
	public override void OnRemove(Chunk chunk)
	{
		for (int i = this.BlockList.Count - 1; i >= 0; i--)
		{
			Vector3i vector3i = this.BlockList[i];
			chunk.SetBlock(this.World, vector3i.x, vector3i.y, vector3i.z, BlockValue.Air, true, true, false, false, -1);
		}
	}

	// Token: 0x040042A2 RID: 17058
	public List<Vector3i> BlockList = new List<Vector3i>();

	// Token: 0x040042A3 RID: 17059
	public World World;
}
