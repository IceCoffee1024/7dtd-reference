using System;
using SandboxOptions;
using UnityEngine.Scripting;

namespace Twitch
{
	// Token: 0x020018CB RID: 6347
	[Preserve]
	public class TwitchRequirementSandboxFloat : BaseTwitchOperationRequirement
	{
		// Token: 0x0600C37A RID: 50042 RVA: 0x0047F983 File Offset: 0x0047DB83
		[PublicizedFrom(EAccessModifier.Protected)]
		public override object LeftSide(Entity target)
		{
			return SandboxOptionManager.GetFloat(this.sandboxOption);
		}

		// Token: 0x0600C37B RID: 50043 RVA: 0x0047F995 File Offset: 0x0047DB95
		[PublicizedFrom(EAccessModifier.Protected)]
		public override object RightSide(Entity target)
		{
			return this.value;
		}

		// Token: 0x0600C37C RID: 50044 RVA: 0x0047F9A4 File Offset: 0x0047DBA4
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			string text = "";
			properties.ParseString(TwitchRequirementSandboxFloat.PropSandbox, ref text);
			this.sandboxOption = Enum.Parse<global::SandboxOptions.SandboxOptions>(text);
			properties.ParseFloat(TwitchRequirementSandboxFloat.PropValue, ref this.value);
		}

		// Token: 0x04009359 RID: 37721
		[PublicizedFrom(EAccessModifier.Protected)]
		public global::SandboxOptions.SandboxOptions sandboxOption;

		// Token: 0x0400935A RID: 37722
		[PublicizedFrom(EAccessModifier.Protected)]
		public float value;

		// Token: 0x0400935B RID: 37723
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropSandbox = "sandbox_option";

		// Token: 0x0400935C RID: 37724
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropValue = "value";
	}
}
