using System;
using UnityEngine;

// Token: 0x020001DB RID: 475
public interface EntityUINotification
{
	// Token: 0x17000113 RID: 275
	// (get) Token: 0x06000E95 RID: 3733
	BuffValue Buff { get; }

	// Token: 0x17000114 RID: 276
	// (get) Token: 0x06000E96 RID: 3734
	string Icon { get; }

	// Token: 0x06000E97 RID: 3735
	Color GetColor();

	// Token: 0x17000115 RID: 277
	// (get) Token: 0x06000E98 RID: 3736
	float CurrentValue { get; }

	// Token: 0x17000116 RID: 278
	// (get) Token: 0x06000E99 RID: 3737
	string Units { get; }

	// Token: 0x17000117 RID: 279
	// (get) Token: 0x06000E9A RID: 3738
	EnumEntityUINotificationDisplayMode DisplayMode { get; }

	// Token: 0x17000118 RID: 280
	// (get) Token: 0x06000E9B RID: 3739
	EnumEntityUINotificationSubject Subject { get; }
}
