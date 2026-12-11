using System;

// Token: 0x02000C7F RID: 3199
public interface ITileEntitySignable : ITileEntity, ILockTarget, IHasWorldAddress
{
	// Token: 0x060060BA RID: 24762
	void SetText(AuthoredText _authoredText, bool _syncData = true);

	// Token: 0x060060BB RID: 24763
	void SetText(string _text, bool _syncData = true, PlatformUserIdentifierAbs _signingPlayer = null);

	// Token: 0x060060BC RID: 24764
	AuthoredText GetAuthoredText();

	// Token: 0x060060BD RID: 24765
	bool CanRenderString(string _text);
}
