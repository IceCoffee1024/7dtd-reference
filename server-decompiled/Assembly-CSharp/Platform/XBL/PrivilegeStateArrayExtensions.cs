using System;
using System.Collections;

namespace Platform.XBL
{
	// Token: 0x02001C8C RID: 7308
	public static class PrivilegeStateArrayExtensions
	{
		// Token: 0x0600D8A9 RID: 55465 RVA: 0x004DAE0C File Offset: 0x004D900C
		public static bool Has(this PrivilegeState[] privilegeStates)
		{
			for (int i = 0; i < privilegeStates.Length; i++)
			{
				if (!privilegeStates[i].Has)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600D8AA RID: 55466 RVA: 0x004DAE38 File Offset: 0x004D9038
		public static void ResolveSilent(this PrivilegeState[] privilegeStates)
		{
			for (int i = 0; i < privilegeStates.Length; i++)
			{
				privilegeStates[i].ResolveSilent();
			}
		}

		// Token: 0x0600D8AB RID: 55467 RVA: 0x004DAE5D File Offset: 0x004D905D
		public static IEnumerator ResolveWithPrompt(this PrivilegeState[] privilegeStates, CoroutineCancellationToken _cancellationToken)
		{
			foreach (PrivilegeState privilegeState in privilegeStates)
			{
				yield return privilegeState.ResolveWithPrompt(_cancellationToken);
				if (_cancellationToken != null && _cancellationToken.IsCancelled())
				{
					yield break;
				}
			}
			PrivilegeState[] array = null;
			yield break;
		}
	}
}
