using System;
using UnityEngine.Scripting;

// Token: 0x02000856 RID: 2134
[Preserve]
public class NetPackageSharedPartyKill : NetPackage
{
	// Token: 0x06003E10 RID: 15888 RVA: 0x0018AA1E File Offset: 0x00188C1E
	public NetPackageSharedPartyKill Setup(int _entityID, int _killerID)
	{
		this.entityID = _entityID;
		this.killerID = _killerID;
		return this;
	}

	// Token: 0x06003E11 RID: 15889 RVA: 0x0018AA2F File Offset: 0x00188C2F
	public NetPackageSharedPartyKill Setup(int _entityTypeID, int _xp, int _killerID, int _killedEntityID)
	{
		this.entityTypeID = _entityTypeID;
		this.xp = _xp;
		this.killerID = _killerID;
		this.entityID = _killedEntityID;
		return this;
	}

	// Token: 0x06003E12 RID: 15890 RVA: 0x0018AA4F File Offset: 0x00188C4F
	public override void read(PooledBinaryReader _br)
	{
		this.entityTypeID = _br.ReadInt32();
		this.xp = _br.ReadInt32();
		this.entityID = _br.ReadInt32();
		this.killerID = _br.ReadInt32();
	}

	// Token: 0x06003E13 RID: 15891 RVA: 0x0018AA81 File Offset: 0x00188C81
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.entityTypeID);
		_bw.Write(this.xp);
		_bw.Write(this.entityID);
		_bw.Write(this.killerID);
	}

	// Token: 0x06003E14 RID: 15892 RVA: 0x0018AABC File Offset: 0x00188CBC
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			GameManager.Instance.SharedKillServer(this.entityID, this.killerID, 1f);
			return;
		}
		GameManager.Instance.SharedKillClient(this.entityTypeID, this.xp, null, this.entityID, -1);
	}

	// Token: 0x04003283 RID: 12931
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityTypeID;

	// Token: 0x04003284 RID: 12932
	[PublicizedFrom(EAccessModifier.Private)]
	public int xp;

	// Token: 0x04003285 RID: 12933
	[PublicizedFrom(EAccessModifier.Private)]
	public int killerID;

	// Token: 0x04003286 RID: 12934
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityID;
}
