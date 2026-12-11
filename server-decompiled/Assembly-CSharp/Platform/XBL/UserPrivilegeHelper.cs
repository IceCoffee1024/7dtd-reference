using System;
using System.Collections;
using System.Linq;
using Unity.XGamingRuntime;

namespace Platform.XBL
{
	// Token: 0x02001C8A RID: 7306
	public class UserPrivilegeHelper
	{
		// Token: 0x0600D8A0 RID: 55456 RVA: 0x004DABB8 File Offset: 0x004D8DB8
		public UserPrivilegeHelper(XUserHandle userHandle)
		{
			this.AllAllowed = new PrivilegeState[]
			{
				this.Multiplayer = new PrivilegeState(userHandle, XUserPrivilege.Multiplayer),
				this.Communications = new PrivilegeState(userHandle, XUserPrivilege.Communications),
				this.CrossPlay = new PrivilegeState(userHandle, XUserPrivilege.CrossPlay),
				this.UserGeneratedContent = new PrivilegeState(userHandle, XUserPrivilege.UserGeneratedContent)
			};
			this.MultiplayerAllowed = new PrivilegeState[] { this.Multiplayer, this.UserGeneratedContent };
			this.CommunicationAllowed = new PrivilegeState[] { this.Communications };
			this.CrossPlayAllowed = new PrivilegeState[] { this.CrossPlay };
		}

		// Token: 0x0600D8A1 RID: 55457 RVA: 0x004DAC7B File Offset: 0x004D8E7B
		[PublicizedFrom(EAccessModifier.Private)]
		public static IEnumerator ResolveAllowed(bool canPrompt, CoroutineCancellationToken _cancellationToken = null, params PrivilegeState[] privilegeStates)
		{
			if (!canPrompt)
			{
				privilegeStates.ResolveSilent();
				return Enumerable.Empty<object>().GetEnumerator();
			}
			return privilegeStates.ResolveWithPrompt(_cancellationToken);
		}

		// Token: 0x0600D8A2 RID: 55458 RVA: 0x004DAC98 File Offset: 0x004D8E98
		public IEnumerator ResolvePermissions(EUserPerms _perms, bool _canPrompt, CoroutineCancellationToken _cancellationToken = null)
		{
			if (_perms.HasMultiplayer() || _perms.HasHostMultiplayer())
			{
				yield return UserPrivilegeHelper.ResolveAllowed(_canPrompt, _cancellationToken, this.MultiplayerAllowed);
				if (_cancellationToken != null && _cancellationToken.IsCancelled())
				{
					yield break;
				}
			}
			if (_perms.HasCommunication())
			{
				yield return UserPrivilegeHelper.ResolveAllowed(_canPrompt, _cancellationToken, this.CommunicationAllowed);
				if (_cancellationToken != null && _cancellationToken.IsCancelled())
				{
					yield break;
				}
			}
			if (_perms.HasCrossplay())
			{
				yield return UserPrivilegeHelper.ResolveAllowed(_canPrompt, _cancellationToken, this.CrossPlayAllowed);
				if (_cancellationToken != null)
				{
					_cancellationToken.IsCancelled();
				}
				yield break;
			}
			yield break;
		}

		// Token: 0x0400A494 RID: 42132
		public readonly PrivilegeState Multiplayer;

		// Token: 0x0400A495 RID: 42133
		public readonly PrivilegeState Communications;

		// Token: 0x0400A496 RID: 42134
		public readonly PrivilegeState CrossPlay;

		// Token: 0x0400A497 RID: 42135
		public readonly PrivilegeState UserGeneratedContent;

		// Token: 0x0400A498 RID: 42136
		public readonly PrivilegeState[] AllAllowed;

		// Token: 0x0400A499 RID: 42137
		public readonly PrivilegeState[] MultiplayerAllowed;

		// Token: 0x0400A49A RID: 42138
		public readonly PrivilegeState[] CommunicationAllowed;

		// Token: 0x0400A49B RID: 42139
		public readonly PrivilegeState[] CrossPlayAllowed;
	}
}
