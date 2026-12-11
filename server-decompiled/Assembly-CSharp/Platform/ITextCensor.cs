using System;

namespace Platform
{
	// Token: 0x02001C1A RID: 7194
	public interface ITextCensor
	{
		// Token: 0x0600D638 RID: 54840
		void Init(IPlatform _owner);

		// Token: 0x0600D639 RID: 54841
		void Update();

		// Token: 0x0600D63A RID: 54842
		void CensorProfanity(string _input, PlatformUserIdentifierAbs _author, Action<CensoredTextResult> _censoredCallback);
	}
}
