using System;
using UnityEngine.Scripting;

// Token: 0x0200082C RID: 2092
[Preserve]
public class NetPackagePlayerData : NetPackage
{
	// Token: 0x17000684 RID: 1668
	// (get) Token: 0x06003D33 RID: 15667 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003D34 RID: 15668 RVA: 0x00186C49 File Offset: 0x00184E49
	public NetPackagePlayerData Setup(EntityPlayer _player)
	{
		this.playerDataFile = new PlayerDataFile();
		if (_player != null)
		{
			this.playerDataFile.FromPlayer(_player, StreamModeWrite.Persistency);
		}
		return this;
	}

	// Token: 0x06003D35 RID: 15669 RVA: 0x00186C6D File Offset: 0x00184E6D
	public override void read(PooledBinaryReader _reader)
	{
		this.playerDataFile = new PlayerDataFile();
		this.playerDataFile.ReadNetwork(_reader, StreamModeRead.FromClient);
	}

	// Token: 0x06003D36 RID: 15670 RVA: 0x00186C87 File Offset: 0x00184E87
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		this.playerDataFile.WriteNetwork(_writer, StreamModeWrite.ToServer);
	}

	// Token: 0x06003D37 RID: 15671 RVA: 0x00186C9D File Offset: 0x00184E9D
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (!base.ValidEntityIdForSender(this.playerDataFile.id, false))
		{
			return;
		}
		_callbacks.SavePlayerData(base.Sender, this.playerDataFile);
	}

	// Token: 0x040031CF RID: 12751
	[PublicizedFrom(EAccessModifier.Protected)]
	public PlayerDataFile playerDataFile;
}
