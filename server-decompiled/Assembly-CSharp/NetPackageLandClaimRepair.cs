using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x020007B6 RID: 1974
[Preserve]
public class NetPackageLandClaimRepair : NetPackage
{
	// Token: 0x06003ACC RID: 15052 RVA: 0x0017D993 File Offset: 0x0017BB93
	public NetPackageLandClaimRepair Setup(Vector3i _blockPosition, bool _beginRepair)
	{
		this.blockPosition = _blockPosition;
		this.beginRepair = _beginRepair;
		return this;
	}

	// Token: 0x06003ACD RID: 15053 RVA: 0x0017D9A4 File Offset: 0x0017BBA4
	public override void read(PooledBinaryReader _br)
	{
		long num = _br.ReadInt64();
		long num2 = _br.ReadInt64();
		long num3 = _br.ReadInt64();
		this.blockPosition = new Vector3i((float)num, (float)num2, (float)num3);
		this.beginRepair = _br.ReadBoolean();
	}

	// Token: 0x06003ACE RID: 15054 RVA: 0x0017D9E4 File Offset: 0x0017BBE4
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write((long)this.blockPosition.x);
		_bw.Write((long)this.blockPosition.y);
		_bw.Write((long)this.blockPosition.z);
		_bw.Write(this.beginRepair);
	}

	// Token: 0x06003ACF RID: 15055 RVA: 0x0017DA3C File Offset: 0x0017BC3C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		TEFeatureAreaRepair selfOrFeature = _world.GetTileEntity(this.blockPosition).GetSelfOrFeature<TEFeatureAreaRepair>();
		if (selfOrFeature != null)
		{
			if (this.beginRepair)
			{
				if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
				{
					selfOrFeature.RepairAll(_world, this.blockPosition, base.Sender.entityId);
					return;
				}
			}
			else if (selfOrFeature.Parent.Owner.Equals(PlatformManager.InternalLocalUserIdentifier))
			{
				selfOrFeature.IsRepairing = false;
			}
		}
	}

	// Token: 0x04002FF5 RID: 12277
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3i blockPosition;

	// Token: 0x04002FF6 RID: 12278
	[PublicizedFrom(EAccessModifier.Private)]
	public bool beginRepair;
}
