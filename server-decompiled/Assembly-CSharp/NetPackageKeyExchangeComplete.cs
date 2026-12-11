using System;
using UnityEngine.Scripting;

// Token: 0x020007B5 RID: 1973
[Preserve]
public class NetPackageKeyExchangeComplete : NetPackage
{
	// Token: 0x1700062E RID: 1582
	// (get) Token: 0x06003AC6 RID: 15046 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedBeforeAuth
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003AC7 RID: 15047 RVA: 0x0017D949 File Offset: 0x0017BB49
	public NetPackageKeyExchangeComplete Setup(bool _wasSuccessful)
	{
		this.wasSuccessful = _wasSuccessful;
		return this;
	}

	// Token: 0x06003AC8 RID: 15048 RVA: 0x0017D953 File Offset: 0x0017BB53
	public override void read(PooledBinaryReader _br)
	{
		this.wasSuccessful = _br.ReadBoolean();
	}

	// Token: 0x06003AC9 RID: 15049 RVA: 0x0017D961 File Offset: 0x0017BB61
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.wasSuccessful);
	}

	// Token: 0x06003ACA RID: 15050 RVA: 0x0017D976 File Offset: 0x0017BB76
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		SingletonMonoBehaviour<ConnectionManager>.Instance.AntiCheatEncryptionAuthServer.CompleteKeyExchange(base.Sender, this.wasSuccessful);
	}

	// Token: 0x04002FF4 RID: 12276
	[PublicizedFrom(EAccessModifier.Private)]
	public bool wasSuccessful;
}
