using System;
using UnityEngine.Scripting;

// Token: 0x020007B4 RID: 1972
[Preserve]
public class NetPackageEncryptionSharedKey : NetPackage
{
	// Token: 0x1700062D RID: 1581
	// (get) Token: 0x06003AC0 RID: 15040 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedBeforeAuth
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003AC1 RID: 15041 RVA: 0x0017D881 File Offset: 0x0017BA81
	public NetPackageEncryptionSharedKey Setup(byte[] encryptionKey, byte[] integrityKey)
	{
		this.EncryptionKey = encryptionKey;
		this.IntegrityKey = integrityKey;
		return this;
	}

	// Token: 0x06003AC2 RID: 15042 RVA: 0x0017D894 File Offset: 0x0017BA94
	public override void read(PooledBinaryReader _br)
	{
		this.EncryptionKey = new byte[_br.ReadInt32()];
		_br.Read(this.EncryptionKey, 0, this.EncryptionKey.Length);
		this.IntegrityKey = new byte[_br.ReadInt32()];
		_br.Read(this.IntegrityKey, 0, this.IntegrityKey.Length);
	}

	// Token: 0x06003AC3 RID: 15043 RVA: 0x0017D8EF File Offset: 0x0017BAEF
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.EncryptionKey.Length);
		_bw.Write(this.EncryptionKey);
		_bw.Write(this.IntegrityKey.Length);
		_bw.Write(this.IntegrityKey);
	}

	// Token: 0x06003AC4 RID: 15044 RVA: 0x0017D92C File Offset: 0x0017BB2C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		SingletonMonoBehaviour<ConnectionManager>.Instance.AntiCheatEncryptionAuthClient.CompleteKeyExchange(this.EncryptionKey, this.IntegrityKey);
	}

	// Token: 0x04002FF2 RID: 12274
	[PublicizedFrom(EAccessModifier.Private)]
	public byte[] EncryptionKey;

	// Token: 0x04002FF3 RID: 12275
	[PublicizedFrom(EAccessModifier.Private)]
	public byte[] IntegrityKey;
}
