using System;
using UnityEngine.Scripting;

// Token: 0x020007CA RID: 1994
[Preserve]
public class NetPackageConfigFile : NetPackage
{
	// Token: 0x17000642 RID: 1602
	// (get) Token: 0x06003B39 RID: 15161 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool Compress
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003B3A RID: 15162 RVA: 0x0017ED16 File Offset: 0x0017CF16
	public NetPackageConfigFile Setup(string _name, byte[] _data)
	{
		this.name = _name;
		this.data = _data;
		return this;
	}

	// Token: 0x06003B3B RID: 15163 RVA: 0x0017ED28 File Offset: 0x0017CF28
	public override void read(PooledBinaryReader _reader)
	{
		this.name = _reader.ReadString();
		int num = _reader.ReadInt32();
		this.data = ((num >= 0) ? _reader.ReadBytes(num) : null);
	}

	// Token: 0x06003B3C RID: 15164 RVA: 0x0017ED5C File Offset: 0x0017CF5C
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.name);
		if (this.data != null)
		{
			_writer.Write(this.data.Length);
			_writer.Write(this.data);
			return;
		}
		_writer.Write(-1);
	}

	// Token: 0x06003B3D RID: 15165 RVA: 0x0017ED9B File Offset: 0x0017CF9B
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		WorldStaticData.ReceivedConfigFile(this.name, this.data);
	}

	// Token: 0x17000643 RID: 1603
	// (get) Token: 0x06003B3E RID: 15166 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x04003030 RID: 12336
	[PublicizedFrom(EAccessModifier.Private)]
	public string name;

	// Token: 0x04003031 RID: 12337
	[PublicizedFrom(EAccessModifier.Private)]
	public byte[] data;
}
