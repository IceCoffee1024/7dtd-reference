using System;

// Token: 0x0200058D RID: 1421
public interface ILockTarget : IHasWorldAddress
{
	// Token: 0x06002EB4 RID: 11956 RVA: 0x00010C96 File Offset: 0x0000EE96
	bool IsSharedLock(ushort _channel)
	{
		return false;
	}

	// Token: 0x06002EB5 RID: 11957 RVA: 0x000027FC File Offset: 0x000009FC
	void OnLockRequestLocal(PooledBinaryWriter _bwLocalContext, ushort _channel)
	{
	}

	// Token: 0x06002EB6 RID: 11958 RVA: 0x0001FF61 File Offset: 0x0001E161
	bool OnLockRequestServer(int _lockingPlayerID, PooledBinaryReader _brLocalContext, ushort _channel)
	{
		return true;
	}

	// Token: 0x06002EB7 RID: 11959 RVA: 0x000027FC File Offset: 0x000009FC
	void OnLockResponseServer(int _lockingPlayerID, PooledBinaryWriter _bwServerContext, ushort _channel)
	{
	}

	// Token: 0x06002EB8 RID: 11960 RVA: 0x00045D0C File Offset: 0x00043F0C
	bool OnLockResponseLocal(bool _success, PooledBinaryReader _brServerContext, ushort _channel)
	{
		return LocalPlayerUI.GetUIForPrimaryPlayer() != null;
	}

	// Token: 0x06002EB9 RID: 11961 RVA: 0x000027FC File Offset: 0x000009FC
	void OnUnlockedServer(int _unlockingPlayerId, ushort _channel)
	{
	}
}
