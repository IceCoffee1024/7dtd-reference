using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020003F6 RID: 1014
[Preserve]
public struct EntityActivationCommand
{
	// Token: 0x06001E9B RID: 7835 RVA: 0x000B9D4C File Offset: 0x000B7F4C
	public EntityActivationCommand(string _commandId, string _icon, string _eventName = null, string _customCommandText = null)
	{
		this.commandId = _commandId;
		this.icon = _icon;
		this.eventName = _eventName;
		this.iconColor = Color.white;
		this.activateTime = -1f;
		this.enabled = true;
		this.commandText = this.commandId;
		if (!string.IsNullOrEmpty(_customCommandText))
		{
			this.commandText = _customCommandText;
		}
		this.commandText = Localization.Get("entitycommand_" + this.commandText, false, null);
	}

	// Token: 0x04001486 RID: 5254
	public string commandId;

	// Token: 0x04001487 RID: 5255
	public string icon;

	// Token: 0x04001488 RID: 5256
	public Color iconColor;

	// Token: 0x04001489 RID: 5257
	public bool enabled;

	// Token: 0x0400148A RID: 5258
	public string eventName;

	// Token: 0x0400148B RID: 5259
	public float activateTime;

	// Token: 0x0400148C RID: 5260
	public string commandText;
}
