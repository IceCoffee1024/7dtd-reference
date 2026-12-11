using System;
using UnityEngine.Scripting;

// Token: 0x020007CD RID: 1997
[Preserve]
public class NetPackageConsoleCmdServer : NetPackage
{
	// Token: 0x06003B4D RID: 15181 RVA: 0x0017EF6B File Offset: 0x0017D16B
	public NetPackageConsoleCmdServer Setup(string _cmd)
	{
		this.cmd = _cmd;
		return this;
	}

	// Token: 0x06003B4E RID: 15182 RVA: 0x0017EF75 File Offset: 0x0017D175
	public override void read(PooledBinaryReader _br)
	{
		this.cmd = _br.ReadString();
	}

	// Token: 0x06003B4F RID: 15183 RVA: 0x0017EF83 File Offset: 0x0017D183
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.cmd);
	}

	// Token: 0x06003B50 RID: 15184 RVA: 0x0017EF98 File Offset: 0x0017D198
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		SingletonMonoBehaviour<ConnectionManager>.Instance.ServerConsoleCommand(base.Sender, this.cmd);
	}

	// Token: 0x17000646 RID: 1606
	// (get) Token: 0x06003B51 RID: 15185 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x04003036 RID: 12342
	[PublicizedFrom(EAccessModifier.Private)]
	public string cmd;
}
