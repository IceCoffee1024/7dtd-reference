using System;
using UnityEngine.Scripting;

// Token: 0x020007C9 RID: 1993
[Preserve]
public class NetPackageCloseAllWindows : NetPackage
{
	// Token: 0x17000641 RID: 1601
	// (get) Token: 0x06003B33 RID: 15155 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003B34 RID: 15156 RVA: 0x0017EC8D File Offset: 0x0017CE8D
	public NetPackageCloseAllWindows Setup(int entityToClose)
	{
		this._playerIdToClose = entityToClose;
		return this;
	}

	// Token: 0x06003B35 RID: 15157 RVA: 0x0017EC97 File Offset: 0x0017CE97
	public override void read(PooledBinaryReader _reader)
	{
		this._playerIdToClose = _reader.ReadInt32();
	}

	// Token: 0x06003B36 RID: 15158 RVA: 0x0017ECA5 File Offset: 0x0017CEA5
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this._playerIdToClose);
	}

	// Token: 0x06003B37 RID: 15159 RVA: 0x0017ECBC File Offset: 0x0017CEBC
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			EntityPlayerLocal localPlayerFromID = GameManager.Instance.World.GetLocalPlayerFromID(this._playerIdToClose);
			if (localPlayerFromID != null)
			{
				localPlayerFromID.PlayerUI.windowManager.CloseAllOpenModalWindows(null, false);
			}
		}
	}

	// Token: 0x0400302F RID: 12335
	[PublicizedFrom(EAccessModifier.Private)]
	public int _playerIdToClose = -1;
}
