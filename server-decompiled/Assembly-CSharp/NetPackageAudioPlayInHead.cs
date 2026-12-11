using System;
using Audio;
using UnityEngine.Scripting;

// Token: 0x020007B7 RID: 1975
[Preserve]
public class NetPackageAudioPlayInHead : NetPackage
{
	// Token: 0x1700062F RID: 1583
	// (get) Token: 0x06003AD1 RID: 15057 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003AD2 RID: 15058 RVA: 0x0017DAA9 File Offset: 0x0017BCA9
	public NetPackageAudioPlayInHead Setup(string _soundName, bool _isUnique)
	{
		this.soundName = _soundName;
		this.isUnique = _isUnique;
		return this;
	}

	// Token: 0x06003AD3 RID: 15059 RVA: 0x0017DABA File Offset: 0x0017BCBA
	public override void read(PooledBinaryReader _br)
	{
		this.soundName = _br.ReadString();
		this.isUnique = _br.ReadBoolean();
	}

	// Token: 0x06003AD4 RID: 15060 RVA: 0x0017DAD4 File Offset: 0x0017BCD4
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.soundName);
		_bw.Write(this.isUnique);
	}

	// Token: 0x06003AD5 RID: 15061 RVA: 0x0017DAF5 File Offset: 0x0017BCF5
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		Manager.PlayInsidePlayerHead(this.soundName, -1, 0f, false, this.isUnique);
	}

	// Token: 0x04002FF7 RID: 12279
	[PublicizedFrom(EAccessModifier.Private)]
	public string soundName;

	// Token: 0x04002FF8 RID: 12280
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isUnique;
}
