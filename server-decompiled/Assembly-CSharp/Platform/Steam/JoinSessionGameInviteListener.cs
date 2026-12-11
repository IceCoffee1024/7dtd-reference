using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Steamworks;

namespace Platform.Steam
{
	// Token: 0x02001CFF RID: 7423
	[PublicizedFrom(EAccessModifier.Internal)]
	public class JoinSessionGameInviteListener : IJoinSessionGameInviteListener
	{
		// Token: 0x0600DB95 RID: 56213 RVA: 0x004E8E90 File Offset: 0x004E7090
		public void Init(IPlatform _owner)
		{
			if (this.m_friends_serverchange == null)
			{
				this.m_friends_serverchange = Callback<GameServerChangeRequested_t>.Create(new Callback<GameServerChangeRequested_t>.DispatchDelegate(this.Friends_GameServerChangeRequested));
			}
			if (this.m_friends_richPresenceJoinRequested == null)
			{
				this.m_friends_richPresenceJoinRequested = Callback<GameRichPresenceJoinRequested_t>.Create(new Callback<GameRichPresenceJoinRequested_t>.DispatchDelegate(this.Friends_RichPresenceJoinRequested));
			}
			_owner.Api.ClientApiInitialized += delegate
			{
				ulong num;
				if (JoinSessionGameInviteListener.tryParseConnectLobby(Environment.GetCommandLineArgs(), out num))
				{
					this.SetLobby(new CSteamID(num));
				}
			};
		}

		// Token: 0x0600DB96 RID: 56214 RVA: 0x004E8EF4 File Offset: 0x004E70F4
		[return: TupleElementNames(new string[] { "invite", "password" })]
		public ValueTuple<string, string> TakePendingInvite()
		{
			string text = this.pendingInvite;
			this.pendingInvite = null;
			string text2 = this.pendingPassword;
			this.pendingPassword = null;
			return new ValueTuple<string, string>(text, text2);
		}

		// Token: 0x0600DB97 RID: 56215 RVA: 0x004E8F22 File Offset: 0x004E7122
		public IEnumerator ConnectToInvite(string _invite, string _password = null, Action<bool> _onFinished = null)
		{
			if (string.IsNullOrEmpty(_invite))
			{
				if (_onFinished != null)
				{
					_onFinished(false);
				}
				yield break;
			}
			if (_invite.StartsWith("Lobby:"))
			{
				ILobbyHost lobbyHost = PlatformManager.NativePlatform.LobbyHost;
				if (lobbyHost != null)
				{
					lobbyHost.JoinLobby(_invite.Substring("Lobby:".Length), null);
				}
				if (_onFinished != null)
				{
					_onFinished(true);
				}
				yield break;
			}
			string[] array = _invite.Split(':', StringSplitOptions.None);
			string text = "";
			int num = 0;
			if (array.Length == 2)
			{
				text = array[0];
				num = Convert.ToInt32(array[1]);
			}
			yield return InviteManager.HandleIpPortInvite(text, num, _password, _onFinished);
			yield break;
		}

		// Token: 0x0600DB98 RID: 56216 RVA: 0x004E8F3F File Offset: 0x004E713F
		public string GetListenerIdentifier()
		{
			return "STM";
		}

		// Token: 0x0600DB99 RID: 56217 RVA: 0x004E8F46 File Offset: 0x004E7146
		public void SetLobby(CSteamID _lobbyId)
		{
			this.pendingInvite = "Lobby:" + _lobbyId.m_SteamID.ToString();
		}

		// Token: 0x0600DB9A RID: 56218 RVA: 0x004E8F64 File Offset: 0x004E7164
		[PublicizedFrom(EAccessModifier.Private)]
		public void Friends_GameServerChangeRequested(GameServerChangeRequested_t _value)
		{
			Log.Out("[Steamworks.NET] Friends_GameServerChangeRequested");
			this.pendingInvite = _value.m_rgchServer;
			this.pendingPassword = _value.m_rgchPassword;
		}

		// Token: 0x0600DB9B RID: 56219 RVA: 0x004E8F8C File Offset: 0x004E718C
		[PublicizedFrom(EAccessModifier.Private)]
		public void Friends_RichPresenceJoinRequested(GameRichPresenceJoinRequested_t _value)
		{
			Log.Out("[Steamworks.NET] Friends_RichPresenceJoinRequested: " + _value.m_rgchConnect);
			ulong num;
			if (JoinSessionGameInviteListener.tryParseConnectLobby((_value.m_rgchConnect ?? string.Empty).Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries), out num))
			{
				this.SetLobby(new CSteamID(num));
				return;
			}
			Log.Warning("[Steamworks.NET] Unsupported rich presence connect string: " + _value.m_rgchConnect);
		}

		// Token: 0x0600DB9C RID: 56220 RVA: 0x004E8FFC File Offset: 0x004E71FC
		[PublicizedFrom(EAccessModifier.Private)]
		public static bool tryParseConnectLobby(string[] _args, out ulong _lobbyId)
		{
			for (int i = 0; i < _args.Length - 1; i++)
			{
				if (_args[i] == "+connect_lobby" && ulong.TryParse(_args[i + 1], out _lobbyId))
				{
					return true;
				}
			}
			_lobbyId = 0UL;
			return false;
		}

		// Token: 0x0400A69A RID: 42650
		[PublicizedFrom(EAccessModifier.Private)]
		public const string LobbyMarker = "Lobby:";

		// Token: 0x0400A69B RID: 42651
		[PublicizedFrom(EAccessModifier.Private)]
		public string pendingInvite;

		// Token: 0x0400A69C RID: 42652
		[PublicizedFrom(EAccessModifier.Private)]
		public string pendingPassword;

		// Token: 0x0400A69D RID: 42653
		[PublicizedFrom(EAccessModifier.Private)]
		public Callback<GameServerChangeRequested_t> m_friends_serverchange;

		// Token: 0x0400A69E RID: 42654
		[PublicizedFrom(EAccessModifier.Private)]
		public Callback<GameRichPresenceJoinRequested_t> m_friends_richPresenceJoinRequested;
	}
}
