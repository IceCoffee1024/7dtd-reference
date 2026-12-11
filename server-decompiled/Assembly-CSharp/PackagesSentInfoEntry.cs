using System;
using System.Collections.Generic;

// Token: 0x020007A4 RID: 1956
public class PackagesSentInfoEntry
{
	// Token: 0x04002FAE RID: 12206
	public List<NetPackageInfo> packages;

	// Token: 0x04002FAF RID: 12207
	public int count;

	// Token: 0x04002FB0 RID: 12208
	public long uncompressedSize;

	// Token: 0x04002FB1 RID: 12209
	public long compressedSize;

	// Token: 0x04002FB2 RID: 12210
	public bool bCompressed;

	// Token: 0x04002FB3 RID: 12211
	public float timestamp;

	// Token: 0x04002FB4 RID: 12212
	public string client;
}
