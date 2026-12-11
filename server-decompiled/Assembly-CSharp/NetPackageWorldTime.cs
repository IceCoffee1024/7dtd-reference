using System;
using UnityEngine.Scripting;

// Token: 0x0200088B RID: 2187
[Preserve]
public class NetPackageWorldTime : NetPackage
{
	// Token: 0x06003F34 RID: 16180 RVA: 0x0018FA69 File Offset: 0x0018DC69
	public NetPackageWorldTime Setup(ulong _worldTime)
	{
		this.worldTime = _worldTime;
		return this;
	}

	// Token: 0x06003F35 RID: 16181 RVA: 0x0018FA73 File Offset: 0x0018DC73
	public override void read(PooledBinaryReader _br)
	{
		this.worldTime = _br.ReadUInt64();
	}

	// Token: 0x06003F36 RID: 16182 RVA: 0x0018FA81 File Offset: 0x0018DC81
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.worldTime);
	}

	// Token: 0x06003F37 RID: 16183 RVA: 0x0018FA96 File Offset: 0x0018DC96
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		_world.gameManager.SetWorldTime(this.worldTime);
		_callbacks.clientReceivedWorldTimeFromServer = true;
	}

	// Token: 0x170006BF RID: 1727
	// (get) Token: 0x06003F38 RID: 16184 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x0400335A RID: 13146
	[PublicizedFrom(EAccessModifier.Private)]
	public ulong worldTime;
}
