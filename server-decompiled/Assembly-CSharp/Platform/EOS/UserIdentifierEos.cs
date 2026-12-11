using System;
using System.Text.RegularExpressions;
using Epic.OnlineServices;
using UnityEngine;
using UnityEngine.Scripting;

namespace Platform.EOS
{
	// Token: 0x02001DB3 RID: 7603
	[Preserve]
	[DoNotTouchSerializableFlags]
	[Serializable]
	public class UserIdentifierEos : PlatformUserIdentifierAbs
	{
		// Token: 0x17001CA5 RID: 7333
		// (get) Token: 0x0600E09F RID: 57503 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
		public override EPlatformIdentifier PlatformIdentifier
		{
			get
			{
				return EPlatformIdentifier.EOS;
			}
		}

		// Token: 0x17001CA6 RID: 7334
		// (get) Token: 0x0600E0A0 RID: 57504 RVA: 0x004FF20D File Offset: 0x004FD40D
		public override string PlatformIdentifierString { get; } = PlatformManager.PlatformStringFromEnum(EPlatformIdentifier.EOS);

		// Token: 0x17001CA7 RID: 7335
		// (get) Token: 0x0600E0A1 RID: 57505 RVA: 0x004FF215 File Offset: 0x004FD415
		public override string ReadablePlatformUserIdentifier
		{
			get
			{
				return this.ProductUserIdString;
			}
		}

		// Token: 0x17001CA8 RID: 7336
		// (get) Token: 0x0600E0A2 RID: 57506 RVA: 0x004FF21D File Offset: 0x004FD41D
		public override string CombinedString { get; }

		// Token: 0x0600E0A3 RID: 57507 RVA: 0x004FF225 File Offset: 0x004FD425
		public static string CreateCombinedString(string _puidString)
		{
			return PlatformManager.PlatformStringFromEnum(EPlatformIdentifier.EOS) + "_" + _puidString;
		}

		// Token: 0x0600E0A4 RID: 57508 RVA: 0x004FF238 File Offset: 0x004FD438
		public static string CreateCombinedString(ProductUserId _puid)
		{
			return PlatformManager.PlatformStringFromEnum(EPlatformIdentifier.EOS) + "_" + UserIdentifierEos.CreateStringFromPuid(_puid);
		}

		// Token: 0x17001CA9 RID: 7337
		// (get) Token: 0x0600E0A5 RID: 57509 RVA: 0x004FF250 File Offset: 0x004FD450
		public string ProductUserIdString
		{
			get
			{
				string text;
				if ((text = this.productUserIdString) == null)
				{
					text = (this.productUserIdString = UserIdentifierEos.CreateStringFromPuid(this.productUserId));
				}
				return text;
			}
		}

		// Token: 0x17001CAA RID: 7338
		// (get) Token: 0x0600E0A6 RID: 57510 RVA: 0x004FF27C File Offset: 0x004FD47C
		public ProductUserId ProductUserId
		{
			get
			{
				ProductUserId productUserId;
				if ((productUserId = this.productUserId) == null)
				{
					productUserId = (this.productUserId = UserIdentifierEos.CreatePuidFromString(this.productUserIdString));
				}
				return productUserId;
			}
		}

		// Token: 0x17001CAB RID: 7339
		// (get) Token: 0x0600E0A7 RID: 57511 RVA: 0x004FF2A7 File Offset: 0x004FD4A7
		// (set) Token: 0x0600E0A8 RID: 57512 RVA: 0x004FF2AF File Offset: 0x004FD4AF
		public string Ticket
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

		// Token: 0x0600E0A9 RID: 57513 RVA: 0x004FF2B8 File Offset: 0x004FD4B8
		public UserIdentifierEos(string _puid)
		{
			if (string.IsNullOrEmpty(_puid))
			{
				throw new ArgumentException("Empty or null PUID", "_puid");
			}
			if (!UserIdentifierEos.puidMatcher.IsMatch(_puid))
			{
				throw new ArgumentException("Invalid PUID '" + _puid + "'", "_puid");
			}
			this.productUserIdString = _puid;
			this.CombinedString = UserIdentifierEos.CreateCombinedString(_puid);
			this.hashcode = this.ProductUserIdString.GetHashCode() ^ ((int)this.PlatformIdentifier * 397);
		}

		// Token: 0x0600E0AA RID: 57514 RVA: 0x004FF348 File Offset: 0x004FD548
		public UserIdentifierEos(ProductUserId _puid)
		{
			if (_puid == null)
			{
				throw new ArgumentException("Null PUID", "_puid");
			}
			this.productUserId = _puid;
			this.CombinedString = UserIdentifierEos.CreateCombinedString(this.ProductUserIdString);
			this.hashcode = this.ProductUserIdString.GetHashCode() ^ ((int)this.PlatformIdentifier * 397);
		}

		// Token: 0x0600E0AB RID: 57515 RVA: 0x004FF3B8 File Offset: 0x004FD5B8
		public static string CreateStringFromPuid(ProductUserId _puid)
		{
			if (!ThreadManager.IsMainThread())
			{
				Log.Warning("CreateStringFromPuid NOT ON MAIN THREAD! From:\n" + StackTraceUtility.ExtractStackTrace() + "\n");
			}
			if (_puid == null)
			{
				Log.Error("CreateStringFromPuid with null PUID! From:\n" + StackTraceUtility.ExtractStackTrace() + "\n");
				return null;
			}
			return _puid.ToString();
		}

		// Token: 0x0600E0AC RID: 57516 RVA: 0x004FF40F File Offset: 0x004FD60F
		public static ProductUserId CreatePuidFromString(string _puidString)
		{
			if (_puidString == null)
			{
				Log.Error("CreatePuidFromString with null PUID string! From:\n" + StackTraceUtility.ExtractStackTrace() + "\n");
				return null;
			}
			return ProductUserId.FromString(_puidString);
		}

		// Token: 0x0600E0AD RID: 57517 RVA: 0x004FF43A File Offset: 0x004FD63A
		public override bool DecodeTicket(string _ticket)
		{
			if (string.IsNullOrEmpty(_ticket))
			{
				return false;
			}
			this.Ticket = _ticket;
			return true;
		}

		// Token: 0x0600E0AE RID: 57518 RVA: 0x004FF450 File Offset: 0x004FD650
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
			UserIdentifierEos userIdentifierEos = _other as UserIdentifierEos;
			return userIdentifierEos != null && string.Equals(userIdentifierEos.ProductUserIdString, this.ProductUserIdString, StringComparison.Ordinal);
		}

		// Token: 0x0600E0AF RID: 57519 RVA: 0x004FF486 File Offset: 0x004FD686
		public override int GetHashCode()
		{
			return this.hashcode;
		}

		// Token: 0x0400A97B RID: 43387
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly Regex puidMatcher = new Regex("^[0-9a-fA-F]{8,32}$", RegexOptions.Compiled);

		// Token: 0x0400A97E RID: 43390
		[PublicizedFrom(EAccessModifier.Private)]
		[NonSerialized]
		public string ticket;

		// Token: 0x0400A97F RID: 43391
		[PublicizedFrom(EAccessModifier.Private)]
		public string productUserIdString;

		// Token: 0x0400A980 RID: 43392
		[PublicizedFrom(EAccessModifier.Private)]
		[NonSerialized]
		public ProductUserId productUserId;

		// Token: 0x0400A981 RID: 43393
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly int hashcode;
	}
}
