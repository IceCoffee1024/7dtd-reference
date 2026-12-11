using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceRequirements
{
	// Token: 0x02001992 RID: 6546
	[Preserve]
	public class BaseRequirement
	{
		// Token: 0x0600C991 RID: 51601 RVA: 0x000027FC File Offset: 0x000009FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual void OnInit()
		{
		}

		// Token: 0x0600C992 RID: 51602 RVA: 0x0049BA6E File Offset: 0x00499C6E
		public void Init()
		{
			this.OnInit();
		}

		// Token: 0x0600C993 RID: 51603 RVA: 0x0001FF61 File Offset: 0x0001E161
		public virtual bool CanPerform(Entity target)
		{
			return true;
		}

		// Token: 0x0600C994 RID: 51604 RVA: 0x0049BA78 File Offset: 0x00499C78
		public virtual void ParseProperties(DynamicProperties properties)
		{
			this.Properties = properties;
			this.Owner.HandleVariablesForProperties(properties);
			if (properties.Values.ContainsKey(BaseRequirement.PropInvert))
			{
				this.Invert = StringParsers.ParseBool(properties.Values[BaseRequirement.PropInvert], 0, -1, true);
			}
		}

		// Token: 0x0600C995 RID: 51605 RVA: 0x0049BAC8 File Offset: 0x00499CC8
		public virtual BaseRequirement Clone()
		{
			BaseRequirement baseRequirement = this.CloneChildSettings();
			if (this.Properties != null)
			{
				baseRequirement.Properties = new DynamicProperties();
				baseRequirement.Properties.CopyFrom(this.Properties, null);
			}
			return baseRequirement;
		}

		// Token: 0x0600C996 RID: 51606 RVA: 0x0001FF22 File Offset: 0x0001E122
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual BaseRequirement CloneChildSettings()
		{
			return null;
		}

		// Token: 0x040097E3 RID: 38883
		public DynamicProperties Properties;

		// Token: 0x040097E4 RID: 38884
		public GameEventActionSequence Owner;

		// Token: 0x040097E5 RID: 38885
		public bool Invert;

		// Token: 0x040097E6 RID: 38886
		public static string PropInvert = "invert";
	}
}
