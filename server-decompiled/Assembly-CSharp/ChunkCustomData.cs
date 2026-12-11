using System;
using System.IO;

// Token: 0x02000B3D RID: 2877
public class ChunkCustomData
{
	// Token: 0x0600566D RID: 22125 RVA: 0x0000640C File Offset: 0x0000460C
	public ChunkCustomData()
	{
	}

	// Token: 0x0600566E RID: 22126 RVA: 0x002136AD File Offset: 0x002118AD
	public ChunkCustomData(string _key, ulong _expiresInWorldTime, bool _isSavedToNetwork)
	{
		this.key = _key;
		this.expiresInWorldTime = _expiresInWorldTime;
		this.isSavedToNetwork = _isSavedToNetwork;
	}

	// Token: 0x0600566F RID: 22127 RVA: 0x002136CC File Offset: 0x002118CC
	public void Read(BinaryReader _br)
	{
		this.key = _br.ReadString();
		this.expiresInWorldTime = _br.ReadUInt64();
		this.isSavedToNetwork = _br.ReadBoolean();
		int num = (int)_br.ReadUInt16();
		if (num > 0)
		{
			this.data = _br.ReadBytes(num);
			return;
		}
		this.data = null;
	}

	// Token: 0x06005670 RID: 22128 RVA: 0x00213720 File Offset: 0x00211920
	public void Write(BinaryWriter _bw)
	{
		_bw.Write(this.key);
		_bw.Write(this.expiresInWorldTime);
		_bw.Write(this.isSavedToNetwork);
		if (this.TriggerWriteDataDelegate != null)
		{
			this.TriggerWriteDataDelegate();
		}
		_bw.Write((ushort)((this.data != null) ? this.data.Length : 0));
		if (this.data != null && this.data.Length != 0)
		{
			_bw.Write(this.data);
		}
	}

	// Token: 0x06005671 RID: 22129 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void OnRemove(Chunk chunk)
	{
	}

	// Token: 0x040042F9 RID: 17145
	public string key;

	// Token: 0x040042FA RID: 17146
	public ulong expiresInWorldTime;

	// Token: 0x040042FB RID: 17147
	public bool isSavedToNetwork;

	// Token: 0x040042FC RID: 17148
	public byte[] data;

	// Token: 0x040042FD RID: 17149
	public ChunkCustomData.TriggerWriteData TriggerWriteDataDelegate;

	// Token: 0x02000B3E RID: 2878
	// (Invoke) Token: 0x06005673 RID: 22131
	public delegate void TriggerWriteData();
}
