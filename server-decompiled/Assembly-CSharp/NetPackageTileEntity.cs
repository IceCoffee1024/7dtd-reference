using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000867 RID: 2151
[Preserve]
public class NetPackageTileEntity : NetPackage
{
	// Token: 0x06003E62 RID: 15970 RVA: 0x0018BF81 File Offset: 0x0018A181
	public NetPackageTileEntity Setup(TileEntity _te, StreamModeWrite _eStreamMode)
	{
		return this.Setup(_te, _eStreamMode, byte.MaxValue);
	}

	// Token: 0x06003E63 RID: 15971 RVA: 0x0018BF90 File Offset: 0x0018A190
	public NetPackageTileEntity Setup(TileEntity _te, StreamModeWrite _eStreamMode, byte _handle)
	{
		this.handle = _handle;
		this.teWorldPos = _te.ToWorldPos();
		this.teBlockId = _te.blockValue.type;
		using (PooledBinaryWriter pooledBinaryWriter = MemoryPools.poolBinaryWriter.AllocSync(false))
		{
			pooledBinaryWriter.SetBaseStream(this.ms);
			_te.write(pooledBinaryWriter, _eStreamMode);
		}
		if (this.ms.Length > 65535L)
		{
			Log.Warning(string.Format("[NetPackageTileEntity] Oversized TE payload: {0}B for {1} at {2}.", this.ms.Length, _te.GetTileEntityType(), this.teWorldPos));
		}
		return this;
	}

	// Token: 0x06003E64 RID: 15972 RVA: 0x0018C04C File Offset: 0x0018A24C
	[PublicizedFrom(EAccessModifier.Protected)]
	public ~NetPackageTileEntity()
	{
		MemoryPools.poolMemoryStream.FreeSync(this.ms);
	}

	// Token: 0x06003E65 RID: 15973 RVA: 0x0018C084 File Offset: 0x0018A284
	public override void read(PooledBinaryReader _br)
	{
		this.handle = _br.ReadByte();
		this.teWorldPos = StreamUtils.ReadVector3i(_br);
		this.teBlockId = _br.ReadInt32();
		int num = _br.ReadInt32();
		StreamUtils.StreamCopy(_br.BaseStream, this.ms, num, null, true);
	}

	// Token: 0x06003E66 RID: 15974 RVA: 0x0018C0D0 File Offset: 0x0018A2D0
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.handle);
		StreamUtils.Write(_bw, this.teWorldPos);
		_bw.Write(this.teBlockId);
		_bw.Write((int)this.ms.Length);
		this.ms.WriteTo(_bw.BaseStream);
	}

	// Token: 0x06003E67 RID: 15975 RVA: 0x0018C12C File Offset: 0x0018A32C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		TileEntity tileEntity = _world.GetTileEntity(this.teWorldPos);
		if (tileEntity == null)
		{
			return;
		}
		if (_world.GetBlock(this.teWorldPos).type != this.teBlockId)
		{
			Log.Warning("[NetPackageTileEntity] Block type changed. Dropping package.");
			return;
		}
		tileEntity.SetHandle(this.handle);
		using (PooledBinaryReader pooledBinaryReader = MemoryPools.poolBinaryReader.AllocSync(false))
		{
			PooledExpandableMemoryStream pooledExpandableMemoryStream = this.ms;
			lock (pooledExpandableMemoryStream)
			{
				pooledBinaryReader.SetBaseStream(this.ms);
				this.ms.Position = 0L;
				tileEntity.read(pooledBinaryReader, _world.IsRemote() ? StreamModeRead.FromServer : StreamModeRead.FromClient);
			}
		}
		tileEntity.NotifyListeners();
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			tileEntity.SetChunkModified();
			Vector3? vector = new Vector3?(tileEntity.ToWorldCenterPos());
			if (vector.Value == Vector3.zero)
			{
				vector = null;
			}
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageTileEntity>().Setup(tileEntity, StreamModeWrite.ToClient, this.handle), true, -1, -1, -1, vector, 192, false);
		}
	}

	// Token: 0x040032B2 RID: 12978
	[PublicizedFrom(EAccessModifier.Private)]
	public const int MaxPackageSize = 65535;

	// Token: 0x040032B3 RID: 12979
	[PublicizedFrom(EAccessModifier.Private)]
	public byte handle;

	// Token: 0x040032B4 RID: 12980
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3i teWorldPos;

	// Token: 0x040032B5 RID: 12981
	[PublicizedFrom(EAccessModifier.Private)]
	public int teBlockId;

	// Token: 0x040032B6 RID: 12982
	[PublicizedFrom(EAccessModifier.Private)]
	public PooledExpandableMemoryStream ms = MemoryPools.poolMemoryStream.AllocSync(true);
}
