using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020007BC RID: 1980
[Preserve]
public class NetPackageBlockLimitTracking : NetPackage
{
	// Token: 0x06003AF2 RID: 15090 RVA: 0x0017DE27 File Offset: 0x0017C027
	public NetPackageBlockLimitTracking()
	{
		this.amounts = new List<int>();
	}

	// Token: 0x06003AF3 RID: 15091 RVA: 0x0017DE3A File Offset: 0x0017C03A
	public NetPackageBlockLimitTracking Setup(List<int> _amounts)
	{
		this.amounts = _amounts;
		return this;
	}

	// Token: 0x06003AF4 RID: 15092 RVA: 0x0017DE44 File Offset: 0x0017C044
	public override void read(PooledBinaryReader _br)
	{
		this.amounts.Clear();
		int num = _br.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			this.amounts.Add(_br.ReadInt32());
		}
	}

	// Token: 0x06003AF5 RID: 15093 RVA: 0x0017DE80 File Offset: 0x0017C080
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.amounts.Count);
		for (int i = 0; i < this.amounts.Count; i++)
		{
			_bw.Write(this.amounts[i]);
		}
	}

	// Token: 0x06003AF6 RID: 15094 RVA: 0x0017DECD File Offset: 0x0017C0CD
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			Log.Warning("Server should not receive a NetPackageBlockLimitTracking");
			return;
		}
		BlockLimitTracker.instance.UpdateClientAmounts(this.amounts);
	}

	// Token: 0x04002FFD RID: 12285
	public List<int> amounts;
}
