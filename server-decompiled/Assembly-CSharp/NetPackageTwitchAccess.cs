using System;
using Audio;
using Twitch;
using UnityEngine.Scripting;

// Token: 0x0200086B RID: 2155
[Preserve]
public class NetPackageTwitchAccess : NetPackage
{
	// Token: 0x06003E7C RID: 15996 RVA: 0x0012BD11 File Offset: 0x00129F11
	public NetPackageTwitchAccess Setup()
	{
		return this;
	}

	// Token: 0x06003E7D RID: 15997 RVA: 0x0018C8E1 File Offset: 0x0018AAE1
	public NetPackageTwitchAccess Setup(bool _hasAccess)
	{
		this.hasAccess = _hasAccess;
		return this;
	}

	// Token: 0x06003E7E RID: 15998 RVA: 0x0018C8EB File Offset: 0x0018AAEB
	public override void read(PooledBinaryReader _br)
	{
		this.hasAccess = _br.ReadBoolean();
	}

	// Token: 0x06003E7F RID: 15999 RVA: 0x0018C8F9 File Offset: 0x0018AAF9
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.hasAccess);
	}

	// Token: 0x06003E80 RID: 16000 RVA: 0x0018C910 File Offset: 0x0018AB10
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			AdminTools adminTools = GameManager.Instance.adminTools;
			bool flag = ((adminTools != null) ? adminTools.Users.GetUserPermissionLevel(base.Sender) : 1000) <= GamePrefs.GetInt(EnumGamePrefs.TwitchServerPermission);
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageTwitchAccess>().Setup(flag), false, base.Sender.entityId, -1, -1, null, 192, false);
			return;
		}
		if (this.hasAccess)
		{
			GameEventManager.Current.HandleGameEventAccessApproved();
			return;
		}
		Manager.PlayInsidePlayerHead("Misc/password_fail", -1, 0f, false, false);
		TwitchManager.Current.DeniedPermission();
	}

	// Token: 0x040032C3 RID: 12995
	[PublicizedFrom(EAccessModifier.Private)]
	public bool hasAccess;
}
