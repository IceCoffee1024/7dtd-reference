using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000813 RID: 2067
[Preserve]
public class NetPackageLobbyRegisterClient : NetPackage
{
	// Token: 0x17000672 RID: 1650
	// (get) Token: 0x06003CB2 RID: 15538 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003CB3 RID: 15539 RVA: 0x00184616 File Offset: 0x00182816
	public NetPackageLobbyRegisterClient Setup(PlatformLobbyId lobbyId, bool overwriteExistingLobby)
	{
		this.lobbyId = lobbyId;
		this.overwriteExistingLobby = overwriteExistingLobby;
		return this;
	}

	// Token: 0x06003CB4 RID: 15540 RVA: 0x00184627 File Offset: 0x00182827
	public override void read(PooledBinaryReader _br)
	{
		this.lobbyId = PlatformLobbyId.Read(_br);
		this.overwriteExistingLobby = _br.ReadBoolean();
	}

	// Token: 0x06003CB5 RID: 15541 RVA: 0x00184641 File Offset: 0x00182841
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		this.lobbyId.Write(_bw);
		_bw.Write(this.overwriteExistingLobby);
	}

	// Token: 0x06003CB6 RID: 15542 RVA: 0x00184664 File Offset: 0x00182864
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (this.lobbyId.PlatformIdentifier == PlatformManager.NativePlatform.PlatformIdentifier)
		{
			return;
		}
		if (this.lobbyId.PlatformIdentifier != base.Sender.PlatformId.PlatformIdentifier)
		{
			Log.Warning(string.Format("Received {0} for lobby with platform {1} but client is from {2}. This is not permitted, lobby will not be registered", "NetPackageLobbyRegisterClient", this.lobbyId.PlatformIdentifier, base.Sender.PlatformId.PlatformIdentifier));
			return;
		}
		PlatformManager.ClientLobbyManager.RegisterLobbyClient(this.lobbyId, base.Sender, this.overwriteExistingLobby);
	}

	// Token: 0x04003152 RID: 12626
	[PublicizedFrom(EAccessModifier.Private)]
	public PlatformLobbyId lobbyId;

	// Token: 0x04003153 RID: 12627
	[PublicizedFrom(EAccessModifier.Private)]
	public bool overwriteExistingLobby;
}
