using System;
using System.Collections.Generic;

namespace Platform
{
	// Token: 0x02001C06 RID: 7174
	public interface IPlayerReporting
	{
		// Token: 0x0600D5F3 RID: 54771
		void Init(IPlatform _owner);

		// Token: 0x0600D5F4 RID: 54772
		IList<IPlayerReporting.PlayerReportCategory> ReportCategories();

		// Token: 0x0600D5F5 RID: 54773
		void ReportPlayer(PlatformUserIdentifierAbs _reportedUserCross, IPlayerReporting.PlayerReportCategory _reportCategory, string _message, Action<bool> _reportCompleteCallback);

		// Token: 0x0600D5F6 RID: 54774
		IPlayerReporting.PlayerReportCategory GetPlayerReportCategoryMapping(EnumReportCategory _reportCategory);

		// Token: 0x02001C07 RID: 7175
		public abstract class PlayerReportCategory
		{
			// Token: 0x0600D5F7 RID: 54775
			public abstract override string ToString();

			// Token: 0x0600D5F8 RID: 54776 RVA: 0x0000640C File Offset: 0x0000460C
			[PublicizedFrom(EAccessModifier.Protected)]
			public PlayerReportCategory()
			{
			}
		}
	}
}
