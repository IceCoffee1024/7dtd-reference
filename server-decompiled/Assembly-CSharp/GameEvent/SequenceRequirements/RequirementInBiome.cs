using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceRequirements
{
	// Token: 0x020019A2 RID: 6562
	[Preserve]
	public class RequirementInBiome : BaseRequirement
	{
		// Token: 0x0600C9EE RID: 51694 RVA: 0x0049C440 File Offset: 0x0049A640
		public override bool CanPerform(Entity target)
		{
			EntityAlive entityAlive = target as EntityAlive;
			if (entityAlive == null)
			{
				return false;
			}
			bool flag = this.biomeList.ContainsCaseInsensitive(entityAlive.biomeStandingOn.m_sBiomeName);
			if (!this.Invert)
			{
				return flag;
			}
			return !flag;
		}

		// Token: 0x0600C9EF RID: 51695 RVA: 0x0049C47E File Offset: 0x0049A67E
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseString(RequirementInBiome.PropBiome, ref this.biomes);
			if (!string.IsNullOrEmpty(this.biomes))
			{
				this.biomeList = this.biomes.Split(',', StringSplitOptions.None);
			}
		}

		// Token: 0x0600C9F0 RID: 51696 RVA: 0x0049C4B9 File Offset: 0x0049A6B9
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseRequirement CloneChildSettings()
		{
			return new RequirementInBiome
			{
				Invert = this.Invert,
				biomeList = this.biomeList
			};
		}

		// Token: 0x04009808 RID: 38920
		[PublicizedFrom(EAccessModifier.Private)]
		public string biomes;

		// Token: 0x04009809 RID: 38921
		[PublicizedFrom(EAccessModifier.Private)]
		public string[] biomeList;

		// Token: 0x0400980A RID: 38922
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropBiome = "biomes";
	}
}
