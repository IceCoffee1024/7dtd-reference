using System;
using System.Text;

// Token: 0x020013E5 RID: 5093
public static class ByteLengthUtils
{
	// Token: 0x0600A009 RID: 40969 RVA: 0x003C7D78 File Offset: 0x003C5F78
	[PublicizedFrom(EAccessModifier.Private)]
	public static int GetBinaryWriter7BitEncodedIntLength(int value)
	{
		int num = 0;
		for (uint num2 = (uint)value; num2 >= 128U; num2 >>= 7)
		{
			num++;
		}
		return num + 1;
	}

	// Token: 0x0600A00A RID: 40970 RVA: 0x003C7DA0 File Offset: 0x003C5FA0
	public static int GetBinaryWriterLength(this string text, Encoding encoding)
	{
		int byteCount = encoding.GetByteCount(text);
		return ByteLengthUtils.GetBinaryWriter7BitEncodedIntLength(byteCount) + byteCount;
	}
}
