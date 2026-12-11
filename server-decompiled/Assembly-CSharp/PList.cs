using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x020014B1 RID: 5297
public class PList<T> : List<T>
{
	// Token: 0x0600A5AE RID: 42414 RVA: 0x003DDE6A File Offset: 0x003DC06A
	public PList()
		: this(1U)
	{
	}

	// Token: 0x0600A5AF RID: 42415 RVA: 0x003DDE73 File Offset: 0x003DC073
	public PList(uint _saveVersion)
	{
		this.saveVersion = _saveVersion;
	}

	// Token: 0x0600A5B0 RID: 42416 RVA: 0x003DDE90 File Offset: 0x003DC090
	public void Write(BinaryWriter _bw)
	{
		_bw.Write((ushort)base.Count);
		_bw.Write((byte)this.saveVersion);
		foreach (T t in this)
		{
			this.writeElement(_bw, t);
		}
	}

	// Token: 0x0600A5B1 RID: 42417 RVA: 0x003DDF00 File Offset: 0x003DC100
	public void Read(BinaryReader _br)
	{
		base.Clear();
		int num = (int)_br.ReadUInt16();
		uint num2 = (uint)_br.ReadByte();
		for (int i = 0; i < num; i++)
		{
			T t = this.readElement(_br, num2);
			base.Add(t);
		}
	}

	// Token: 0x0600A5B2 RID: 42418 RVA: 0x003DDF42 File Offset: 0x003DC142
	public void MarkToRemove(T _v)
	{
		this.toRemove.Add(_v);
	}

	// Token: 0x0600A5B3 RID: 42419 RVA: 0x003DDF50 File Offset: 0x003DC150
	public void RemoveAllMarked()
	{
		foreach (T t in this.toRemove)
		{
			base.Remove(t);
		}
		this.toRemove.Clear();
	}

	// Token: 0x04007BBE RID: 31678
	public Action<BinaryWriter, T> writeElement;

	// Token: 0x04007BBF RID: 31679
	public Func<BinaryReader, uint, T> readElement;

	// Token: 0x04007BC0 RID: 31680
	[PublicizedFrom(EAccessModifier.Protected)]
	public uint saveVersion;

	// Token: 0x04007BC1 RID: 31681
	[PublicizedFrom(EAccessModifier.Protected)]
	public List<T> toRemove = new List<T>();
}
