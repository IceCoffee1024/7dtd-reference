using System;

namespace Platform
{
	// Token: 0x02001C1C RID: 7196
	public struct CensoredTextResult
	{
		// Token: 0x17001B21 RID: 6945
		// (get) Token: 0x0600D640 RID: 54848 RVA: 0x004D3262 File Offset: 0x004D1462
		public readonly bool Success { get; }

		// Token: 0x17001B22 RID: 6946
		// (get) Token: 0x0600D641 RID: 54849 RVA: 0x004D326A File Offset: 0x004D146A
		public readonly string OriginalText { get; }

		// Token: 0x17001B23 RID: 6947
		// (get) Token: 0x0600D642 RID: 54850 RVA: 0x004D3272 File Offset: 0x004D1472
		public readonly string CensoredText { get; }

		// Token: 0x0600D643 RID: 54851 RVA: 0x004D327A File Offset: 0x004D147A
		public CensoredTextResult(bool _success, string _originalText, string _censoredText)
		{
			this.Success = _success;
			this.OriginalText = _originalText;
			this.CensoredText = _censoredText;
		}
	}
}
