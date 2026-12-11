using System;
using System.IO;

// Token: 0x020013D9 RID: 5081
public static class BinaryReaderExtensions
{
	// Token: 0x06009FC2 RID: 40898 RVA: 0x003C64B0 File Offset: 0x003C46B0
	public static bool TryReadAllBytes(this BinaryReader reader, Span<byte> dest)
	{
		int num;
		return reader.TryReadAllBytes(dest, out num);
	}

	// Token: 0x06009FC3 RID: 40899 RVA: 0x003C64C8 File Offset: 0x003C46C8
	public static bool TryReadAllBytes(this BinaryReader reader, Span<byte> dest, out int totalBytesRead)
	{
		int num2;
		for (totalBytesRead = 0; totalBytesRead < dest.Length; totalBytesRead += num2)
		{
			Span<byte> span = dest;
			int num = totalBytesRead;
			num2 = reader.Read(span.Slice(num, span.Length - num));
			if (num2 <= 0)
			{
				return false;
			}
		}
		return true;
	}
}
