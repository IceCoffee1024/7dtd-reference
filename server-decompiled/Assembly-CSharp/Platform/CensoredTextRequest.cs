using System;

namespace Platform
{
	// Token: 0x02001C1B RID: 7195
	public struct CensoredTextRequest
	{
		// Token: 0x17001B1E RID: 6942
		// (get) Token: 0x0600D63B RID: 54843 RVA: 0x004D3225 File Offset: 0x004D1425
		public readonly string Input { get; }

		// Token: 0x17001B1F RID: 6943
		// (get) Token: 0x0600D63C RID: 54844 RVA: 0x004D322D File Offset: 0x004D142D
		// (set) Token: 0x0600D63D RID: 54845 RVA: 0x004D3235 File Offset: 0x004D1435
		public int CensoredLength { readonly get; set; }

		// Token: 0x17001B20 RID: 6944
		// (get) Token: 0x0600D63E RID: 54846 RVA: 0x004D323E File Offset: 0x004D143E
		public readonly Action<CensoredTextResult> Callback { get; }

		// Token: 0x0600D63F RID: 54847 RVA: 0x004D3246 File Offset: 0x004D1446
		public CensoredTextRequest(string _input, Action<CensoredTextResult> _callback)
		{
			this.Input = _input;
			this.CensoredLength = _input.Length;
			this.Callback = _callback;
		}
	}
}
