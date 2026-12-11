using System;
using System.IO;

// Token: 0x020003CB RID: 971
public class WaveReader
{
	// Token: 0x06001D1A RID: 7450 RVA: 0x000AF4A0 File Offset: 0x000AD6A0
	public WaveReader(string _fileName)
	{
		this.filename = _fileName;
		this.buffer = MemoryPools.poolByte.Alloc(8192);
		using (BinaryReader binaryReader = new BinaryReader(SdFile.Open(this.filename, FileMode.Open, FileAccess.Read, FileShare.Read)))
		{
			string text = new string(binaryReader.ReadChars(88));
			this.position = (this.dataStartPos = text.IndexOf("data") + 8);
		}
	}

	// Token: 0x17000379 RID: 889
	// (set) Token: 0x06001D1B RID: 7451 RVA: 0x000AF52C File Offset: 0x000AD72C
	public int Position
	{
		set
		{
			this.position = this.dataStartPos + value;
		}
	}

	// Token: 0x06001D1C RID: 7452 RVA: 0x000AF53C File Offset: 0x000AD73C
	public void Read(float[] data, int count)
	{
		using (BinaryReader binaryReader = new BinaryReader(SdFile.Open(this.filename, FileMode.Open, FileAccess.Read, FileShare.Read)))
		{
			binaryReader.BaseStream.Position = (long)this.position;
			binaryReader.Read(this.buffer, 0, 8192);
			for (int i = 0; i < data.Length; i++)
			{
				short num = BitConverter.ToInt16(this.buffer, 2 * i);
				data[i] = (float)num / 32767f;
			}
		}
	}

	// Token: 0x06001D1D RID: 7453 RVA: 0x000AF5C8 File Offset: 0x000AD7C8
	public void Cleanup()
	{
		MemoryPools.poolByte.Free(this.buffer);
		this.buffer = null;
	}

	// Token: 0x0400130A RID: 4874
	[PublicizedFrom(EAccessModifier.Private)]
	public string filename;

	// Token: 0x0400130B RID: 4875
	[PublicizedFrom(EAccessModifier.Private)]
	public const int bufferSize = 8192;

	// Token: 0x0400130C RID: 4876
	[PublicizedFrom(EAccessModifier.Private)]
	public byte[] buffer;

	// Token: 0x0400130D RID: 4877
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int dataStartPos;

	// Token: 0x0400130E RID: 4878
	[PublicizedFrom(EAccessModifier.Private)]
	public int position;
}
