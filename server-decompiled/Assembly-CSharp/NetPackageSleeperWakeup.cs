using System;
using UnityEngine.Scripting;

// Token: 0x02000864 RID: 2148
[Preserve]
public class NetPackageSleeperWakeup : NetPackage
{
	// Token: 0x170006A1 RID: 1697
	// (get) Token: 0x06003E52 RID: 15954 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003E53 RID: 15955 RVA: 0x0018BC42 File Offset: 0x00189E42
	public NetPackageSleeperWakeup Setup(int targetId)
	{
		this.m_targetId = targetId;
		return this;
	}

	// Token: 0x06003E54 RID: 15956 RVA: 0x0018BC4C File Offset: 0x00189E4C
	public override void read(PooledBinaryReader _reader)
	{
		this.m_targetId = _reader.ReadInt32();
	}

	// Token: 0x06003E55 RID: 15957 RVA: 0x0018BC5A File Offset: 0x00189E5A
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.m_targetId);
	}

	// Token: 0x06003E56 RID: 15958 RVA: 0x0018BC70 File Offset: 0x00189E70
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null || !_world.IsRemote())
		{
			return;
		}
		EntityAlive entityAlive = _world.GetEntity(this.m_targetId) as EntityAlive;
		if (entityAlive == null)
		{
			return;
		}
		entityAlive.ConditionalTriggerSleeperWakeUp();
	}

	// Token: 0x040032A8 RID: 12968
	[PublicizedFrom(EAccessModifier.Private)]
	public int m_targetId;
}
