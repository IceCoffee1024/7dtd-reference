using System;
using System.Collections.Generic;
using Platform.Local;
using Platform.Steam;

// Token: 0x02000775 RID: 1909
public class ClientInfo : IEquatable<ClientInfo>
{
	// Token: 0x170005BC RID: 1468
	// (get) Token: 0x060038C5 RID: 14533 RVA: 0x00173BFD File Offset: 0x00171DFD
	public PlatformUserIdentifierAbs InternalId
	{
		get
		{
			return this.CrossplatformId ?? this.PlatformId;
		}
	}

	// Token: 0x170005BD RID: 1469
	// (get) Token: 0x060038C6 RID: 14534 RVA: 0x00173C0F File Offset: 0x00171E0F
	public string ip
	{
		get
		{
			return this.network.GetIP(this);
		}
	}

	// Token: 0x060038C7 RID: 14535 RVA: 0x00173C20 File Offset: 0x00171E20
	public ClientInfo()
	{
		int num;
		do
		{
			num = ++ClientInfo.lastClientNumber;
			if (num > 1000000)
			{
				num = (ClientInfo.lastClientNumber = 1);
			}
		}
		while (SingletonMonoBehaviour<ConnectionManager>.Instance.Clients.ForClientNumber(num) != null);
		this.ClientNumber = num;
	}

	// Token: 0x060038C8 RID: 14536 RVA: 0x00173CA8 File Offset: 0x00171EA8
	public override string ToString()
	{
		string text = null;
		UserIdentifierSteam userIdentifierSteam = this.PlatformId as UserIdentifierSteam;
		if (userIdentifierSteam != null)
		{
			UserIdentifierSteam ownerId = userIdentifierSteam.OwnerId;
			text = ((ownerId != null) ? ownerId.CombinedString : null);
		}
		string text2 = "EntityID={0}, PltfmId='{1}', CrossId='{2}', OwnerID='{3}', PlayerName='{4}', ClientNumber='{5}'";
		object[] array = new object[6];
		array[0] = this.entityId;
		int num = 1;
		PlatformUserIdentifierAbs platformId = this.PlatformId;
		array[num] = ((platformId != null) ? platformId.CombinedString : null) ?? "<unknown>";
		int num2 = 2;
		PlatformUserIdentifierAbs crossplatformId = this.CrossplatformId;
		array[num2] = ((crossplatformId != null) ? crossplatformId.CombinedString : null) ?? "<unknown/none>";
		array[3] = text ?? "<unknown/none>";
		array[4] = this.playerName;
		array[5] = this.ClientNumber;
		return string.Format(text2, array);
	}

	// Token: 0x060038C9 RID: 14537 RVA: 0x00173D57 File Offset: 0x00171F57
	public void UpdatePing()
	{
		this.ping = this.network.GetPing(this);
	}

	// Token: 0x060038CA RID: 14538 RVA: 0x00173D6C File Offset: 0x00171F6C
	public void SendPackage(NetPackage _package)
	{
		if (!_package.AllowedBeforeAuth && !this.loginDone)
		{
			Log.Warning(string.Format("Ignoring {0}, not logged in yet", _package));
			return;
		}
		this.netConnection[_package.Channel].AddToSendQueue(_package);
		if (_package.FlushQueue)
		{
			this.netConnection[_package.Channel].FlushSendQueue();
		}
	}

	// Token: 0x060038CB RID: 14539 RVA: 0x00173DC8 File Offset: 0x00171FC8
	public void SetAntiCheatEncryption(IEncryptionModule encryptionModule)
	{
		INetConnection[] array = this.netConnection;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetEncryptionModule(encryptionModule);
		}
	}

	// Token: 0x060038CC RID: 14540 RVA: 0x00173DF3 File Offset: 0x00171FF3
	public bool Equals(ClientInfo _other)
	{
		return this == _other;
	}

	// Token: 0x04002E6A RID: 11882
	[PublicizedFrom(EAccessModifier.Private)]
	public static int lastClientNumber;

	// Token: 0x04002E6B RID: 11883
	public INetworkServer network;

	// Token: 0x04002E6C RID: 11884
	public readonly int ClientNumber;

	// Token: 0x04002E6D RID: 11885
	public long litenetPeerConnectId = -1L;

	// Token: 0x04002E6E RID: 11886
	public PlatformUserIdentifierAbs PlatformId = new UserIdentifierLocal("<none>");

	// Token: 0x04002E6F RID: 11887
	public PlatformUserIdentifierAbs CrossplatformId;

	// Token: 0x04002E70 RID: 11888
	public ulong DiscordUserId;

	// Token: 0x04002E71 RID: 11889
	public bool requiresAntiCheat = true;

	// Token: 0x04002E72 RID: 11890
	public ClientInfo.EDeviceType device = ClientInfo.EDeviceType.Unknown;

	// Token: 0x04002E73 RID: 11891
	public bool loginDone;

	// Token: 0x04002E74 RID: 11892
	public bool acAuthDone;

	// Token: 0x04002E75 RID: 11893
	public INetConnection[] netConnection;

	// Token: 0x04002E76 RID: 11894
	public bool bAttachedToEntity;

	// Token: 0x04002E77 RID: 11895
	public int entityId = -1;

	// Token: 0x04002E78 RID: 11896
	public string playerName;

	// Token: 0x04002E79 RID: 11897
	public string compatibilityVersion;

	// Token: 0x04002E7A RID: 11898
	public readonly Dictionary<string, int> groupMemberships = new Dictionary<string, int>(StringComparer.Ordinal);

	// Token: 0x04002E7B RID: 11899
	public int groupMembershipsWaiting;

	// Token: 0x04002E7C RID: 11900
	public PlayerDataFile latestPlayerData;

	// Token: 0x04002E7D RID: 11901
	public int ping;

	// Token: 0x04002E7E RID: 11902
	public bool disconnecting;

	// Token: 0x02000776 RID: 1910
	public enum EDeviceType
	{
		// Token: 0x04002E80 RID: 11904
		Linux,
		// Token: 0x04002E81 RID: 11905
		Mac,
		// Token: 0x04002E82 RID: 11906
		Windows,
		// Token: 0x04002E83 RID: 11907
		PlayStation,
		// Token: 0x04002E84 RID: 11908
		Xbox,
		// Token: 0x04002E85 RID: 11909
		Unknown
	}
}
