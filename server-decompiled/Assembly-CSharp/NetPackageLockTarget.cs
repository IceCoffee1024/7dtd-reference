using System;
using UnityEngine.Scripting;

// Token: 0x02000817 RID: 2071
[Preserve]
public class NetPackageLockTarget : NetPackage, IMemoryPoolableObject
{
	// Token: 0x06003CCF RID: 15567 RVA: 0x00184C34 File Offset: 0x00182E34
	public NetPackageLockTarget Setup(PooledExpandableMemoryStream _payload)
	{
		this.payload = MemoryPools.poolMemoryStream.AllocSync(true);
		_payload.WriteTo(this.payload);
		return this;
	}

	// Token: 0x06003CD0 RID: 15568 RVA: 0x00184C54 File Offset: 0x00182E54
	public override void read(PooledBinaryReader _br)
	{
		this.payload = MemoryPools.poolMemoryStream.AllocSync(true);
		int num = _br.ReadInt32();
		StreamUtils.StreamCopy(_br.BaseStream, this.payload, num, null, true);
	}

	// Token: 0x06003CD1 RID: 15569 RVA: 0x00184C8D File Offset: 0x00182E8D
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write((int)this.payload.Length);
		this.payload.WriteTo(_bw.BaseStream);
	}

	// Token: 0x06003CD2 RID: 15570 RVA: 0x00184CBC File Offset: 0x00182EBC
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		using (PooledBinaryReader pooledBinaryReader = MemoryPools.poolBinaryReader.AllocSync(false))
		{
			PooledExpandableMemoryStream pooledExpandableMemoryStream = this.payload;
			lock (pooledExpandableMemoryStream)
			{
				pooledBinaryReader.SetBaseStream(this.payload);
				this.payload.Position = 0L;
				if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
				{
					LockManager.Instance.ProcessRequest(pooledBinaryReader, base.Sender.entityId);
				}
				else
				{
					LockManager.Instance.ProcessResponse(pooledBinaryReader);
				}
			}
		}
	}

	// Token: 0x06003CD3 RID: 15571 RVA: 0x00184D60 File Offset: 0x00182F60
	public void Reset()
	{
		if (this.payload != null)
		{
			MemoryPools.poolMemoryStream.FreeSync(this.payload);
			this.payload = null;
		}
	}

	// Token: 0x06003CD4 RID: 15572 RVA: 0x00184D81 File Offset: 0x00182F81
	public void Cleanup()
	{
		this.Reset();
	}

	// Token: 0x04003166 RID: 12646
	[PublicizedFrom(EAccessModifier.Private)]
	public PooledExpandableMemoryStream payload;
}
