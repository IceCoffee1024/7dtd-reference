using System;
using System.IO;

namespace SDF
{
	// Token: 0x020016EF RID: 5871
	public class SdfFloat : SdfTag
	{
		// Token: 0x0600B7F8 RID: 47096 RVA: 0x0044282C File Offset: 0x00440A2C
		public SdfFloat(string _name, float _value)
		{
			base.TagType = SdfTagType.Float;
			base.Name = _name;
			base.Value = _value;
		}

		// Token: 0x0600B7F9 RID: 47097 RVA: 0x0044284E File Offset: 0x00440A4E
		public override void WritePayload(BinaryWriter bw)
		{
			bw.Write((float)base.Value);
		}
	}
}
