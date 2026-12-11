using System;
using System.IO;
using UnityEngine;

// Token: 0x02001455 RID: 5205
public interface IBinaryReaderOrWriter
{
	// Token: 0x17001350 RID: 4944
	// (get) Token: 0x0600A312 RID: 41746
	Stream BaseStream { get; }

	// Token: 0x0600A313 RID: 41747
	bool ReadWrite(bool _value);

	// Token: 0x0600A314 RID: 41748
	byte ReadWrite(byte _value);

	// Token: 0x0600A315 RID: 41749
	sbyte ReadWrite(sbyte _value);

	// Token: 0x0600A316 RID: 41750
	char ReadWrite(char _value);

	// Token: 0x0600A317 RID: 41751
	short ReadWrite(short _value);

	// Token: 0x0600A318 RID: 41752
	ushort ReadWrite(ushort _value);

	// Token: 0x0600A319 RID: 41753
	int ReadWrite(int _value);

	// Token: 0x0600A31A RID: 41754
	uint ReadWrite(uint _value);

	// Token: 0x0600A31B RID: 41755
	long ReadWrite(long _value);

	// Token: 0x0600A31C RID: 41756
	ulong ReadWrite(ulong _value);

	// Token: 0x0600A31D RID: 41757
	float ReadWrite(float _value);

	// Token: 0x0600A31E RID: 41758
	double ReadWrite(double _value);

	// Token: 0x0600A31F RID: 41759
	decimal ReadWrite(decimal _value);

	// Token: 0x0600A320 RID: 41760
	string ReadWrite(string _value);

	// Token: 0x0600A321 RID: 41761
	void ReadWrite(byte[] _buffer, int _index, int _count);

	// Token: 0x0600A322 RID: 41762
	Vector3 ReadWrite(Vector3 _value);
}
