using System;
using UnityEngine.Scripting;

// Token: 0x0200083E RID: 2110
[Preserve]
public class NetPackagePlayerVendingMachine : NetPackage
{
	// Token: 0x06003D98 RID: 15768 RVA: 0x00187F25 File Offset: 0x00186125
	public NetPackagePlayerVendingMachine Setup(PlatformUserIdentifierAbs _userId, Vector3i _position, bool _removing)
	{
		this.userId = _userId;
		this.position = _position;
		this.removing = _removing;
		return this;
	}

	// Token: 0x06003D99 RID: 15769 RVA: 0x00187F3D File Offset: 0x0018613D
	public override void read(PooledBinaryReader _reader)
	{
		this.userId = PlatformUserIdentifierAbs.FromStream(_reader, false, false);
		this.position = new Vector3i(_reader.ReadInt32(), _reader.ReadInt32(), _reader.ReadInt32());
		this.removing = _reader.ReadBoolean();
	}

	// Token: 0x06003D9A RID: 15770 RVA: 0x00187F78 File Offset: 0x00186178
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		this.userId.ToStream(_writer, false);
		_writer.Write(this.position.x);
		_writer.Write(this.position.y);
		_writer.Write(this.position.z);
		_writer.Write(this.removing);
	}

	// Token: 0x06003D9B RID: 15771 RVA: 0x00187FD8 File Offset: 0x001861D8
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		PersistentPlayerData persistentPlayerData2;
		if (this.removing)
		{
			PersistentPlayerData persistentPlayerData;
			if (_callbacks.persistentPlayers.Players.TryGetValue(this.userId, out persistentPlayerData))
			{
				persistentPlayerData.TryRemoveVendingMachinePosition(this.position);
				return;
			}
		}
		else if (_callbacks.persistentPlayers.Players.TryGetValue(this.userId, out persistentPlayerData2))
		{
			persistentPlayerData2.AddVendingMachinePosition(this.position);
		}
	}

	// Token: 0x040031FC RID: 12796
	public PlatformUserIdentifierAbs userId;

	// Token: 0x040031FD RID: 12797
	public Vector3i position;

	// Token: 0x040031FE RID: 12798
	public bool removing;
}
