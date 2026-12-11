using System;
using UnityEngine.Scripting;

// Token: 0x020007FA RID: 2042
[Preserve]
public class NetPackageEntityStealth : NetPackage
{
	// Token: 0x17000663 RID: 1635
	// (get) Token: 0x06003C33 RID: 15411 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.Both;
		}
	}

	// Token: 0x06003C34 RID: 15412 RVA: 0x001826A8 File Offset: 0x001808A8
	public NetPackageEntityStealth Setup(EntityPlayer player, bool _isCrouching)
	{
		this.id = player.entityId;
		this.data = (_isCrouching ? 1 : 0);
		return this;
	}

	// Token: 0x06003C35 RID: 15413 RVA: 0x001826C4 File Offset: 0x001808C4
	public NetPackageEntityStealth Setup(EntityPlayerLocal player, int _smellRadius, bool _eating, bool _sheltered)
	{
		this.id = player.entityId;
		this.data = (ushort)(2 | (Utils.FastMin(_smellRadius - -1, 255) << 8));
		if (_eating)
		{
			this.data |= 4;
		}
		if (_sheltered)
		{
			this.data |= 8;
		}
		return this;
	}

	// Token: 0x06003C36 RID: 15414 RVA: 0x0018271B File Offset: 0x0018091B
	public NetPackageEntityStealth Setup(EntityPlayer player, int _lightLevel, int _noiseVolume, bool _isAlert)
	{
		this.id = player.entityId;
		this.data = (ushort)((int)((byte)_lightLevel) | ((_noiseVolume & 127) << 8));
		if (_isAlert)
		{
			this.data |= 32768;
		}
		return this;
	}

	// Token: 0x06003C37 RID: 15415 RVA: 0x00182751 File Offset: 0x00180951
	public override void read(PooledBinaryReader _br)
	{
		this.id = _br.ReadInt32();
		this.data = _br.ReadUInt16();
	}

	// Token: 0x06003C38 RID: 15416 RVA: 0x0018276B File Offset: 0x0018096B
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.id);
		_bw.Write(this.data);
	}

	// Token: 0x06003C39 RID: 15417 RVA: 0x0018278C File Offset: 0x0018098C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (!base.ValidEntityIdForSender(this.id, false))
		{
			return;
		}
		EntityPlayer entityPlayer = _world.GetEntity(this.id) as EntityPlayer;
		if (entityPlayer == null)
		{
			Log.Out("Discarding " + base.GetType().Name);
			return;
		}
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			float num = (float)((byte)this.data);
			float num2 = (float)((this.data >> 8) & 127);
			entityPlayer.Stealth.SetClientLevels(num, num2, (this.data & 32768) > 0);
			return;
		}
		if ((this.data & 2) > 0)
		{
			entityPlayer.Stealth.SetSmellRadiusTarget((this.data >> 8) + -1, (this.data & 4) > 0, (this.data & 8) > 0);
			return;
		}
		entityPlayer.Crouching = (this.data & 1) > 0;
	}

	// Token: 0x040030E6 RID: 12518
	[PublicizedFrom(EAccessModifier.Private)]
	public int id;

	// Token: 0x040030E7 RID: 12519
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort cFIsCrouching = 1;

	// Token: 0x040030E8 RID: 12520
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort cFIsSmellData = 2;

	// Token: 0x040030E9 RID: 12521
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort cFIsEating = 4;

	// Token: 0x040030EA RID: 12522
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort cFIsSheltered = 8;

	// Token: 0x040030EB RID: 12523
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort cFIsAlert = 32768;

	// Token: 0x040030EC RID: 12524
	[PublicizedFrom(EAccessModifier.Private)]
	public ushort data;

	// Token: 0x040030ED RID: 12525
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cSmellRadiusMin = -1;
}
