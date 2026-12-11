using System;
using UnityEngine.Scripting;

// Token: 0x0200080C RID: 2060
[Preserve]
public class NetPackageIdMapping : NetPackage
{
	// Token: 0x1700066D RID: 1645
	// (get) Token: 0x06003C8D RID: 15501 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool Compress
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003C8E RID: 15502 RVA: 0x00184072 File Offset: 0x00182272
	public NetPackageIdMapping Setup(string _name, byte[] _data)
	{
		this.name = _name;
		this.data = _data;
		return this;
	}

	// Token: 0x06003C8F RID: 15503 RVA: 0x00184084 File Offset: 0x00182284
	public override void read(PooledBinaryReader _reader)
	{
		this.name = _reader.ReadString();
		int num = _reader.ReadInt32();
		this.data = _reader.ReadBytes(num);
	}

	// Token: 0x06003C90 RID: 15504 RVA: 0x001840B1 File Offset: 0x001822B1
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.name);
		_writer.Write(this.data.Length);
		_writer.Write(this.data);
	}

	// Token: 0x06003C91 RID: 15505 RVA: 0x001840E0 File Offset: 0x001822E0
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		GameManager.Instance.IdMappingReceived(this.name, this.data);
	}

	// Token: 0x1700066E RID: 1646
	// (get) Token: 0x06003C92 RID: 15506 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x0400313D RID: 12605
	[PublicizedFrom(EAccessModifier.Private)]
	public string name;

	// Token: 0x0400313E RID: 12606
	[PublicizedFrom(EAccessModifier.Private)]
	public byte[] data;
}
