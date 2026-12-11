using System;
using PrefabVolumes;
using UnityEngine.Scripting;

// Token: 0x020007DD RID: 2013
[Preserve]
public class NetPackageEditorUpdateVolume : NetPackage
{
	// Token: 0x06003B9E RID: 15262 RVA: 0x0018067F File Offset: 0x0017E87F
	public NetPackageEditorUpdateVolume Setup(NetPackageEditorUpdateVolume.EChangeType _changeType, int _prefabInstanceId, int _volumeId, PrefabVolumeAbs _volume)
	{
		this.changeType = _changeType;
		this.prefabInstanceId = _prefabInstanceId;
		this.volumeId = _volumeId;
		this.volume = _volume.Clone();
		return this;
	}

	// Token: 0x06003B9F RID: 15263 RVA: 0x001806A4 File Offset: 0x0017E8A4
	public override void read(PooledBinaryReader _br)
	{
		this.changeType = (NetPackageEditorUpdateVolume.EChangeType)_br.ReadByte();
		this.prefabInstanceId = _br.ReadInt32();
		this.volumeId = _br.ReadInt32();
		PrefabVolumeAbs.EVolumeType evolumeType = (PrefabVolumeAbs.EVolumeType)_br.ReadByte();
		this.volume = PrefabVolumeAbs.CreateByType(evolumeType);
		this.volume.Read(_br);
	}

	// Token: 0x06003BA0 RID: 15264 RVA: 0x001806F4 File Offset: 0x0017E8F4
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write((byte)this.changeType);
		_bw.Write(this.prefabInstanceId);
		_bw.Write(this.volumeId);
		_bw.Write((byte)this.volume.VolumeType);
		this.volume.Write(_bw);
	}

	// Token: 0x06003BA1 RID: 15265 RVA: 0x0018074C File Offset: 0x0017E94C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (!_world.IsRemote())
		{
			NetPackageEditorUpdateVolume.EChangeType echangeType = this.changeType;
			if (echangeType != NetPackageEditorUpdateVolume.EChangeType.Added && echangeType == NetPackageEditorUpdateVolume.EChangeType.Changed)
			{
				PrefabVolumeManager.Instance.UpdatePropertiesServer(this.prefabInstanceId, this.volumeId, this.volume);
				return;
			}
			throw new ArgumentOutOfRangeException();
		}
		else
		{
			NetPackageEditorUpdateVolume.EChangeType echangeType = this.changeType;
			if (echangeType <= NetPackageEditorUpdateVolume.EChangeType.Changed)
			{
				PrefabVolumeManager.Instance.AddUpdatePropertiesClient(this.prefabInstanceId, this.volumeId, this.volume);
				return;
			}
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x0400308A RID: 12426
	[PublicizedFrom(EAccessModifier.Private)]
	public NetPackageEditorUpdateVolume.EChangeType changeType;

	// Token: 0x0400308B RID: 12427
	[PublicizedFrom(EAccessModifier.Private)]
	public int prefabInstanceId;

	// Token: 0x0400308C RID: 12428
	[PublicizedFrom(EAccessModifier.Private)]
	public int volumeId;

	// Token: 0x0400308D RID: 12429
	[PublicizedFrom(EAccessModifier.Private)]
	public PrefabVolumeAbs volume;

	// Token: 0x020007DE RID: 2014
	public enum EChangeType
	{
		// Token: 0x0400308F RID: 12431
		Added,
		// Token: 0x04003090 RID: 12432
		Changed
	}
}
