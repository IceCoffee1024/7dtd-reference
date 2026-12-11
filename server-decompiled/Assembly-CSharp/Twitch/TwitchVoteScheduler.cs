using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x020018D6 RID: 6358
	public class TwitchVoteScheduler
	{
		// Token: 0x170018A1 RID: 6305
		// (get) Token: 0x0600C3C9 RID: 50121 RVA: 0x004820DC File Offset: 0x004802DC
		public static TwitchVoteScheduler Current
		{
			get
			{
				if (TwitchVoteScheduler.instance == null)
				{
					TwitchVoteScheduler.instance = new TwitchVoteScheduler();
				}
				return TwitchVoteScheduler.instance;
			}
		}

		// Token: 0x170018A2 RID: 6306
		// (get) Token: 0x0600C3CA RID: 50122 RVA: 0x004820F4 File Offset: 0x004802F4
		public static bool HasInstance
		{
			get
			{
				return TwitchVoteScheduler.instance != null;
			}
		}

		// Token: 0x0600C3CB RID: 50123 RVA: 0x004820FE File Offset: 0x004802FE
		[PublicizedFrom(EAccessModifier.Private)]
		public TwitchVoteScheduler()
		{
		}

		// Token: 0x0600C3CC RID: 50124 RVA: 0x00482111 File Offset: 0x00480311
		public void Cleanup()
		{
			this.ClearParticipants();
			TwitchVoteScheduler.instance = null;
		}

		// Token: 0x0600C3CD RID: 50125 RVA: 0x0048211F File Offset: 0x0048031F
		public void AddParticipant(int entityID)
		{
			if (!this.votingParticipants.Contains(entityID))
			{
				this.votingParticipants.Add(entityID);
			}
		}

		// Token: 0x0600C3CE RID: 50126 RVA: 0x0048213B File Offset: 0x0048033B
		public void ClearParticipants()
		{
			this.votingParticipants.Clear();
		}

		// Token: 0x0600C3CF RID: 50127 RVA: 0x000027FC File Offset: 0x000009FC
		public void Init()
		{
		}

		// Token: 0x0600C3D0 RID: 50128 RVA: 0x00482148 File Offset: 0x00480348
		public void Update(float deltaTime)
		{
			if (GameManager.Instance.World == null || GameManager.Instance.World.Players == null || GameManager.Instance.World.Players.Count == 0)
			{
				return;
			}
			if (this.nextVoteTime > 0f)
			{
				this.nextVoteTime -= deltaTime;
			}
			if (this.votingParticipants.Count == 0)
			{
				return;
			}
			if (this.nextVoteTime <= 0f)
			{
				if (GameManager.Instance.World.GetPrimaryPlayerId() == this.votingParticipants[0])
				{
					TwitchManager.Current.VotingManager.RequestApprovedToStart();
				}
				else
				{
					SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageTwitchVoteScheduling>().Setup(), false, this.votingParticipants[0], -1, -1, null, 192, false);
				}
				this.votingParticipants.RemoveAt(0);
				this.nextVoteTime = 3f;
			}
		}

		// Token: 0x040093E1 RID: 37857
		[PublicizedFrom(EAccessModifier.Private)]
		public static TwitchVoteScheduler instance;

		// Token: 0x040093E2 RID: 37858
		[PublicizedFrom(EAccessModifier.Private)]
		public List<int> votingParticipants = new List<int>();

		// Token: 0x040093E3 RID: 37859
		[PublicizedFrom(EAccessModifier.Private)]
		public float nextVoteTime;
	}
}
