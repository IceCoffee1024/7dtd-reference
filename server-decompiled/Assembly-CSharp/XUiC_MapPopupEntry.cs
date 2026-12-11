using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000FAB RID: 4011
[Preserve]
public class XUiC_MapPopupEntry : XUiController
{
	// Token: 0x06007E35 RID: 32309 RVA: 0x003002EC File Offset: 0x002FE4EC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnHovered(bool _isOver)
	{
		XUiV_Sprite xuiV_Sprite = (XUiV_Sprite)base.GetChildById("background").ViewComponent;
		if (xuiV_Sprite != null)
		{
			xuiV_Sprite.Color = (_isOver ? new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue) : new Color32(64, 64, 64, byte.MaxValue));
			xuiV_Sprite.SpriteName = (_isOver ? "ui_game_select_row" : "menu_empty");
		}
		base.OnHovered(_isOver);
	}
}
