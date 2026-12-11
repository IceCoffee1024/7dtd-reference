using System;
using UnityEngine.Scripting;

// Token: 0x02000850 RID: 2128
[Preserve]
public class NetPackageSetAttackTarget : NetPackageEntityTargeted
{
	// Token: 0x06003DF4 RID: 15860 RVA: 0x0018A52E File Offset: 0x0018872E
	public NetPackageSetAttackTarget Setup(int entityId, int targetId)
	{
		base.Setup(entityId);
		this.m_targetId = targetId;
		return this;
	}

	// Token: 0x06003DF5 RID: 15861 RVA: 0x0018A53F File Offset: 0x0018873F
	public override void read(PooledBinaryReader _reader)
	{
		base.read(_reader);
		this.m_targetId = _reader.ReadInt32();
	}

	// Token: 0x06003DF6 RID: 15862 RVA: 0x0018A554 File Offset: 0x00188754
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.m_targetId);
	}

	// Token: 0x06003DF7 RID: 15863 RVA: 0x0018A56C File Offset: 0x0018876C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityAlive entityAlive = _world.GetEntity(this.entityId) as EntityAlive;
		if (entityAlive == null)
		{
			return;
		}
		EntityAlive entityAlive2 = _world.GetEntity(this.m_targetId) as EntityAlive;
		entityAlive.SetAttackTargetClient(entityAlive2);
	}

	// Token: 0x04003272 RID: 12914
	[PublicizedFrom(EAccessModifier.Private)]
	public int m_targetId;
}
