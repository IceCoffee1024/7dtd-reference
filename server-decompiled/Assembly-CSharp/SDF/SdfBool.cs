using System;
using System.IO;

namespace SDF
{
	// Token: 0x020016F2 RID: 5874
	public class SdfBool : SdfTag
	{
		// Token: 0x0600B7FE RID: 47102 RVA: 0x00442910 File Offset: 0x00440B10
		public SdfBool(string _name, bool _value)
		{
			base.TagType = SdfTagType.Bool;
			base.Name = _name;
			base.Value = _value;
		}

		// Token: 0x0600B7FF RID: 47103 RVA: 0x00442932 File Offset: 0x00440B32
		public override void WritePayload(BinaryWriter bw)
		{
			bw.Write((bool)base.Value);
		}
	}
}
