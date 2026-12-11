using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x0200185F RID: 6239
	public class TwitchActionManager
	{
		// Token: 0x17001812 RID: 6162
		// (get) Token: 0x0600C0C2 RID: 49346 RVA: 0x0046F00A File Offset: 0x0046D20A
		public static TwitchActionManager Current
		{
			get
			{
				if (TwitchActionManager.instance == null)
				{
					TwitchActionManager.instance = new TwitchActionManager();
				}
				return TwitchActionManager.instance;
			}
		}

		// Token: 0x17001813 RID: 6163
		// (get) Token: 0x0600C0C3 RID: 49347 RVA: 0x0046F022 File Offset: 0x0046D222
		public static bool HasInstance
		{
			get
			{
				return TwitchActionManager.instance != null;
			}
		}

		// Token: 0x0600C0C4 RID: 49348 RVA: 0x0046F02C File Offset: 0x0046D22C
		[PublicizedFrom(EAccessModifier.Private)]
		public TwitchActionManager()
		{
		}

		// Token: 0x0600C0C5 RID: 49349 RVA: 0x0046F03F File Offset: 0x0046D23F
		public void Cleanup()
		{
			if (TwitchActionManager.TwitchActions != null)
			{
				TwitchActionManager.TwitchActions.Clear();
			}
			if (TwitchActionManager.TwitchVotes != null)
			{
				TwitchActionManager.TwitchVotes.Clear();
			}
			this.CategoryList.Clear();
			if (TwitchManager.HasInstance)
			{
				TwitchManager.Current.CleanupData();
			}
		}

		// Token: 0x0600C0C6 RID: 49350 RVA: 0x0046F07F File Offset: 0x0046D27F
		public void AddAction(TwitchAction action)
		{
			if (!TwitchActionManager.TwitchActions.ContainsKey(action.Name))
			{
				TwitchActionManager.TwitchActions.Add(action.Name, action);
			}
		}

		// Token: 0x0600C0C7 RID: 49351 RVA: 0x0046F0A4 File Offset: 0x0046D2A4
		public void AddVoteClass(TwitchVote vote)
		{
			TwitchActionManager.TwitchVotes.Add(vote.VoteName, vote);
		}

		// Token: 0x0600C0C8 RID: 49352 RVA: 0x0046F0B8 File Offset: 0x0046D2B8
		public int GetCategoryIndex(string categoryName)
		{
			for (int i = 0; i < this.CategoryList.Count; i++)
			{
				if (categoryName.StartsWith(this.CategoryList[i].Name))
				{
					return i;
				}
			}
			return 9999;
		}

		// Token: 0x0600C0C9 RID: 49353 RVA: 0x0046F0FC File Offset: 0x0046D2FC
		public TwitchActionManager.ActionCategory GetCategory(string categoryName)
		{
			for (int i = 0; i < this.CategoryList.Count; i++)
			{
				if (this.CategoryList[i].Name == categoryName)
				{
					return this.CategoryList[i];
				}
			}
			return null;
		}

		// Token: 0x04009078 RID: 36984
		[PublicizedFrom(EAccessModifier.Private)]
		public static TwitchActionManager instance = null;

		// Token: 0x04009079 RID: 36985
		public List<TwitchActionManager.ActionCategory> CategoryList = new List<TwitchActionManager.ActionCategory>();

		// Token: 0x0400907A RID: 36986
		public static Dictionary<string, TwitchAction> TwitchActions = new Dictionary<string, TwitchAction>();

		// Token: 0x0400907B RID: 36987
		public static Dictionary<string, TwitchVote> TwitchVotes = new Dictionary<string, TwitchVote>();

		// Token: 0x02001860 RID: 6240
		public class ActionCategory
		{
			// Token: 0x0400907C RID: 36988
			public string Name;

			// Token: 0x0400907D RID: 36989
			public string DisplayName;

			// Token: 0x0400907E RID: 36990
			public string Icon;

			// Token: 0x0400907F RID: 36991
			public bool ShowInCommandList = true;

			// Token: 0x04009080 RID: 36992
			public bool AlwaysShowInMenu;
		}
	}
}
