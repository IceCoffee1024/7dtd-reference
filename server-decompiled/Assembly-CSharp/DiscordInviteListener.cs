using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Platform;

// Token: 0x0200033A RID: 826
public class DiscordInviteListener : IJoinSessionGameInviteListener
{
	// Token: 0x170002D5 RID: 725
	// (get) Token: 0x060017E0 RID: 6112 RVA: 0x0008962E File Offset: 0x0008782E
	public static DiscordInviteListener ListenerInstance
	{
		get
		{
			DiscordInviteListener discordInviteListener;
			if ((discordInviteListener = DiscordInviteListener.listenerInstance) == null)
			{
				discordInviteListener = (DiscordInviteListener.listenerInstance = new DiscordInviteListener());
			}
			return discordInviteListener;
		}
	}

	// Token: 0x060017E1 RID: 6113 RVA: 0x000027FC File Offset: 0x000009FC
	public void Init(IPlatform _owner)
	{
	}

	// Token: 0x060017E2 RID: 6114 RVA: 0x00089644 File Offset: 0x00087844
	public void SetPendingInvite(string _sessionId, string _password)
	{
		this.pendingActivityInvite = new ValueTuple<string, string>?(new ValueTuple<string, string>(_sessionId, _password));
	}

	// Token: 0x060017E3 RID: 6115 RVA: 0x00089658 File Offset: 0x00087858
	[return: TupleElementNames(new string[] { "invite", "password" })]
	public ValueTuple<string, string> TakePendingInvite()
	{
		if (this.pendingActivityInvite == null)
		{
			return new ValueTuple<string, string>(null, null);
		}
		ValueTuple<string, string> value = this.pendingActivityInvite.Value;
		this.pendingActivityInvite = null;
		return value;
	}

	// Token: 0x060017E4 RID: 6116 RVA: 0x00089686 File Offset: 0x00087886
	public IEnumerator ConnectToInvite(string _invite, string _password = null, Action<bool> _onFinished = null)
	{
		yield return InviteManager.HandleSessionIdInvite(_invite, _password, _onFinished);
		yield break;
	}

	// Token: 0x060017E5 RID: 6117 RVA: 0x000896A3 File Offset: 0x000878A3
	public string GetListenerIdentifier()
	{
		return "DCD";
	}

	// Token: 0x04000F7C RID: 3964
	[PublicizedFrom(EAccessModifier.Private)]
	public static DiscordInviteListener listenerInstance;

	// Token: 0x04000F7D RID: 3965
	[TupleElementNames(new string[] { "session", "password" })]
	[PublicizedFrom(EAccessModifier.Private)]
	public ValueTuple<string, string>? pendingActivityInvite;
}
