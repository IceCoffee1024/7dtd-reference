using System;
using UnityEngine.Scripting;

// Token: 0x020008FC RID: 2300
[Preserve]
public class NetPackageAllyRequest : NetPackage
{
	// Token: 0x17000713 RID: 1811
	// (get) Token: 0x06004212 RID: 16914 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06004213 RID: 16915 RVA: 0x0019F337 File Offset: 0x0019D537
	public NetPackageAllyRequest Setup(PlatformUserIdentifierAbs _source, PlatformUserIdentifierAbs _target, bool _addAlly)
	{
		this.source = _source;
		this.target = _target;
		this.addAlly = _addAlly;
		return this;
	}

	// Token: 0x06004214 RID: 16916 RVA: 0x0019F34F File Offset: 0x0019D54F
	public override void read(PooledBinaryReader _br)
	{
		this.source = PlatformUserIdentifierAbs.FromStream(_br, false, false);
		this.target = PlatformUserIdentifierAbs.FromStream(_br, false, false);
		this.addAlly = _br.ReadBoolean();
	}

	// Token: 0x06004215 RID: 16917 RVA: 0x0019F379 File Offset: 0x0019D579
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		this.source.ToStream(_bw, false);
		this.target.ToStream(_bw, false);
		_bw.Write(this.addAlly);
	}

	// Token: 0x06004216 RID: 16918 RVA: 0x0019F3A8 File Offset: 0x0019D5A8
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		GameManager.Instance.persistentPlayers.Allies.ProcessAllyRequest(this.source, this.target, this.addAlly);
	}

	// Token: 0x040035D3 RID: 13779
	[PublicizedFrom(EAccessModifier.Private)]
	public PlatformUserIdentifierAbs source;

	// Token: 0x040035D4 RID: 13780
	[PublicizedFrom(EAccessModifier.Private)]
	public PlatformUserIdentifierAbs target;

	// Token: 0x040035D5 RID: 13781
	[PublicizedFrom(EAccessModifier.Private)]
	public bool addAlly;
}
