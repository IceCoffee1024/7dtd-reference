using System;
using System.Collections.Generic;

// Token: 0x020008DD RID: 2269
public class PartyManager
{
	// Token: 0x170006F2 RID: 1778
	// (get) Token: 0x06004122 RID: 16674 RVA: 0x0019988C File Offset: 0x00197A8C
	public static PartyManager Current
	{
		get
		{
			PartyManager partyManager;
			if ((partyManager = PartyManager.instance) == null)
			{
				partyManager = (PartyManager.instance = new PartyManager());
			}
			return partyManager;
		}
	}

	// Token: 0x170006F3 RID: 1779
	// (get) Token: 0x06004123 RID: 16675 RVA: 0x001998A2 File Offset: 0x00197AA2
	public static bool HasInstance
	{
		get
		{
			return PartyManager.instance != null;
		}
	}

	// Token: 0x06004124 RID: 16676 RVA: 0x001998AC File Offset: 0x00197AAC
	[PublicizedFrom(EAccessModifier.Private)]
	public PartyManager()
	{
		this.voice = PartyVoice.Instance;
	}

	// Token: 0x06004125 RID: 16677 RVA: 0x001998CC File Offset: 0x00197ACC
	public Party CreateParty()
	{
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			return null;
		}
		Party party = new Party();
		int num = this.nextPartyID + 1;
		this.nextPartyID = num;
		party.PartyID = num;
		Party party2 = party;
		this.partyList.Add(party2);
		return party2;
	}

	// Token: 0x06004126 RID: 16678 RVA: 0x00199914 File Offset: 0x00197B14
	public Party CreateClientParty(World world, int partyID, int leaderIndex, int[] partyMembers, string voiceLobbyId)
	{
		Party party = new Party
		{
			PartyID = partyID,
			LeaderIndex = leaderIndex,
			VoiceLobbyId = voiceLobbyId
		};
		this.partyList.Add(party);
		party.UpdateMemberList(world, partyMembers);
		return party;
	}

	// Token: 0x06004127 RID: 16679 RVA: 0x00199953 File Offset: 0x00197B53
	public void RemoveParty(Party party)
	{
		if (this.partyList.Contains(party))
		{
			this.partyList.Remove(party);
		}
	}

	// Token: 0x06004128 RID: 16680 RVA: 0x00199970 File Offset: 0x00197B70
	public Party GetParty(int partyID)
	{
		for (int i = 0; i < this.partyList.Count; i++)
		{
			if (this.partyList[i].PartyID == partyID)
			{
				return this.partyList[i];
			}
		}
		return null;
	}

	// Token: 0x06004129 RID: 16681 RVA: 0x001999B5 File Offset: 0x00197BB5
	public void Cleanup()
	{
		this.partyList.Clear();
		this.nextPartyID = 0;
	}

	// Token: 0x0600412A RID: 16682 RVA: 0x001999C9 File Offset: 0x00197BC9
	public void Update()
	{
		this.voice.Update();
	}

	// Token: 0x04003518 RID: 13592
	[PublicizedFrom(EAccessModifier.Private)]
	public static PartyManager instance;

	// Token: 0x04003519 RID: 13593
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly PartyVoice voice;

	// Token: 0x0400351A RID: 13594
	[PublicizedFrom(EAccessModifier.Private)]
	public int nextPartyID;

	// Token: 0x0400351B RID: 13595
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<Party> partyList = new List<Party>();
}
