using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Platform;

namespace Services.Analytics.GameLog
{
	// Token: 0x020016C1 RID: 5825
	[NullableContext(1)]
	[Nullable(0)]
	public class PlatformLoginResult : IEquatable<PlatformLoginResult>
	{
		// Token: 0x17001619 RID: 5657
		// (get) Token: 0x0600B5E3 RID: 46563 RVA: 0x004402C3 File Offset: 0x0043E4C3
		[CompilerGenerated]
		public virtual Type EqualityContract
		{
			[CompilerGenerated]
			[PublicizedFrom(EAccessModifier.Protected)]
			get
			{
				return typeof(PlatformLoginResult);
			}
		}

		// Token: 0x1700161A RID: 5658
		// (get) Token: 0x0600B5E4 RID: 46564 RVA: 0x004402CF File Offset: 0x0043E4CF
		// (set) Token: 0x0600B5E5 RID: 46565 RVA: 0x004402D7 File Offset: 0x0043E4D7
		[JsonProperty(PropertyName = "platformId")]
		[JsonConverter(typeof(StringEnumConverter))]
		public EPlatformIdentifier PlatformId { get; set; }

		// Token: 0x1700161B RID: 5659
		// (get) Token: 0x0600B5E6 RID: 46566 RVA: 0x004402E0 File Offset: 0x0043E4E0
		// (set) Token: 0x0600B5E7 RID: 46567 RVA: 0x004402E8 File Offset: 0x0043E4E8
		[JsonProperty(PropertyName = "loginStatus")]
		[JsonConverter(typeof(StringEnumConverter))]
		public EUserStatus LoginStatus { get; set; }

		// Token: 0x1700161C RID: 5660
		// (get) Token: 0x0600B5E8 RID: 46568 RVA: 0x004402F1 File Offset: 0x0043E4F1
		[JsonProperty(PropertyName = "isLoggedIn")]
		public bool IsLoggedIn
		{
			get
			{
				return this.LoginStatus == EUserStatus.LoggedIn;
			}
		}

		// Token: 0x0600B5E9 RID: 46569 RVA: 0x004402FC File Offset: 0x0043E4FC
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("PlatformLoginResult");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x0600B5EA RID: 46570 RVA: 0x00440348 File Offset: 0x0043E548
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append("PlatformId = ");
			builder.Append(this.PlatformId.ToString());
			builder.Append(", LoginStatus = ");
			builder.Append(this.LoginStatus.ToString());
			builder.Append(", IsLoggedIn = ");
			builder.Append(this.IsLoggedIn.ToString());
			return true;
		}

		// Token: 0x0600B5EB RID: 46571 RVA: 0x004403D0 File Offset: 0x0043E5D0
		[NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(PlatformLoginResult left, PlatformLoginResult right)
		{
			return !(left == right);
		}

		// Token: 0x0600B5EC RID: 46572 RVA: 0x004403DC File Offset: 0x0043E5DC
		[NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(PlatformLoginResult left, PlatformLoginResult right)
		{
			return left == right || (left != null && left.Equals(right));
		}

		// Token: 0x0600B5ED RID: 46573 RVA: 0x004403F0 File Offset: 0x0043E5F0
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<Type>.Default.GetHashCode(this.EqualityContract) * -1521134295 + EqualityComparer<EPlatformIdentifier>.Default.GetHashCode(this.<PlatformId>k__BackingField)) * -1521134295 + EqualityComparer<EUserStatus>.Default.GetHashCode(this.<LoginStatus>k__BackingField);
		}

		// Token: 0x0600B5EE RID: 46574 RVA: 0x00440430 File Offset: 0x0043E630
		[NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return this.Equals(obj as PlatformLoginResult);
		}

		// Token: 0x0600B5EF RID: 46575 RVA: 0x00440440 File Offset: 0x0043E640
		[NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(PlatformLoginResult other)
		{
			return this == other || (other != null && this.EqualityContract == other.EqualityContract && EqualityComparer<EPlatformIdentifier>.Default.Equals(this.<PlatformId>k__BackingField, other.<PlatformId>k__BackingField) && EqualityComparer<EUserStatus>.Default.Equals(this.<LoginStatus>k__BackingField, other.<LoginStatus>k__BackingField));
		}

		// Token: 0x0600B5F1 RID: 46577 RVA: 0x004404A1 File Offset: 0x0043E6A1
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Protected)]
		public PlatformLoginResult(PlatformLoginResult original)
		{
			this.PlatformId = original.<PlatformId>k__BackingField;
			this.LoginStatus = original.<LoginStatus>k__BackingField;
		}

		// Token: 0x0600B5F2 RID: 46578 RVA: 0x0000640C File Offset: 0x0000460C
		public PlatformLoginResult()
		{
		}
	}
}
