using System;
using UnityEngine.Scripting;

// Token: 0x0200033D RID: 829
[Preserve]
public class NetPackageDiscordLobbySecret : NetPackage
{
	// Token: 0x060017F3 RID: 6131 RVA: 0x00089999 File Offset: 0x00087B99
	public NetPackageDiscordLobbySecret Setup(DiscordManager.ELobbyType _lobbyType, string _lobbySecret)
	{
		this.lobbyType = _lobbyType;
		this.lobbySecret = _lobbySecret;
		return this;
	}

	// Token: 0x170002D8 RID: 728
	// (get) Token: 0x060017F4 RID: 6132 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x060017F5 RID: 6133 RVA: 0x000899AA File Offset: 0x00087BAA
	public override void read(PooledBinaryReader _reader)
	{
		this.lobbyType = (DiscordManager.ELobbyType)_reader.ReadByte();
		this.lobbySecret = StreamUtils.ReadString(_reader);
	}

	// Token: 0x060017F6 RID: 6134 RVA: 0x000899C4 File Offset: 0x00087BC4
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write((byte)this.lobbyType);
		StreamUtils.Write(_writer, this.lobbySecret);
	}

	// Token: 0x060017F7 RID: 6135 RVA: 0x000899E5 File Offset: 0x00087BE5
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		DiscordManager.Instance.ReceivedLobbySecret(this.lobbyType, this.lobbySecret);
	}

	// Token: 0x04000F88 RID: 3976
	[PublicizedFrom(EAccessModifier.Private)]
	public DiscordManager.ELobbyType lobbyType;

	// Token: 0x04000F89 RID: 3977
	[PublicizedFrom(EAccessModifier.Private)]
	public string lobbySecret;
}
