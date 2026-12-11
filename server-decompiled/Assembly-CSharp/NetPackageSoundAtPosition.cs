using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000865 RID: 2149
[Preserve]
public class NetPackageSoundAtPosition : NetPackage
{
	// Token: 0x06003E58 RID: 15960 RVA: 0x0018BCAB File Offset: 0x00189EAB
	public NetPackageSoundAtPosition Setup(Vector3 _pos, string _audioClipName, AudioRolloffMode _mode, int _distance, int _entityId, float _volumeScale)
	{
		this.pos = _pos;
		this.audioClipName = _audioClipName;
		this.mode = _mode;
		this.distance = _distance;
		this.entityId = _entityId;
		this.volumeScale = _volumeScale;
		return this;
	}

	// Token: 0x06003E59 RID: 15961 RVA: 0x0018BCDB File Offset: 0x00189EDB
	public override void read(PooledBinaryReader _br)
	{
		this.pos = StreamUtils.ReadVector3(_br);
		this.audioClipName = _br.ReadString();
		this.mode = (AudioRolloffMode)_br.ReadByte();
		this.distance = _br.ReadInt32();
		this.entityId = _br.ReadInt32();
	}

	// Token: 0x06003E5A RID: 15962 RVA: 0x0018BD1C File Offset: 0x00189F1C
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		StreamUtils.Write(_bw, this.pos);
		_bw.Write(this.audioClipName);
		_bw.Write((byte)this.mode);
		_bw.Write(this.distance);
		_bw.Write(this.entityId);
	}

	// Token: 0x06003E5B RID: 15963 RVA: 0x0018BD70 File Offset: 0x00189F70
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (!_world.IsRemote())
		{
			_world.gameManager.PlaySoundAtPositionServer(this.pos, this.audioClipName, this.mode, this.distance, this.entityId, this.volumeScale);
			return;
		}
		_world.gameManager.PlaySoundAtPositionClient(this.pos, this.audioClipName, this.mode, this.distance, this.volumeScale);
	}

	// Token: 0x040032A9 RID: 12969
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 pos;

	// Token: 0x040032AA RID: 12970
	[PublicizedFrom(EAccessModifier.Private)]
	public string audioClipName;

	// Token: 0x040032AB RID: 12971
	[PublicizedFrom(EAccessModifier.Private)]
	public AudioRolloffMode mode;

	// Token: 0x040032AC RID: 12972
	[PublicizedFrom(EAccessModifier.Private)]
	public int distance;

	// Token: 0x040032AD RID: 12973
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityId;

	// Token: 0x040032AE RID: 12974
	[PublicizedFrom(EAccessModifier.Private)]
	public float volumeScale;
}
