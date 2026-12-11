using System;
using UnityEngine.Scripting;

// Token: 0x02000E31 RID: 3633
[Preserve]
public class XUiC_MainMenuPlayerName : XUiController
{
	// Token: 0x17000C70 RID: 3184
	// (get) Token: 0x06006ED6 RID: 28374 RVA: 0x002B35B2 File Offset: 0x002B17B2
	[XuiXmlBinding("name")]
	public string PlayerName
	{
		get
		{
			return GamePrefs.GetString(EnumGamePrefs.PlayerName) ?? "";
		}
	}
}
