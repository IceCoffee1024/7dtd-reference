using System;
using UnityEngine.Scripting;

// Token: 0x020007DB RID: 2011
[Preserve]
public class NetPackageEditorPrefabInstance : NetPackage
{
	// Token: 0x06003B98 RID: 15256 RVA: 0x0018042C File Offset: 0x0017E62C
	public NetPackageEditorPrefabInstance Setup(NetPackageEditorPrefabInstance.EChangeType _changeType, PrefabInstance _prefabInstance)
	{
		this.changeType = _changeType;
		this.id = _prefabInstance.id;
		this.boundingBoxPosition = _prefabInstance.boundingBoxPosition;
		this.boundingBoxSize = _prefabInstance.boundingBoxSize;
		this.name = _prefabInstance.name;
		this.size = _prefabInstance.prefab.size;
		this.filename = _prefabInstance.prefab.PrefabName;
		this.localRotation = _prefabInstance.prefab.GetLocalRotation();
		this.yOffset = _prefabInstance.prefab.yOffset;
		return this;
	}

	// Token: 0x17000651 RID: 1617
	// (get) Token: 0x06003B99 RID: 15257 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003B9A RID: 15258 RVA: 0x001804B8 File Offset: 0x0017E6B8
	public override void read(PooledBinaryReader _br)
	{
		this.changeType = (NetPackageEditorPrefabInstance.EChangeType)_br.ReadByte();
		this.id = _br.ReadInt32();
		this.boundingBoxPosition = StreamUtils.ReadVector3i(_br);
		this.boundingBoxSize = StreamUtils.ReadVector3i(_br);
		this.name = _br.ReadString();
		this.size = StreamUtils.ReadVector3i(_br);
		this.filename = _br.ReadString();
		this.localRotation = _br.ReadInt32();
		this.yOffset = _br.ReadInt32();
	}

	// Token: 0x06003B9B RID: 15259 RVA: 0x00180534 File Offset: 0x0017E734
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write((byte)this.changeType);
		_bw.Write(this.id);
		StreamUtils.Write(_bw, this.boundingBoxPosition);
		StreamUtils.Write(_bw, this.boundingBoxSize);
		_bw.Write(this.name);
		StreamUtils.Write(_bw, this.size);
		_bw.Write(this.filename);
		_bw.Write(this.localRotation);
		_bw.Write(this.yOffset);
	}

	// Token: 0x06003B9C RID: 15260 RVA: 0x001805B8 File Offset: 0x0017E7B8
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (!_world.IsRemote())
		{
			return;
		}
		switch (this.changeType)
		{
		case NetPackageEditorPrefabInstance.EChangeType.Added:
			PrefabInstanceClientManager.Instance.PrefabLoadedClient(this.id, this.boundingBoxPosition, this.boundingBoxSize, this.name, this.size, this.filename, this.localRotation, this.yOffset);
			return;
		case NetPackageEditorPrefabInstance.EChangeType.Changed:
			PrefabInstanceClientManager.Instance.PrefabChangedClient(this.id, this.boundingBoxPosition, this.boundingBoxSize, this.name, this.size, this.filename, this.localRotation, this.yOffset);
			return;
		case NetPackageEditorPrefabInstance.EChangeType.Removed:
			PrefabInstanceClientManager.Instance.PrefabRemovedClient(this.id);
			return;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x0400307D RID: 12413
	[PublicizedFrom(EAccessModifier.Private)]
	public NetPackageEditorPrefabInstance.EChangeType changeType;

	// Token: 0x0400307E RID: 12414
	[PublicizedFrom(EAccessModifier.Private)]
	public int id;

	// Token: 0x0400307F RID: 12415
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3i boundingBoxPosition;

	// Token: 0x04003080 RID: 12416
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3i boundingBoxSize;

	// Token: 0x04003081 RID: 12417
	[PublicizedFrom(EAccessModifier.Private)]
	public string name;

	// Token: 0x04003082 RID: 12418
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3i size;

	// Token: 0x04003083 RID: 12419
	[PublicizedFrom(EAccessModifier.Private)]
	public string filename;

	// Token: 0x04003084 RID: 12420
	[PublicizedFrom(EAccessModifier.Private)]
	public int localRotation;

	// Token: 0x04003085 RID: 12421
	[PublicizedFrom(EAccessModifier.Private)]
	public int yOffset;

	// Token: 0x020007DC RID: 2012
	public enum EChangeType
	{
		// Token: 0x04003087 RID: 12423
		Added,
		// Token: 0x04003088 RID: 12424
		Changed,
		// Token: 0x04003089 RID: 12425
		Removed
	}
}
