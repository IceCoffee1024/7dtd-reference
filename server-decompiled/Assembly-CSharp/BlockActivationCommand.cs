using System;
using UnityEngine;

// Token: 0x02000105 RID: 261
public struct BlockActivationCommand
{
	// Token: 0x06000655 RID: 1621 RVA: 0x0002CC75 File Offset: 0x0002AE75
	public BlockActivationCommand(string _text, string _icon, bool _enabled, bool _highlighted = false, string _eventName = null)
	{
		this.text = _text;
		this.icon = _icon;
		this.enabled = _enabled;
		this.highlighted = _highlighted;
		this.eventName = _eventName;
		this.iconColor = Color.white;
		this.activateTime = -1f;
	}

	// Token: 0x04000701 RID: 1793
	public string text;

	// Token: 0x04000702 RID: 1794
	public string icon;

	// Token: 0x04000703 RID: 1795
	public Color iconColor;

	// Token: 0x04000704 RID: 1796
	public bool enabled;

	// Token: 0x04000705 RID: 1797
	public bool highlighted;

	// Token: 0x04000706 RID: 1798
	public string eventName;

	// Token: 0x04000707 RID: 1799
	public float activateTime;

	// Token: 0x04000708 RID: 1800
	public static readonly BlockActivationCommand[] Empty = Array.Empty<BlockActivationCommand>();
}
