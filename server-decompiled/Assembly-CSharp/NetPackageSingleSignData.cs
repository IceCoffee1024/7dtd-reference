using System;
using UnityEngine.Scripting;

// Token: 0x0200085D RID: 2141
[Preserve]
public class NetPackageSingleSignData : NetPackage
{
	// Token: 0x06003E34 RID: 15924 RVA: 0x0018B597 File Offset: 0x00189797
	public NetPackageSingleSignData Setup(string _libraryId, byte[] _signBlob)
	{
		this.libraryId = _libraryId;
		this.signBlob = _signBlob;
		return this;
	}

	// Token: 0x06003E35 RID: 15925 RVA: 0x0018B5A8 File Offset: 0x001897A8
	public override void read(PooledBinaryReader _br)
	{
		this.libraryId = _br.ReadString();
		int num = _br.ReadInt32();
		if (num > 0)
		{
			this.signBlob = new byte[num];
			_br.ReadExact(this.signBlob);
			return;
		}
		this.signBlob = null;
	}

	// Token: 0x06003E36 RID: 15926 RVA: 0x0018B5F4 File Offset: 0x001897F4
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.libraryId);
		int num = ((this.signBlob != null) ? this.signBlob.Length : 0);
		_bw.Write(num);
		if (num > 0)
		{
			_bw.Write(this.signBlob);
		}
	}

	// Token: 0x06003E37 RID: 15927 RVA: 0x0018B640 File Offset: 0x00189840
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (this.signBlob == null)
		{
			Log.Warning("[NetPackageSingleSignData] Received an empty sign blob for library '" + this.libraryId + "'; ignoring.");
			return;
		}
		SignDataManager.Instance.ProcessSignReceived(this.libraryId, this.signBlob);
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(this, false, -1, base.Sender.entityId, -1, null, 192, false);
		}
	}

	// Token: 0x0400329C RID: 12956
	[PublicizedFrom(EAccessModifier.Private)]
	public string libraryId;

	// Token: 0x0400329D RID: 12957
	[PublicizedFrom(EAccessModifier.Private)]
	public byte[] signBlob;
}
