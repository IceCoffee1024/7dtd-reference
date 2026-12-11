using System;
using System.IO;

namespace SDF
{
	// Token: 0x020016F0 RID: 5872
	public class SdfInt : SdfTag
	{
		// Token: 0x0600B7FA RID: 47098 RVA: 0x00442861 File Offset: 0x00440A61
		public SdfInt(string _name, int _value)
		{
			base.TagType = SdfTagType.Int;
			base.Name = _name;
			base.Value = _value;
		}

		// Token: 0x0600B7FB RID: 47099 RVA: 0x00442883 File Offset: 0x00440A83
		public override void WritePayload(BinaryWriter bw)
		{
			bw.Write((int)base.Value);
		}
	}
}
