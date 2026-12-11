using System;
using System.IO;
using PrefabVolumes;
using UnityEngine;

// Token: 0x02000C05 RID: 3077
public class WallVolume
{
	// Token: 0x06005C4D RID: 23629 RVA: 0x00240ECB File Offset: 0x0023F0CB
	public static WallVolume Create(PrefabWallVolume psv, Vector3i _boxMin, Vector3i _boxMax)
	{
		WallVolume wallVolume = new WallVolume();
		wallVolume.SetMinMax(_boxMin, _boxMax);
		wallVolume.AddToPrefabInstance();
		return wallVolume;
	}

	// Token: 0x06005C4E RID: 23630 RVA: 0x00240EE4 File Offset: 0x0023F0E4
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetMinMax(Vector3i _boxMin, Vector3i _boxMax)
	{
		this.BoxMin = _boxMin;
		this.BoxMax = _boxMax;
		this.Center = (this.BoxMin + this.BoxMax).ToVector3() * 0.5f;
	}

	// Token: 0x170009C0 RID: 2496
	// (get) Token: 0x06005C4F RID: 23631 RVA: 0x00240F28 File Offset: 0x0023F128
	public PrefabInstance PrefabInstance
	{
		get
		{
			return this.prefabInstance;
		}
	}

	// Token: 0x06005C50 RID: 23632 RVA: 0x00240F30 File Offset: 0x0023F130
	public bool AddToPrefabInstance()
	{
		this.prefabInstance = GameManager.Instance.World.ChunkCache.ChunkProvider.GetDynamicPrefabDecorator().FindVolumeOwner(PrefabVolumeAbs.EVolumeType.Wall, this.BoxMin, this.BoxMax);
		if (this.prefabInstance != null)
		{
			this.prefabInstance.AddWallVolume(this);
			return true;
		}
		return false;
	}

	// Token: 0x06005C51 RID: 23633 RVA: 0x00240F88 File Offset: 0x0023F188
	public static WallVolume Read(BinaryReader _br)
	{
		WallVolume wallVolume = new WallVolume();
		_br.ReadByte();
		wallVolume.SetMinMax(new Vector3i(_br.ReadInt32(), _br.ReadInt32(), _br.ReadInt32()), new Vector3i(_br.ReadInt32(), _br.ReadInt32(), _br.ReadInt32()));
		return wallVolume;
	}

	// Token: 0x06005C52 RID: 23634 RVA: 0x00240FD8 File Offset: 0x0023F1D8
	public void Write(BinaryWriter _bw)
	{
		_bw.Write(1);
		_bw.Write(this.BoxMin.x);
		_bw.Write(this.BoxMin.y);
		_bw.Write(this.BoxMin.z);
		_bw.Write(this.BoxMax.x);
		_bw.Write(this.BoxMax.y);
		_bw.Write(this.BoxMax.z);
	}

	// Token: 0x040047FC RID: 18428
	public const int BinarySize = 25;

	// Token: 0x040047FD RID: 18429
	[PublicizedFrom(EAccessModifier.Private)]
	public const byte VERSION = 1;

	// Token: 0x040047FE RID: 18430
	[PublicizedFrom(EAccessModifier.Private)]
	public PrefabInstance prefabInstance;

	// Token: 0x040047FF RID: 18431
	public Vector3i BoxMin;

	// Token: 0x04004800 RID: 18432
	public Vector3i BoxMax;

	// Token: 0x04004801 RID: 18433
	public Vector3 Center;
}
