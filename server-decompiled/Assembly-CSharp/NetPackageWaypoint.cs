using System;
using UnityEngine.Scripting;

// Token: 0x02000878 RID: 2168
[Preserve]
public class NetPackageWaypoint : NetPackage
{
	// Token: 0x06003EC6 RID: 16070 RVA: 0x0018D82C File Offset: 0x0018BA2C
	public NetPackageWaypoint Setup(Waypoint _waypoint, EnumWaypointInviteMode _inviteMode, int _inviterEntityId)
	{
		this.waypoint = _waypoint;
		this.waypoint.InviterEntityId = _inviterEntityId;
		this.inviteMode = _inviteMode;
		this.inviterEntityId = _inviterEntityId;
		return this;
	}

	// Token: 0x06003EC7 RID: 16071 RVA: 0x0018D850 File Offset: 0x0018BA50
	public override void read(PooledBinaryReader _br)
	{
		this.waypoint = new Waypoint();
		this.waypoint.Read(_br, 7);
		this.inviteMode = (EnumWaypointInviteMode)_br.ReadByte();
		this.inviterEntityId = _br.ReadInt32();
	}

	// Token: 0x06003EC8 RID: 16072 RVA: 0x0018D882 File Offset: 0x0018BA82
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		this.waypoint.Write(_bw);
		_bw.Write((byte)this.inviteMode);
		_bw.Write(this.inviterEntityId);
	}

	// Token: 0x06003EC9 RID: 16073 RVA: 0x0018D8B0 File Offset: 0x0018BAB0
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (!base.ValidEntityIdForSender(this.inviterEntityId, false))
		{
			return;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			GameManager.Instance.WaypointInviteServer(this.waypoint, this.inviteMode, this.inviterEntityId);
			return;
		}
		GameManager.Instance.WaypointInviteClient(this.waypoint, this.inviteMode, this.inviterEntityId, null);
	}

	// Token: 0x040032E7 RID: 13031
	[PublicizedFrom(EAccessModifier.Private)]
	public Waypoint waypoint;

	// Token: 0x040032E8 RID: 13032
	[PublicizedFrom(EAccessModifier.Private)]
	public EnumWaypointInviteMode inviteMode;

	// Token: 0x040032E9 RID: 13033
	[PublicizedFrom(EAccessModifier.Private)]
	public int inviterEntityId;
}
