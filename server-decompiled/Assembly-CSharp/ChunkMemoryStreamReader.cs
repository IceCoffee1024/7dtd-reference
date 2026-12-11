using System;
using System.IO;

// Token: 0x02000BA9 RID: 2985
[PublicizedFrom(EAccessModifier.Internal)]
public class ChunkMemoryStreamReader : MemoryStream
{
	// Token: 0x060059E3 RID: 23011 RVA: 0x0022971B File Offset: 0x0022791B
	public ChunkMemoryStreamReader()
		: this(new byte[512000])
	{
	}

	// Token: 0x060059E4 RID: 23012 RVA: 0x0022972D File Offset: 0x0022792D
	[PublicizedFrom(EAccessModifier.Private)]
	public ChunkMemoryStreamReader(byte[] _buffer)
		: base(_buffer)
	{
	}

	// Token: 0x060059E5 RID: 23013 RVA: 0x00229736 File Offset: 0x00227936
	public override void Close()
	{
		this.Seek(0L, SeekOrigin.Begin);
	}
}
