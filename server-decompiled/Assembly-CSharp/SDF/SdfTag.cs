using System;
using System.IO;

namespace SDF
{
	// Token: 0x020016F5 RID: 5877
	public abstract class SdfTag
	{
		// Token: 0x17001704 RID: 5892
		// (get) Token: 0x0600B804 RID: 47108 RVA: 0x004429D9 File Offset: 0x00440BD9
		// (set) Token: 0x0600B805 RID: 47109 RVA: 0x004429E1 File Offset: 0x00440BE1
		public SdfTagType TagType { get; set; }

		// Token: 0x17001705 RID: 5893
		// (get) Token: 0x0600B806 RID: 47110 RVA: 0x004429EA File Offset: 0x00440BEA
		// (set) Token: 0x0600B807 RID: 47111 RVA: 0x004429F2 File Offset: 0x00440BF2
		public string Name { get; set; }

		// Token: 0x17001706 RID: 5894
		// (get) Token: 0x0600B808 RID: 47112 RVA: 0x004429FB File Offset: 0x00440BFB
		// (set) Token: 0x0600B809 RID: 47113 RVA: 0x00442A03 File Offset: 0x00440C03
		public object Value { get; set; }

		// Token: 0x0600B80A RID: 47114
		public abstract void WritePayload(BinaryWriter bw);

		// Token: 0x0600B80B RID: 47115 RVA: 0x0000640C File Offset: 0x0000460C
		[PublicizedFrom(EAccessModifier.Protected)]
		public SdfTag()
		{
		}
	}
}
