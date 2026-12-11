using System;
using UnityEngine.Scripting;

// Token: 0x02000FB0 RID: 4016
[Preserve]
public class XUiC_MapSubPopupList : XUiController
{
	// Token: 0x06007E4C RID: 32332 RVA: 0x00300AF8 File Offset: 0x002FECF8
	public override void Init()
	{
		base.Init();
		for (int i = 0; i < this.children.Count; i++)
		{
			XUiController xuiController = this.children[i].Children[0];
			if (xuiController is XUiC_MapSubPopupEntry)
			{
				XUiC_MapSubPopupEntry xuiC_MapSubPopupEntry = (XUiC_MapSubPopupEntry)xuiController;
				xuiC_MapSubPopupEntry.SetIndex(i);
				xuiC_MapSubPopupEntry.SetSpriteName(XUiC_MapSubPopupList.sprites[i % XUiC_MapSubPopupList.sprites.Length]);
			}
		}
	}

	// Token: 0x06007E4D RID: 32333 RVA: 0x00300B64 File Offset: 0x002FED64
	[PublicizedFrom(EAccessModifier.Internal)]
	public void ResetList()
	{
		for (int i = 0; i < this.children.Count; i++)
		{
			XUiController xuiController = this.children[i].Children[0];
			if (xuiController is XUiC_MapSubPopupEntry)
			{
				((XUiC_MapSubPopupEntry)xuiController).Reset();
			}
		}
		this.children[0].SelectCursorElement(true, false);
	}

	// Token: 0x04005DAE RID: 23982
	[PublicizedFrom(EAccessModifier.Private)]
	public static string[] sprites = new string[]
	{
		"ui_game_symbol_map_cave", "ui_game_symbol_map_cabin", "ui_game_symbol_map_campsite", "ui_game_symbol_map_city", "ui_game_symbol_map_fortress", "ui_game_symbol_map_civil", "ui_game_symbol_map_house", "ui_game_symbol_map_town", "ui_game_symbol_map_trader", "ui_game_symbol_x",
		"ui_game_symbol_book", "ui_game_symbol_coin", "ui_game_symbol_safe", "ui_game_symbol_treasure", "ui_game_symbol_radial_number_1", "ui_game_symbol_radial_number_2", "ui_game_symbol_radial_number_3", "ui_game_symbol_radial_number_4", "ui_game_symbol_radial_number_5", "ui_game_symbol_check"
	};
}
