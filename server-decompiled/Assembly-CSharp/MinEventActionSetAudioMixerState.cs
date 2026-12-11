using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006F9 RID: 1785
[Preserve]
public class MinEventActionSetAudioMixerState : MinEventActionTargetedBase
{
	// Token: 0x17000592 RID: 1426
	// (get) Token: 0x06003706 RID: 14086 RVA: 0x0016A808 File Offset: 0x00168A08
	// (set) Token: 0x06003707 RID: 14087 RVA: 0x0016A810 File Offset: 0x00168A10
	public MinEventActionSetAudioMixerState.AudioMixerStates State
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000593 RID: 1427
	// (get) Token: 0x06003708 RID: 14088 RVA: 0x0016A819 File Offset: 0x00168A19
	// (set) Token: 0x06003709 RID: 14089 RVA: 0x0016A821 File Offset: 0x00168A21
	public bool Value
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x0600370A RID: 14090 RVA: 0x0016A82C File Offset: 0x00168A2C
	public override void Execute(MinEventParams _params)
	{
		if (this.targets == null)
		{
			return;
		}
		for (int i = 0; i < this.targets.Count; i++)
		{
			EntityPlayerLocal entityPlayerLocal = this.targets[i] as EntityPlayerLocal;
			if (entityPlayerLocal != null)
			{
				MinEventActionSetAudioMixerState.AudioMixerStates state = this.State;
				if (state != MinEventActionSetAudioMixerState.AudioMixerStates.Stunned)
				{
					if (state == MinEventActionSetAudioMixerState.AudioMixerStates.Deafened)
					{
						entityPlayerLocal.isDeafened = this.Value;
					}
				}
				else
				{
					entityPlayerLocal.isStunned = this.Value;
				}
			}
		}
	}

	// Token: 0x0600370B RID: 14091 RVA: 0x0016A89C File Offset: 0x00168A9C
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag)
		{
			string localName = _attribute.Name.LocalName;
			if (!(localName == "state"))
			{
				if (localName == "enabled")
				{
					this.Value = StringParsers.ParseBool(_attribute.Value, 0, -1, true);
				}
			}
			else
			{
				this.State = (MinEventActionSetAudioMixerState.AudioMixerStates)Enum.Parse(typeof(MinEventActionSetAudioMixerState.AudioMixerStates), _attribute.Value);
			}
		}
		return flag;
	}

	// Token: 0x020006FA RID: 1786
	public enum AudioMixerStates
	{
		// Token: 0x04002C34 RID: 11316
		Stunned,
		// Token: 0x04002C35 RID: 11317
		Deafened
	}
}
