using System;
using UnityEngine.Scripting;

// Token: 0x020008FF RID: 2303
[Preserve]
public class NetPackagePersistentPlayerState : NetPackage
{
	// Token: 0x17000717 RID: 1815
	// (get) Token: 0x06004225 RID: 16933 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06004226 RID: 16934 RVA: 0x0019F6AB File Offset: 0x0019D8AB
	public NetPackagePersistentPlayerState Setup(PersistentPlayerData ppData, EnumPersistentPlayerDataReason reason)
	{
		this.m_ppData = ppData;
		this.m_reason = reason;
		return this;
	}

	// Token: 0x06004227 RID: 16935 RVA: 0x0019F6BC File Offset: 0x0019D8BC
	public override void read(PooledBinaryReader _reader)
	{
		this.m_reason = (EnumPersistentPlayerDataReason)_reader.ReadByte();
		this.m_ppData = PersistentPlayerData.Read(_reader);
	}

	// Token: 0x06004228 RID: 16936 RVA: 0x0019F6D6 File Offset: 0x0019D8D6
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write((byte)this.m_reason);
		this.m_ppData.Write(_writer);
	}

	// Token: 0x06004229 RID: 16937 RVA: 0x0019F6F8 File Offset: 0x0019D8F8
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		_callbacks.PersistentPlayerLogin(this.m_ppData);
	}

	// Token: 0x040035DC RID: 13788
	[PublicizedFrom(EAccessModifier.Private)]
	public PersistentPlayerData m_ppData;

	// Token: 0x040035DD RID: 13789
	[PublicizedFrom(EAccessModifier.Private)]
	public EnumPersistentPlayerDataReason m_reason;
}
