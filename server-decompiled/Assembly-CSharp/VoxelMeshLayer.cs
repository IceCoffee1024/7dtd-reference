using System;
using System.Threading;
using UnityEngine;

// Token: 0x02000C03 RID: 3075
public class VoxelMeshLayer : IMemoryPoolableObject
{
	// Token: 0x06005C2B RID: 23595 RVA: 0x0023FBFC File Offset: 0x0023DDFC
	public VoxelMeshLayer()
	{
		this.idx = 0;
		this.meshes = new VoxelMesh[MeshDescription.meshes.Length];
		for (int i = 0; i < MeshDescription.meshes.Length; i++)
		{
			this.meshes[i] = VoxelMesh.Create(i, MeshDescription.meshes[i].meshType, 0);
		}
		Interlocked.Increment(ref VoxelMeshLayer.InstanceCount);
	}

	// Token: 0x06005C2C RID: 23596 RVA: 0x0023FC60 File Offset: 0x0023DE60
	public void Reset()
	{
		for (int i = 0; i < this.meshes.Length; i++)
		{
			this.meshes[i].ClearMesh();
		}
		if (this.pendingCopyOperations != 0)
		{
			Log.Error("Resetting VML with pendingCopyOperations");
		}
		this.pendingCopyOperations = 0;
	}

	// Token: 0x06005C2D RID: 23597 RVA: 0x0023FCA6 File Offset: 0x0023DEA6
	public void Cleanup()
	{
		if (this.cleanedUp)
		{
			return;
		}
		Interlocked.Decrement(ref VoxelMeshLayer.InstanceCount);
		this.cleanedUp = true;
	}

	// Token: 0x06005C2E RID: 23598 RVA: 0x0023FCC3 File Offset: 0x0023DEC3
	public static void StaticCleanup()
	{
		VoxelMeshLayer.InstanceCount = 0;
	}

	// Token: 0x06005C2F RID: 23599 RVA: 0x0023FCCC File Offset: 0x0023DECC
	[PublicizedFrom(EAccessModifier.Protected)]
	public ~VoxelMeshLayer()
	{
		if (!this.cleanedUp)
		{
			Log.Out(string.Format("VoxelMeshLayer {0} finalized without being cleaned up.", this.idx));
		}
	}

	// Token: 0x06005C30 RID: 23600 RVA: 0x0023FD18 File Offset: 0x0023DF18
	public void SizeToChunkDefaults()
	{
		for (int i = 0; i < this.meshes.Length; i++)
		{
			this.meshes[i].SizeToChunkDefaults(i);
		}
	}

	// Token: 0x06005C31 RID: 23601 RVA: 0x0023FD48 File Offset: 0x0023DF48
	public bool HasContent()
	{
		for (int i = 0; i < this.meshes.Length; i++)
		{
			if (this.meshes[i].Vertices.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005C32 RID: 23602 RVA: 0x0023FD80 File Offset: 0x0023DF80
	public int GetTris()
	{
		int num = 0;
		for (int i = 0; i < this.meshes.Length; i++)
		{
			num += this.meshes[i].Triangles;
		}
		return num;
	}

	// Token: 0x06005C33 RID: 23603 RVA: 0x0023FDB3 File Offset: 0x0023DFB3
	public int GetTrisInMesh(int _idx)
	{
		return this.meshes[_idx].Triangles;
	}

	// Token: 0x06005C34 RID: 23604 RVA: 0x0023FDC2 File Offset: 0x0023DFC2
	public int GetSizeOfMesh(int _idx)
	{
		return this.meshes[_idx].Size;
	}

	// Token: 0x06005C35 RID: 23605 RVA: 0x0023FDD1 File Offset: 0x0023DFD1
	[PublicizedFrom(EAccessModifier.Internal)]
	public int CopyToMesh(int _meshIdx, MeshFilter _mf, MeshRenderer _mr, int _lodLevel)
	{
		this.pendingCopyOperations++;
		return this.meshes[_meshIdx].CopyToMesh(_mf, _mr, _lodLevel, delegate
		{
			this.TryFree();
		});
	}

	// Token: 0x06005C36 RID: 23606 RVA: 0x0023FDFE File Offset: 0x0023DFFE
	[PublicizedFrom(EAccessModifier.Internal)]
	public void StartCopyMeshes()
	{
		if (this.pendingCopyOperations != 0)
		{
			Log.Error("StartCopyMeshes called with pendingCopyOperations != 0");
		}
		this.pendingCopyOperations++;
	}

	// Token: 0x06005C37 RID: 23607 RVA: 0x0023FE20 File Offset: 0x0023E020
	[PublicizedFrom(EAccessModifier.Internal)]
	public void EndCopyMeshes()
	{
		this.TryFree();
	}

	// Token: 0x06005C38 RID: 23608 RVA: 0x0023FE29 File Offset: 0x0023E029
	public bool TryFree()
	{
		this.pendingCopyOperations--;
		if (this.pendingCopyOperations > 0)
		{
			return false;
		}
		MemoryPools.poolVML.FreeSync(this);
		return true;
	}

	// Token: 0x040047DD RID: 18397
	public int idx;

	// Token: 0x040047DE RID: 18398
	public VoxelMesh[] meshes;

	// Token: 0x040047DF RID: 18399
	public static int InstanceCount;

	// Token: 0x040047E0 RID: 18400
	public int pendingCopyOperations;

	// Token: 0x040047E1 RID: 18401
	[PublicizedFrom(EAccessModifier.Private)]
	public bool cleanedUp;
}
