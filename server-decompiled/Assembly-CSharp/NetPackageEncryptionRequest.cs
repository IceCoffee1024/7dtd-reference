using System;
using UnityEngine.Scripting;

// Token: 0x020007B2 RID: 1970
[Preserve]
public class NetPackageEncryptionRequest : NetPackage
{
	// Token: 0x1700062B RID: 1579
	// (get) Token: 0x06003AB5 RID: 15029 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedBeforeAuth
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003AB6 RID: 15030 RVA: 0x0012BD11 File Offset: 0x00129F11
	public NetPackageEncryptionRequest Setup()
	{
		return this;
	}

	// Token: 0x06003AB7 RID: 15031 RVA: 0x000027FC File Offset: 0x000009FC
	public override void read(PooledBinaryReader _reader)
	{
	}

	// Token: 0x06003AB8 RID: 15032 RVA: 0x0017D772 File Offset: 0x0017B972
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		SingletonMonoBehaviour<ConnectionManager>.Instance.AntiCheatEncryptionAuthClient.StartKeyExchange();
	}
}
