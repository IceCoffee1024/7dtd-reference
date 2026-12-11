using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000FAF RID: 4015
[Preserve]
public class XUiC_MapSubPopupEntry : XUiController
{
	// Token: 0x06007E43 RID: 32323 RVA: 0x00300944 File Offset: 0x002FEB44
	public override void Init()
	{
		base.Init();
		base.OnPress += this.onPressed;
		base.OnVisiblity += this.XUiC_MapSubPopupEntry_OnVisiblity;
	}

	// Token: 0x06007E44 RID: 32324 RVA: 0x00300970 File Offset: 0x002FEB70
	[PublicizedFrom(EAccessModifier.Private)]
	public void XUiC_MapSubPopupEntry_OnVisiblity(XUiController _sender, bool _visibleSelf, bool _visibleInScene)
	{
		this.select(false);
	}

	// Token: 0x06007E45 RID: 32325 RVA: 0x00300979 File Offset: 0x002FEB79
	public void SetIndex(int _idx)
	{
		this.index = _idx;
	}

	// Token: 0x06007E46 RID: 32326 RVA: 0x00300984 File Offset: 0x002FEB84
	public void SetSpriteName(string _s)
	{
		this.spriteName = _s;
		for (int i = 0; i < base.Parent.Children.Count; i++)
		{
			XUiView viewComponent = base.Parent.Children[i].ViewComponent;
			if (viewComponent.ID.EqualsCaseInsensitive("icon"))
			{
				((XUiV_Sprite)viewComponent).SpriteName = _s;
			}
		}
	}

	// Token: 0x06007E47 RID: 32327 RVA: 0x003009E8 File Offset: 0x002FEBE8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnHovered(bool _isOver)
	{
		this.select(_isOver);
	}

	// Token: 0x06007E48 RID: 32328 RVA: 0x003009F4 File Offset: 0x002FEBF4
	[PublicizedFrom(EAccessModifier.Private)]
	public void onPressed(XUiController _sender, int _mouseButton)
	{
		this.select(true);
		((XUiC_MapArea)this.xui.GetWindow("mapArea").Controller).OnWaypointEntryChosen(this.spriteName);
		XUiC_MapEnterWaypoint childByType = this.xui.GetWindow("mapAreaEnterWaypointName").Controller.GetChildByType<XUiC_MapEnterWaypoint>();
		int num = this.index / 10;
		int num2 = this.index % 10;
		Vector2i vector2i = this.xui.GetWindow("mapAreaChooseWaypoint").Position + new Vector2i(52 * (num + 1), num2 * -43);
		childByType.Show(vector2i);
	}

	// Token: 0x06007E49 RID: 32329 RVA: 0x00300A8C File Offset: 0x002FEC8C
	[PublicizedFrom(EAccessModifier.Private)]
	public void select(bool _bSelect)
	{
		XUiV_Sprite xuiV_Sprite = (XUiV_Sprite)this.viewComponent;
		if (xuiV_Sprite != null)
		{
			xuiV_Sprite.Color = (_bSelect ? new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue) : new Color32(64, 64, 64, byte.MaxValue));
			xuiV_Sprite.SpriteName = (_bSelect ? "ui_game_select_row" : "menu_empty");
		}
	}

	// Token: 0x06007E4A RID: 32330 RVA: 0x00300970 File Offset: 0x002FEB70
	public void Reset()
	{
		this.select(false);
	}

	// Token: 0x04005DAC RID: 23980
	[PublicizedFrom(EAccessModifier.Private)]
	public int index;

	// Token: 0x04005DAD RID: 23981
	[PublicizedFrom(EAccessModifier.Private)]
	public string spriteName;
}
