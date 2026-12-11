using System;
using SandboxOptions;
using UnityEngine.Scripting;

namespace Twitch
{
	// Token: 0x020018CC RID: 6348
	[Preserve]
	public class TwitchRequirementSandboxInt : BaseTwitchOperationRequirement
	{
		// Token: 0x0600C37F RID: 50047 RVA: 0x0047F9FE File Offset: 0x0047DBFE
		[PublicizedFrom(EAccessModifier.Protected)]
		public override object LeftSide(Entity target)
		{
			return SandboxOptionManager.GetFloat(this.sandboxOption);
		}

		// Token: 0x0600C380 RID: 50048 RVA: 0x0047FA10 File Offset: 0x0047DC10
		[PublicizedFrom(EAccessModifier.Protected)]
		public override object RightSide(Entity target)
		{
			return this.value;
		}

		// Token: 0x0600C381 RID: 50049 RVA: 0x0047FA20 File Offset: 0x0047DC20
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			string text = "";
			properties.ParseString(TwitchRequirementSandboxInt.PropSandbox, ref text);
			this.sandboxOption = Enum.Parse<global::SandboxOptions.SandboxOptions>(text);
			properties.ParseInt(TwitchRequirementSandboxInt.PropValue, ref this.value);
		}

		// Token: 0x0400935D RID: 37725
		[PublicizedFrom(EAccessModifier.Protected)]
		public global::SandboxOptions.SandboxOptions sandboxOption;

		// Token: 0x0400935E RID: 37726
		[PublicizedFrom(EAccessModifier.Protected)]
		public int value;

		// Token: 0x0400935F RID: 37727
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropSandbox = "sandbox_option";

		// Token: 0x04009360 RID: 37728
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropValue = "value";
	}
}
