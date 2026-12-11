using System;

namespace SharpEXR
{
	// Token: 0x0200171B RID: 5915
	public class Channel
	{
		// Token: 0x1700172E RID: 5934
		// (get) Token: 0x0600B88F RID: 47247 RVA: 0x0044479E File Offset: 0x0044299E
		// (set) Token: 0x0600B890 RID: 47248 RVA: 0x004447A6 File Offset: 0x004429A6
		public string Name { get; set; }

		// Token: 0x1700172F RID: 5935
		// (get) Token: 0x0600B891 RID: 47249 RVA: 0x004447AF File Offset: 0x004429AF
		// (set) Token: 0x0600B892 RID: 47250 RVA: 0x004447B7 File Offset: 0x004429B7
		public PixelType Type { get; set; }

		// Token: 0x17001730 RID: 5936
		// (get) Token: 0x0600B893 RID: 47251 RVA: 0x004447C0 File Offset: 0x004429C0
		// (set) Token: 0x0600B894 RID: 47252 RVA: 0x004447C8 File Offset: 0x004429C8
		public bool Linear { get; set; }

		// Token: 0x17001731 RID: 5937
		// (get) Token: 0x0600B895 RID: 47253 RVA: 0x004447D1 File Offset: 0x004429D1
		// (set) Token: 0x0600B896 RID: 47254 RVA: 0x004447D9 File Offset: 0x004429D9
		public int XSampling { get; set; }

		// Token: 0x17001732 RID: 5938
		// (get) Token: 0x0600B897 RID: 47255 RVA: 0x004447E2 File Offset: 0x004429E2
		// (set) Token: 0x0600B898 RID: 47256 RVA: 0x004447EA File Offset: 0x004429EA
		public int YSampling { get; set; }

		// Token: 0x17001733 RID: 5939
		// (get) Token: 0x0600B899 RID: 47257 RVA: 0x004447F3 File Offset: 0x004429F3
		// (set) Token: 0x0600B89A RID: 47258 RVA: 0x004447FB File Offset: 0x004429FB
		public byte[] Reserved { get; set; }

		// Token: 0x0600B89B RID: 47259 RVA: 0x00444804 File Offset: 0x00442A04
		public Channel(string name, PixelType type, bool linear, int xSampling, int ySampling)
			: this(name, type, linear, 0, 0, 0, xSampling, ySampling)
		{
		}

		// Token: 0x0600B89C RID: 47260 RVA: 0x00444821 File Offset: 0x00442A21
		public Channel(string name, PixelType type, bool linear, byte reserved0, byte reserved1, byte reserved2, int xSampling, int ySampling)
		{
			this.Name = name;
			this.Type = type;
			this.Linear = linear;
			this.Reserved = new byte[] { reserved0, reserved1, reserved2 };
		}

		// Token: 0x0600B89D RID: 47261 RVA: 0x00444859 File Offset: 0x00442A59
		public override string ToString()
		{
			return string.Format("{0} {1} {2}", base.GetType().Name, this.Name, this.Type);
		}
	}
}
