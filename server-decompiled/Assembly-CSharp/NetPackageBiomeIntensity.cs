using System;
using UnityEngine.Scripting;

// Token: 0x020007BB RID: 1979
[Preserve]
public class NetPackageBiomeIntensity : NetPackage
{
	// Token: 0x06003AED RID: 15085 RVA: 0x0017DDDD File Offset: 0x0017BFDD
	public NetPackageBiomeIntensity Setup(BiomeIntensity _bi)
	{
		this.bi = _bi;
		return this;
	}

	// Token: 0x06003AEE RID: 15086 RVA: 0x0017DDE7 File Offset: 0x0017BFE7
	public override void read(PooledBinaryReader _reader)
	{
		this.bi = BiomeIntensity.Default;
		this.bi.Read(_reader);
	}

	// Token: 0x06003AEF RID: 15087 RVA: 0x0017DE00 File Offset: 0x0017C000
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		this.bi.Write(_writer);
	}

	// Token: 0x06003AF0 RID: 15088 RVA: 0x0017DE15 File Offset: 0x0017C015
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		_world.LocalPlayerBiomeIntensityStandingOn = this.bi;
	}

	// Token: 0x04002FFC RID: 12284
	[PublicizedFrom(EAccessModifier.Private)]
	public BiomeIntensity bi;
}
