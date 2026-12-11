using System;
using System.IO;

namespace SDF
{
	// Token: 0x020016F3 RID: 5875
	public class SdfBinary : SdfTag
	{
		// Token: 0x0600B800 RID: 47104 RVA: 0x00442945 File Offset: 0x00440B45
		public SdfBinary(string _name, string _value)
		{
			base.TagType = SdfTagType.Binary;
			base.Name = _name;
			base.Value = _value;
		}

		// Token: 0x0600B801 RID: 47105 RVA: 0x00442962 File Offset: 0x00440B62
		public override void WritePayload(BinaryWriter bw)
		{
			bw.Write((short)Utils.ToBase64(base.Value.ToString()).Length);
			bw.Write(Utils.ToBase64((string)base.Value));
		}
	}
}
