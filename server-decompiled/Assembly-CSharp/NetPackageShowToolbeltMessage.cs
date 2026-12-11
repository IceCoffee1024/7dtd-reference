using System;
using UnityEngine.Scripting;

// Token: 0x0200085A RID: 2138
[Preserve]
public class NetPackageShowToolbeltMessage : NetPackage
{
	// Token: 0x06003E22 RID: 15906 RVA: 0x0018B438 File Offset: 0x00189638
	public NetPackageShowToolbeltMessage Setup(string _toolbeltMessage, string _sound)
	{
		this.toolbeltMessage = _toolbeltMessage;
		this.sound = _sound;
		return this;
	}

	// Token: 0x06003E23 RID: 15907 RVA: 0x0018B449 File Offset: 0x00189649
	public override void read(PooledBinaryReader _br)
	{
		this.toolbeltMessage = _br.ReadString();
		this.sound = _br.ReadString();
	}

	// Token: 0x06003E24 RID: 15908 RVA: 0x0018B463 File Offset: 0x00189663
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.toolbeltMessage);
		_bw.Write(this.sound);
	}

	// Token: 0x06003E25 RID: 15909 RVA: 0x0018B484 File Offset: 0x00189684
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		GameManager.ShowTooltip(_world.GetLocalPlayers()[0], this.toolbeltMessage, this.sound, null, null, false, false, 0f);
	}

	// Token: 0x1700069C RID: 1692
	// (get) Token: 0x06003E26 RID: 15910 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x04003298 RID: 12952
	[PublicizedFrom(EAccessModifier.Private)]
	public string toolbeltMessage;

	// Token: 0x04003299 RID: 12953
	[PublicizedFrom(EAccessModifier.Private)]
	public string sound = "";
}
