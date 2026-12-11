using System;
using UnityEngine.Scripting;

// Token: 0x020007BA RID: 1978
[Preserve]
public class NetPackageBag : NetPackage
{
	// Token: 0x17000635 RID: 1589
	// (get) Token: 0x06003AE6 RID: 15078 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003AE7 RID: 15079 RVA: 0x0017DC0C File Offset: 0x0017BE0C
	public NetPackageBag Setup(int _entityId, Bag _bag)
	{
		this.entityId = _entityId;
		using (PooledBinaryWriter pooledBinaryWriter = MemoryPools.poolBinaryWriter.AllocSync(false))
		{
			pooledBinaryWriter.SetBaseStream(this.ms);
			_bag.Write(pooledBinaryWriter, StreamModeWrite.ToServer);
		}
		return this;
	}

	// Token: 0x06003AE8 RID: 15080 RVA: 0x0017DC60 File Offset: 0x0017BE60
	[PublicizedFrom(EAccessModifier.Protected)]
	public ~NetPackageBag()
	{
		MemoryPools.poolMemoryStream.FreeSync(this.ms);
	}

	// Token: 0x06003AE9 RID: 15081 RVA: 0x0017DC98 File Offset: 0x0017BE98
	public override void read(PooledBinaryReader _br)
	{
		this.entityId = _br.ReadInt32();
		int num = (int)_br.ReadUInt16();
		StreamUtils.StreamCopy(_br.BaseStream, this.ms, num, null, true);
	}

	// Token: 0x06003AEA RID: 15082 RVA: 0x0017DCCC File Offset: 0x0017BECC
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.entityId);
		_bw.Write((ushort)this.ms.Length);
		this.ms.WriteTo(_bw.BaseStream);
	}

	// Token: 0x06003AEB RID: 15083 RVA: 0x0017DD04 File Offset: 0x0017BF04
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		Entity entity = _world.GetEntity(this.entityId);
		Bag bag = ((entity != null) ? entity.bag : null);
		if (bag == null)
		{
			Log.Warning("[NetPackageBag] Entity " + this.entityId.ToString() + " with bag not found");
			return;
		}
		using (PooledBinaryReader pooledBinaryReader = MemoryPools.poolBinaryReader.AllocSync(false))
		{
			PooledExpandableMemoryStream pooledExpandableMemoryStream = this.ms;
			lock (pooledExpandableMemoryStream)
			{
				pooledBinaryReader.SetBaseStream(this.ms);
				this.ms.Position = 0L;
				bag.ReadInto(pooledBinaryReader, StreamModeRead.FromClient);
			}
		}
	}

	// Token: 0x04002FFA RID: 12282
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityId;

	// Token: 0x04002FFB RID: 12283
	[PublicizedFrom(EAccessModifier.Private)]
	public PooledExpandableMemoryStream ms = MemoryPools.poolMemoryStream.AllocSync(true);
}
