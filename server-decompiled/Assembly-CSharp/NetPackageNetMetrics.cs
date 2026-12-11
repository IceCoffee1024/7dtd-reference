using System;
using UnityEngine.Scripting;

// Token: 0x0200081D RID: 2077
[Preserve]
public class NetPackageNetMetrics : NetPackage
{
	// Token: 0x06003CF3 RID: 15603 RVA: 0x0018547C File Offset: 0x0018367C
	public static NetPackageNetMetrics SetupClient(string content, string csv)
	{
		NetPackageNetMetrics package = NetPackageManager.GetPackage<NetPackageNetMetrics>();
		package.content = content;
		package.csv = csv;
		return package;
	}

	// Token: 0x06003CF4 RID: 15604 RVA: 0x00185491 File Offset: 0x00183691
	public static NetPackageNetMetrics SetupServer(bool enable, float duration, bool loop)
	{
		NetPackageNetMetrics package = NetPackageManager.GetPackage<NetPackageNetMetrics>();
		package.enable = enable;
		package.duration = duration;
		package.loop = loop;
		return package;
	}

	// Token: 0x06003CF5 RID: 15605 RVA: 0x001854B0 File Offset: 0x001836B0
	public override void read(PooledBinaryReader _reader)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			this.content = _reader.ReadString();
			this.csv = _reader.ReadString();
			return;
		}
		this.enable = _reader.ReadBoolean();
		this.duration = _reader.ReadSingle();
		this.loop = _reader.ReadBoolean();
	}

	// Token: 0x06003CF6 RID: 15606 RVA: 0x00185508 File Offset: 0x00183708
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			_writer.Write(this.enable);
			_writer.Write(this.duration);
			_writer.Write(this.loop);
			return;
		}
		_writer.Write(this.content);
		_writer.Write(this.csv);
	}

	// Token: 0x06003CF7 RID: 15607 RVA: 0x00185568 File Offset: 0x00183768
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			Log.Out("RECEIVED STATS BACK");
			Log.Out(this.content);
			Log.Out(this.csv);
			GameManager.Instance.netpackageMetrics.AppendClientCSV(this.csv);
			return;
		}
		Log.Out("REQUESTED TO RECORD STATS");
		if (this.enable)
		{
			NetPackageMetrics.Instance.RecordForPeriod(this.duration);
		}
	}

	// Token: 0x0400317D RID: 12669
	public bool enable;

	// Token: 0x0400317E RID: 12670
	public float duration;

	// Token: 0x0400317F RID: 12671
	public bool loop;

	// Token: 0x04003180 RID: 12672
	public string content;

	// Token: 0x04003181 RID: 12673
	public string csv;
}
