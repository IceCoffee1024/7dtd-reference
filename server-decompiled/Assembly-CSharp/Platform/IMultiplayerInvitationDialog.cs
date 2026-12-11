using System;

namespace Platform
{
	// Token: 0x02001BE0 RID: 7136
	public interface IMultiplayerInvitationDialog
	{
		// Token: 0x17001AE2 RID: 6882
		// (get) Token: 0x0600D511 RID: 54545
		bool CanShow { get; }

		// Token: 0x0600D512 RID: 54546
		void Init(IPlatform owner);

		// Token: 0x0600D513 RID: 54547
		void ShowInviteDialog();
	}
}
