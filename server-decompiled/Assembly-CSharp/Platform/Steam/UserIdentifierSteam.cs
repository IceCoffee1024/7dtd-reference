using System;
using Steamworks;
using UnityEngine.Scripting;

namespace Platform.Steam
{
	// Token: 0x02001D1A RID: 7450
	[Preserve]
	[DoNotTouchSerializableFlags]
	[Serializable]
	public class UserIdentifierSteam : PlatformUserIdentifierAbs
	{
		// Token: 0x17001C03 RID: 7171
		// (get) Token: 0x0600DC88 RID: 56456 RVA: 0x0004700E File Offset: 0x0004520E
		public override EPlatformIdentifier PlatformIdentifier
		{
			get
			{
				return EPlatformIdentifier.Steam;
			}
		}

		// Token: 0x17001C04 RID: 7172
		// (get) Token: 0x0600DC89 RID: 56457 RVA: 0x004ED00A File Offset: 0x004EB20A
		public override string PlatformIdentifierString { get; } = PlatformManager.PlatformStringFromEnum(EPlatformIdentifier.Steam);

		// Token: 0x17001C05 RID: 7173
		// (get) Token: 0x0600DC8A RID: 56458 RVA: 0x004ED012 File Offset: 0x004EB212
		public override string ReadablePlatformUserIdentifier { get; }

		// Token: 0x17001C06 RID: 7174
		// (get) Token: 0x0600DC8B RID: 56459 RVA: 0x004ED01A File Offset: 0x004EB21A
		public override string CombinedString { get; }

		// Token: 0x17001C07 RID: 7175
		// (get) Token: 0x0600DC8C RID: 56460 RVA: 0x004ED022 File Offset: 0x004EB222
		// (set) Token: 0x0600DC8D RID: 56461 RVA: 0x004ED02A File Offset: 0x004EB22A
		public byte[] Ticket
		{
			get
			{
				return this.ticket;
			}
			[PublicizedFrom(EAccessModifier.Private)]
			set
			{
				this.ticket = value;
			}
		}

		// Token: 0x0600DC8E RID: 56462 RVA: 0x004ED034 File Offset: 0x004EB234
		public UserIdentifierSteam(string _steamId)
		{
			ulong num;
			if (_steamId.Length != 17 || !ulong.TryParse(_steamId, out num))
			{
				throw new ArgumentException("Not a valid SteamID: " + _steamId, "_steamId");
			}
			this.SteamId = num;
			this.ReadablePlatformUserIdentifier = _steamId;
			this.CombinedString = this.PlatformIdentifierString + "_" + _steamId;
			this.hashcode = num.GetHashCode() ^ ((int)this.PlatformIdentifier * 397);
		}

		// Token: 0x0600DC8F RID: 56463 RVA: 0x004ED0BC File Offset: 0x004EB2BC
		public UserIdentifierSteam(ulong _steamId)
		{
			if (_steamId < 10000000000000000UL || _steamId > 99999999999999999UL)
			{
				throw new ArgumentException("Not a valid SteamID: " + _steamId.ToString(), "_steamId");
			}
			this.SteamId = _steamId;
			this.ReadablePlatformUserIdentifier = _steamId.ToString();
			this.CombinedString = this.PlatformIdentifierString + "_" + _steamId.ToString();
			this.hashcode = _steamId.GetHashCode() ^ ((int)this.PlatformIdentifier * 397);
		}

		// Token: 0x0600DC90 RID: 56464 RVA: 0x004ED15C File Offset: 0x004EB35C
		public UserIdentifierSteam(CSteamID _steamId)
		{
			this.SteamId = _steamId.m_SteamID;
			this.ReadablePlatformUserIdentifier = _steamId.ToString();
			string platformIdentifierString = this.PlatformIdentifierString;
			string text = "_";
			CSteamID csteamID = _steamId;
			this.CombinedString = platformIdentifierString + text + csteamID.ToString();
			this.hashcode = _steamId.m_SteamID.GetHashCode() ^ ((int)this.PlatformIdentifier * 397);
		}

		// Token: 0x0600DC91 RID: 56465 RVA: 0x004ED1E0 File Offset: 0x004EB3E0
		public override bool DecodeTicket(string _ticket)
		{
			if (string.IsNullOrEmpty(_ticket))
			{
				return false;
			}
			try
			{
				this.Ticket = Convert.FromBase64String(_ticket);
			}
			catch (FormatException ex)
			{
				Log.Exception(ex, "Convert.FromBase64String: " + ex.Message, "Steam", new SdtdErrorCodes?(SdtdErrorCodes.TypeConversionError));
				return false;
			}
			return true;
		}

		// Token: 0x0600DC92 RID: 56466 RVA: 0x004ED244 File Offset: 0x004EB444
		public override bool Equals(PlatformUserIdentifierAbs _other)
		{
			if (_other == null)
			{
				return false;
			}
			if (this == _other)
			{
				return true;
			}
			UserIdentifierSteam userIdentifierSteam = _other as UserIdentifierSteam;
			return userIdentifierSteam != null && userIdentifierSteam.SteamId == this.SteamId;
		}

		// Token: 0x0600DC93 RID: 56467 RVA: 0x004ED276 File Offset: 0x004EB476
		public override int GetHashCode()
		{
			return this.hashcode;
		}

		// Token: 0x0400A730 RID: 42800
		[PublicizedFrom(EAccessModifier.Private)]
		[NonSerialized]
		public byte[] ticket;

		// Token: 0x0400A731 RID: 42801
		public UserIdentifierSteam OwnerId;

		// Token: 0x0400A732 RID: 42802
		public readonly ulong SteamId;

		// Token: 0x0400A733 RID: 42803
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly int hashcode;
	}
}
