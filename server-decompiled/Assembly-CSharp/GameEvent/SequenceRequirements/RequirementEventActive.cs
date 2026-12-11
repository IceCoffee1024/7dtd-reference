using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceRequirements
{
	// Token: 0x02001994 RID: 6548
	[Preserve]
	public class RequirementEventActive : BaseRequirement
	{
		// Token: 0x0600C9A0 RID: 51616 RVA: 0x000027FC File Offset: 0x000009FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void OnInit()
		{
		}

		// Token: 0x0600C9A1 RID: 51617 RVA: 0x0049BBEC File Offset: 0x00499DEC
		public override bool CanPerform(Entity target)
		{
			if (!EventsFromXml.Events.ContainsKey(this.EventName))
			{
				return this.Invert;
			}
			if (EventsFromXml.Events[this.EventName].Active)
			{
				return !this.Invert;
			}
			return this.Invert;
		}

		// Token: 0x0600C9A2 RID: 51618 RVA: 0x0049BC3C File Offset: 0x00499E3C
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseString(RequirementEventActive.PropEventName, ref this.EventName);
		}

		// Token: 0x0600C9A3 RID: 51619 RVA: 0x0049BC56 File Offset: 0x00499E56
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseRequirement CloneChildSettings()
		{
			return new RequirementEventActive
			{
				EventName = this.EventName,
				Invert = this.Invert
			};
		}

		// Token: 0x040097EB RID: 38891
		[PublicizedFrom(EAccessModifier.Protected)]
		public string EventName = "";

		// Token: 0x040097EC RID: 38892
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropEventName = "event_name";
	}
}
