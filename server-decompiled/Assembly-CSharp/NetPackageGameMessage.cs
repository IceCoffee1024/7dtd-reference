using System;
using UnityEngine.Scripting;

// Token: 0x02000807 RID: 2055
[Preserve]
public class NetPackageGameMessage : NetPackage
{
	// Token: 0x06003C70 RID: 15472 RVA: 0x00183B3F File Offset: 0x00181D3F
	public NetPackageGameMessage Setup(EnumGameMessages _type, int _mainEntityId, int _secondaryEntityId)
	{
		this.msgType = _type;
		this.mainEntityId = _mainEntityId;
		this.secondaryEntityId = _secondaryEntityId;
		return this;
	}

	// Token: 0x06003C71 RID: 15473 RVA: 0x00183B57 File Offset: 0x00181D57
	public override void read(PooledBinaryReader _br)
	{
		this.msgType = (EnumGameMessages)_br.ReadByte();
		this.mainEntityId = _br.ReadInt32();
		this.secondaryEntityId = _br.ReadInt32();
	}

	// Token: 0x06003C72 RID: 15474 RVA: 0x00183B7D File Offset: 0x00181D7D
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write((byte)this.msgType);
		_bw.Write(this.mainEntityId);
		_bw.Write(this.secondaryEntityId);
	}

	// Token: 0x06003C73 RID: 15475 RVA: 0x00183BAC File Offset: 0x00181DAC
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (!_world.IsRemote())
		{
			GameManager.Instance.GameMessageServer(base.Sender, this.msgType, this.mainEntityId, this.secondaryEntityId);
			return;
		}
		GameManager.Instance.DisplayGameMessage(this.msgType, this.mainEntityId, this.secondaryEntityId, true);
	}

	// Token: 0x04003130 RID: 12592
	[PublicizedFrom(EAccessModifier.Private)]
	public EnumGameMessages msgType;

	// Token: 0x04003131 RID: 12593
	[PublicizedFrom(EAccessModifier.Private)]
	public int mainEntityId;

	// Token: 0x04003132 RID: 12594
	[PublicizedFrom(EAccessModifier.Private)]
	public int secondaryEntityId;
}
