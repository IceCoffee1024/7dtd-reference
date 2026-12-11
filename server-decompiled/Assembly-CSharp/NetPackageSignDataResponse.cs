using System;
using UnityEngine.Scripting;

// Token: 0x0200085C RID: 2140
[Preserve]
public class NetPackageSignDataResponse : NetPackage
{
	// Token: 0x1700069E RID: 1694
	// (get) Token: 0x06003E2D RID: 15917 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x1700069F RID: 1695
	// (get) Token: 0x06003E2E RID: 15918 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool Compress
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003E2F RID: 15919 RVA: 0x0018B4D5 File Offset: 0x001896D5
	public NetPackageSignDataResponse Setup(byte[] _data, bool _isLastBatch)
	{
		this.data = _data;
		this.isLastBatch = _isLastBatch;
		return this;
	}

	// Token: 0x06003E30 RID: 15920 RVA: 0x0018B4E8 File Offset: 0x001896E8
	public override void read(PooledBinaryReader _reader)
	{
		this.isLastBatch = _reader.ReadBoolean();
		int num = _reader.ReadInt32();
		if (num > 0)
		{
			this.data = new byte[num];
			_reader.ReadExact(this.data);
			return;
		}
		this.data = null;
	}

	// Token: 0x06003E31 RID: 15921 RVA: 0x0018B534 File Offset: 0x00189734
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.isLastBatch);
		int num = ((this.data != null) ? this.data.Length : 0);
		_writer.Write(num);
		if (num > 0)
		{
			_writer.Write(this.data);
		}
	}

	// Token: 0x06003E32 RID: 15922 RVA: 0x0018B57F File Offset: 0x0018977F
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		SignDataManager.Instance.ProcessSignDataBatchReceived(this.data, this.isLastBatch);
	}

	// Token: 0x0400329A RID: 12954
	[PublicizedFrom(EAccessModifier.Private)]
	public byte[] data;

	// Token: 0x0400329B RID: 12955
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isLastBatch;
}
