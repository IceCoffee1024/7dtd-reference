using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace Platform
{
	// Token: 0x02001BDC RID: 7132
	public interface IJoinSessionGameInviteListener
	{
		// Token: 0x0600D4FE RID: 54526
		void Init(IPlatform _owner);

		// Token: 0x0600D4FF RID: 54527
		[return: TupleElementNames(new string[] { "invite", "password" })]
		ValueTuple<string, string> TakePendingInvite();

		// Token: 0x0600D500 RID: 54528
		IEnumerator ConnectToInvite(string _invite, string _password = null, Action<bool> _onFinished = null);

		// Token: 0x0600D501 RID: 54529
		string GetListenerIdentifier();
	}
}
