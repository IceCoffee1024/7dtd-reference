using System;
using System.IO;

namespace SDF
{
	// Token: 0x020016F4 RID: 5876
	public class SdfByteArray : SdfTag
	{
		// Token: 0x0600B802 RID: 47106 RVA: 0x00442996 File Offset: 0x00440B96
		public SdfByteArray(string _name, byte[] _value)
		{
			base.TagType = SdfTagType.ByteArray;
			base.Name = _name;
			base.Value = _value;
		}

		// Token: 0x0600B803 RID: 47107 RVA: 0x004429B3 File Offset: 0x00440BB3
		public override void WritePayload(BinaryWriter bw)
		{
			bw.Write(((byte[])base.Value).Length);
			bw.Write((byte[])base.Value);
		}
	}
}
