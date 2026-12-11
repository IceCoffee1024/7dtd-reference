using System;
using UnityEngine;

// Token: 0x0200061E RID: 1566
public class LocalPlayerManager
{
	// Token: 0x1400003B RID: 59
	// (add) Token: 0x06003317 RID: 13079 RVA: 0x0014AF70 File Offset: 0x00149170
	// (remove) Token: 0x06003318 RID: 13080 RVA: 0x0014AFA4 File Offset: 0x001491A4
	public static event Action OnLocalPlayersChanged;

	// Token: 0x06003319 RID: 13081 RVA: 0x0014AFD7 File Offset: 0x001491D7
	public static void LocalPlayersChanged()
	{
		Action onLocalPlayersChanged = LocalPlayerManager.OnLocalPlayersChanged;
		if (onLocalPlayersChanged == null)
		{
			return;
		}
		onLocalPlayersChanged();
	}

	// Token: 0x0600331A RID: 13082 RVA: 0x0014AFE8 File Offset: 0x001491E8
	public static void Init()
	{
		GameManager.Instance.OnLocalPlayerChanged += LocalPlayerManager.HandleLocalPlayerChanged;
	}

	// Token: 0x0600331B RID: 13083 RVA: 0x0014B000 File Offset: 0x00149200
	public static void Destroy()
	{
		GameManager.Instance.OnLocalPlayerChanged -= LocalPlayerManager.HandleLocalPlayerChanged;
	}

	// Token: 0x0600331C RID: 13084 RVA: 0x0014B018 File Offset: 0x00149218
	[PublicizedFrom(EAccessModifier.Private)]
	public static void HandleLocalPlayerChanged(EntityPlayerLocal localPlayer)
	{
		if (localPlayer != null)
		{
			return;
		}
		foreach (LocalPlayerUI localPlayerUI in LocalPlayerUI.PlayerUIs)
		{
			if (!localPlayerUI.isPrimaryUI)
			{
				global::UnityEngine.Object.Destroy(localPlayerUI.gameObject);
			}
		}
	}
}
