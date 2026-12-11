using System;
using Twitch;
using UnityEngine.Scripting;

// Token: 0x0200086C RID: 2156
[Preserve]
public class NetPackageTwitchVoteScheduling : NetPackage
{
	// Token: 0x06003E82 RID: 16002 RVA: 0x0012BD11 File Offset: 0x00129F11
	public NetPackageTwitchVoteScheduling Setup()
	{
		return this;
	}

	// Token: 0x06003E83 RID: 16003 RVA: 0x000027FC File Offset: 0x000009FC
	public override void read(PooledBinaryReader _br)
	{
	}

	// Token: 0x06003E84 RID: 16004 RVA: 0x0017DB13 File Offset: 0x0017BD13
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
	}

	// Token: 0x06003E85 RID: 16005 RVA: 0x0018C9C4 File Offset: 0x0018ABC4
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			TwitchVoteScheduler.Current.AddParticipant(base.Sender.entityId);
			return;
		}
		TwitchManager.Current.VotingManager.RequestApprovedToStart();
	}
}
