using System;
using PrefabVolumes;
using UnityEngine.Scripting;

// Token: 0x020007D9 RID: 2009
[Preserve]
public class NetPackageEditorAddVolumeFromClient : NetPackage
{
	// Token: 0x06003B91 RID: 15249 RVA: 0x001802D8 File Offset: 0x0017E4D8
	public NetPackageEditorAddVolumeFromClient Setup(PrefabVolumeAbs.EVolumeType _volumeType, Vector3i _startPos, Vector3i _size)
	{
		this.addType = NetPackageEditorAddVolumeFromClient.EAddType.New;
		this.volumeType = _volumeType;
		this.startPos = _startPos;
		this.size = _size;
		return this;
	}

	// Token: 0x06003B92 RID: 15250 RVA: 0x001802F7 File Offset: 0x0017E4F7
	public NetPackageEditorAddVolumeFromClient Setup(PrefabVolumeAbs.EVolumeType _volumeType, int _prefabInstanceId, int _existingIndex, Vector3i _offset)
	{
		this.addType = NetPackageEditorAddVolumeFromClient.EAddType.Clone;
		this.volumeType = _volumeType;
		this.startPos = _offset;
		this.prefabInstanceId = _prefabInstanceId;
		this.existingIndex = _existingIndex;
		return this;
	}

	// Token: 0x17000650 RID: 1616
	// (get) Token: 0x06003B93 RID: 15251 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003B94 RID: 15252 RVA: 0x00180320 File Offset: 0x0017E520
	public override void read(PooledBinaryReader _br)
	{
		this.addType = (NetPackageEditorAddVolumeFromClient.EAddType)_br.ReadByte();
		this.volumeType = (PrefabVolumeAbs.EVolumeType)_br.ReadByte();
		this.startPos = StreamUtils.ReadVector3i(_br);
		this.size = StreamUtils.ReadVector3i(_br);
		this.prefabInstanceId = (int)_br.ReadInt16();
		this.existingIndex = (int)_br.ReadInt16();
	}

	// Token: 0x06003B95 RID: 15253 RVA: 0x00180378 File Offset: 0x0017E578
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write((byte)this.addType);
		_bw.Write((byte)this.volumeType);
		StreamUtils.Write(_bw, this.startPos);
		StreamUtils.Write(_bw, this.size);
		_bw.Write((short)this.prefabInstanceId);
		_bw.Write((short)this.existingIndex);
	}

	// Token: 0x06003B96 RID: 15254 RVA: 0x001803D8 File Offset: 0x0017E5D8
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (this.addType == NetPackageEditorAddVolumeFromClient.EAddType.New)
		{
			PrefabVolumeManager.Instance.AddVolumeServer(this.volumeType, this.startPos, this.size);
			return;
		}
		PrefabVolumeManager.Instance.CloneVolumeServer(this.volumeType, this.prefabInstanceId, this.existingIndex, this.startPos);
	}

	// Token: 0x04003074 RID: 12404
	[PublicizedFrom(EAccessModifier.Private)]
	public NetPackageEditorAddVolumeFromClient.EAddType addType;

	// Token: 0x04003075 RID: 12405
	[PublicizedFrom(EAccessModifier.Private)]
	public PrefabVolumeAbs.EVolumeType volumeType;

	// Token: 0x04003076 RID: 12406
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3i startPos;

	// Token: 0x04003077 RID: 12407
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3i size;

	// Token: 0x04003078 RID: 12408
	[PublicizedFrom(EAccessModifier.Private)]
	public int prefabInstanceId;

	// Token: 0x04003079 RID: 12409
	[PublicizedFrom(EAccessModifier.Private)]
	public int existingIndex;

	// Token: 0x020007DA RID: 2010
	public enum EAddType
	{
		// Token: 0x0400307B RID: 12411
		New,
		// Token: 0x0400307C RID: 12412
		Clone
	}
}
