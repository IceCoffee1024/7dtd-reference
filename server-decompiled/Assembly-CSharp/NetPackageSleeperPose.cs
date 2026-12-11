using System;
using UnityEngine.Scripting;

// Token: 0x02000863 RID: 2147
[Preserve]
public class NetPackageSleeperPose : NetPackage
{
	// Token: 0x06003E4D RID: 15949 RVA: 0x0018BBB4 File Offset: 0x00189DB4
	public NetPackageSleeperPose Setup(int targetId, byte pose)
	{
		this.m_targetId = targetId;
		this.m_pose = pose;
		return this;
	}

	// Token: 0x06003E4E RID: 15950 RVA: 0x0018BBC5 File Offset: 0x00189DC5
	public override void read(PooledBinaryReader _reader)
	{
		this.m_targetId = _reader.ReadInt32();
		this.m_pose = _reader.ReadByte();
	}

	// Token: 0x06003E4F RID: 15951 RVA: 0x0018BBDF File Offset: 0x00189DDF
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.m_targetId);
		_writer.Write(this.m_pose);
	}

	// Token: 0x06003E50 RID: 15952 RVA: 0x0018BC00 File Offset: 0x00189E00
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
		entityAlive.TriggerSleeperPose((int)this.m_pose, false);
	}

	// Token: 0x040032A6 RID: 12966
	[PublicizedFrom(EAccessModifier.Private)]
	public int m_targetId;

	// Token: 0x040032A7 RID: 12967
	[PublicizedFrom(EAccessModifier.Private)]
	public byte m_pose;
}
