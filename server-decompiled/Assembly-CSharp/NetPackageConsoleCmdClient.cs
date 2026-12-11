using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020007CC RID: 1996
[Preserve]
public class NetPackageConsoleCmdClient : NetPackage
{
	// Token: 0x06003B46 RID: 15174 RVA: 0x0017EE63 File Offset: 0x0017D063
	public NetPackageConsoleCmdClient Setup(List<string> _lines, bool _bExecute)
	{
		this.lines = _lines;
		this.bExecute = _bExecute;
		return this;
	}

	// Token: 0x06003B47 RID: 15175 RVA: 0x0017EE74 File Offset: 0x0017D074
	public NetPackageConsoleCmdClient Setup(string _line, bool _bExecute)
	{
		this.lines = new List<string> { _line };
		this.bExecute = _bExecute;
		return this;
	}

	// Token: 0x06003B48 RID: 15176 RVA: 0x0017EE90 File Offset: 0x0017D090
	public override void read(PooledBinaryReader _br)
	{
		int num = _br.ReadInt32();
		this.lines = new List<string>(num);
		for (int i = 0; i < num; i++)
		{
			this.lines.Add(_br.ReadString());
		}
		this.bExecute = _br.ReadBoolean();
	}

	// Token: 0x06003B49 RID: 15177 RVA: 0x0017EEDC File Offset: 0x0017D0DC
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.lines.Count);
		for (int i = 0; i < this.lines.Count; i++)
		{
			_bw.Write(this.lines[i]);
		}
		_bw.Write(this.bExecute);
	}

	// Token: 0x06003B4A RID: 15178 RVA: 0x0017EF35 File Offset: 0x0017D135
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (this.bExecute)
		{
			GUIWindowConsole.AddLines(SingletonMonoBehaviour<SdtdConsole>.Instance.ExecuteSync(this.lines[0], null));
			return;
		}
		GUIWindowConsole.AddLines(this.lines);
	}

	// Token: 0x17000645 RID: 1605
	// (get) Token: 0x06003B4B RID: 15179 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x04003034 RID: 12340
	[PublicizedFrom(EAccessModifier.Private)]
	public List<string> lines;

	// Token: 0x04003035 RID: 12341
	[PublicizedFrom(EAccessModifier.Private)]
	public bool bExecute;
}
