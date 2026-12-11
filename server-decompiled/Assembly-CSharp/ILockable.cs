using System;
using System.Collections.Generic;

// Token: 0x02000180 RID: 384
public interface ILockable
{
	// Token: 0x06000B6C RID: 2924
	bool IsLocked();

	// Token: 0x06000B6D RID: 2925
	void SetLocked(bool _isLocked);

	// Token: 0x06000B6E RID: 2926
	PlatformUserIdentifierAbs GetOwner();

	// Token: 0x06000B6F RID: 2927
	void SetOwner(PlatformUserIdentifierAbs _userIdentifier);

	// Token: 0x06000B70 RID: 2928
	bool IsUserAllowed(PlatformUserIdentifierAbs _userIdentifier);

	// Token: 0x06000B71 RID: 2929
	List<PlatformUserIdentifierAbs> GetUsers();

	// Token: 0x06000B72 RID: 2930
	bool LocalPlayerIsOwner();

	// Token: 0x06000B73 RID: 2931
	bool IsOwner(PlatformUserIdentifierAbs _userIdentifier);

	// Token: 0x06000B74 RID: 2932
	bool HasPassword();

	// Token: 0x06000B75 RID: 2933
	bool SetPasswordHash(string _passwordHash, PlatformUserIdentifierAbs _userIdentifier);

	// Token: 0x06000B76 RID: 2934
	bool CheckPasswordHash(string _password, PlatformUserIdentifierAbs _userIdentifier);

	// Token: 0x06000B77 RID: 2935
	string GetPasswordHash();

	// Token: 0x06000B78 RID: 2936 RVA: 0x00048B00 File Offset: 0x00046D00
	string GetHashForPassword(string _password)
	{
		return _password.GetStableHashCode().ToString("X8");
	}
}
