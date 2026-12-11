using System;
using UnityEngine;

namespace Twitch
{
	// Token: 0x020018CF RID: 6351
	public class ViewerEntry
	{
		// Token: 0x1700189E RID: 6302
		// (get) Token: 0x0600C3B4 RID: 50100 RVA: 0x0048157A File Offset: 0x0047F77A
		public float CombinedPoints
		{
			get
			{
				return this.SpecialPoints + this.StandardPoints;
			}
		}

		// Token: 0x0600C3B5 RID: 50101 RVA: 0x0048158C File Offset: 0x0047F78C
		public void RemovePoints(float usedPoints, TwitchAction.PointTypes pointType, TwitchActionEntry entry)
		{
			if (pointType == TwitchAction.PointTypes.SP)
			{
				this.SpecialPoints -= usedPoints;
				entry.SpecialPointsUsed = (int)usedPoints;
				return;
			}
			if (pointType == TwitchAction.PointTypes.PP)
			{
				float num = Mathf.Min(usedPoints, this.StandardPoints);
				entry.StandardPointsUsed = (int)num;
				this.StandardPoints -= num;
				num = usedPoints - num;
				if (num > 0f)
				{
					this.SpecialPoints -= num;
					entry.SpecialPointsUsed = (int)num;
					return;
				}
			}
			else if (pointType == TwitchAction.PointTypes.Bits)
			{
				int num2 = Utils.FastMin((int)usedPoints, (ExtensionManager.Version == "2.0.1") ? this.BitCredits : TwitchAction.GetAdjustedBitPriceFloor(this.BitCredits));
				this.BitCredits -= num2;
				entry.CreditsUsed = num2;
				entry.BitsUsed = (int)usedPoints;
				TwitchLeaderboardStats leaderboardStats = TwitchManager.LeaderboardStats;
				int num3 = ((ExtensionManager.Version == "2.0.1") ? (entry.BitsUsed - num2) : TwitchAction.GetAdjustedBitPriceCeil(entry.BitsUsed - num2));
				if (num3 > 0)
				{
					leaderboardStats.TotalBits += num3;
					leaderboardStats.CheckMostBitsSpent(leaderboardStats.AddBitsUsed(entry.UserName, this.UserColor, num3));
				}
			}
		}

		// Token: 0x04009382 RID: 37762
		public float SpecialPoints;

		// Token: 0x04009383 RID: 37763
		public float StandardPoints;

		// Token: 0x04009384 RID: 37764
		public int BitCredits;

		// Token: 0x04009385 RID: 37765
		public int UserID = -1;

		// Token: 0x04009386 RID: 37766
		public string UserColor = "FFFFFF";

		// Token: 0x04009387 RID: 37767
		public float LastAction = -1f;

		// Token: 0x04009388 RID: 37768
		public float addPointsUntil;

		// Token: 0x04009389 RID: 37769
		public bool IsActive;

		// Token: 0x0400938A RID: 37770
		public bool IsSub;
	}
}
