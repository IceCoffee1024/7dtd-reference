using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000FC1 RID: 4033
[Preserve]
public class XUiC_OptionsSelector : XUiController
{
	// Token: 0x140000D5 RID: 213
	// (add) Token: 0x06007ED2 RID: 32466 RVA: 0x003041A8 File Offset: 0x003023A8
	// (remove) Token: 0x06007ED3 RID: 32467 RVA: 0x003041E0 File Offset: 0x003023E0
	public event XUiEvent_OnOptionSelectionChanged OnSelectionChanged;

	// Token: 0x17000EF3 RID: 3827
	// (get) Token: 0x06007ED4 RID: 32468 RVA: 0x00304215 File Offset: 0x00302415
	// (set) Token: 0x06007ED5 RID: 32469 RVA: 0x0030421D File Offset: 0x0030241D
	public int SelectedIndex
	{
		get
		{
			return this.selectedIndex;
		}
		set
		{
			this.selectedIndex = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000EF4 RID: 3828
	// (get) Token: 0x06007ED6 RID: 32470 RVA: 0x0030422D File Offset: 0x0030242D
	// (set) Token: 0x06007ED7 RID: 32471 RVA: 0x0030423A File Offset: 0x0030243A
	public string Title
	{
		get
		{
			return this.lblTitle.Text;
		}
		set
		{
			this.lblTitle.Text = value;
		}
	}

	// Token: 0x06007ED8 RID: 32472 RVA: 0x00304248 File Offset: 0x00302448
	public override void Init()
	{
		base.Init();
		this.leftArrow = base.GetChildById("leftArrow");
		this.rightArrow = base.GetChildById("rightArrow");
		this.textArea = base.GetChildById("textArea");
		this.clickable = base.GetChildById("clickable").ViewComponent;
		this.lblSelected = this.textArea.GetChildById("lblText").ViewComponent as XUiV_Label;
		this.lblTitle = base.GetChildById("lblTitle").ViewComponent as XUiV_Label;
		this.leftArrow.OnPress += this.HandleLeftArrowOnPress;
		this.rightArrow.OnPress += this.HandleRightArrowOnPress;
		this.rightArrow.ViewComponent.Position = new Vector2i(base.ViewComponent.Size.x - 30, this.rightArrow.ViewComponent.Position.y);
		this.textArea.ViewComponent.Size = new Vector2i(base.ViewComponent.Size.x - 80, this.textArea.ViewComponent.Size.y);
	}

	// Token: 0x06007ED9 RID: 32473 RVA: 0x00304387 File Offset: 0x00302587
	[PublicizedFrom(EAccessModifier.Protected)]
	public void HandleSelectionChangedEvent()
	{
		if (this.OnSelectionChanged != null)
		{
			this.OnSelectionChanged(this, this.selectedIndex);
		}
	}

	// Token: 0x06007EDA RID: 32474 RVA: 0x003043A4 File Offset: 0x003025A4
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.xui.playerUI.CursorController.navigationTarget == this.clickable)
		{
			XUi.HandlePaging(this.xui, new Func<bool>(this.CycleRight), new Func<bool>(this.CycleLeft), false);
		}
		if (this.IsDirty)
		{
			if (this.items.Count > this.SelectedIndex)
			{
				this.lblSelected.Text = this.items[this.SelectedIndex];
			}
			else
			{
				this.lblSelected.Text = "";
			}
			this.IsDirty = false;
		}
	}

	// Token: 0x06007EDB RID: 32475 RVA: 0x00304449 File Offset: 0x00302649
	[PublicizedFrom(EAccessModifier.Protected)]
	public void HandleLeftArrowOnPress(XUiController _sender, int _mouseButton)
	{
		this.CycleLeft();
	}

	// Token: 0x06007EDC RID: 32476 RVA: 0x00304452 File Offset: 0x00302652
	[PublicizedFrom(EAccessModifier.Protected)]
	public void HandleRightArrowOnPress(XUiController _sender, int _mouseButton)
	{
		this.CycleRight();
	}

	// Token: 0x06007EDD RID: 32477 RVA: 0x0030445C File Offset: 0x0030265C
	public bool CycleLeft()
	{
		this.SelectedIndex -= this.Step;
		if (this.BoundsHandling == XUiC_OptionsSelector.BoundsHandlingTypes.Clamp)
		{
			if (this.SelectedIndex < 0)
			{
				this.SelectedIndex = 0;
				return false;
			}
		}
		else if (this.SelectedIndex < 0)
		{
			this.SelectedIndex = this.MaxCount - 1;
		}
		this.HandleSelectionChangedEvent();
		return true;
	}

	// Token: 0x06007EDE RID: 32478 RVA: 0x003044B4 File Offset: 0x003026B4
	public bool CycleRight()
	{
		this.SelectedIndex += this.Step;
		if (this.BoundsHandling == XUiC_OptionsSelector.BoundsHandlingTypes.Clamp)
		{
			if (this.SelectedIndex >= this.MaxCount)
			{
				this.SelectedIndex = this.MaxCount - 1;
				return false;
			}
		}
		else if (this.SelectedIndex >= this.MaxCount)
		{
			this.SelectedIndex = 0;
		}
		this.HandleSelectionChangedEvent();
		return true;
	}

	// Token: 0x06007EDF RID: 32479 RVA: 0x00304516 File Offset: 0x00302716
	public void SetIndex(int newIndex)
	{
		if (this.SelectedIndex != newIndex)
		{
			this.SelectedIndex = newIndex;
			this.HandleSelectionChangedEvent();
		}
	}

	// Token: 0x06007EE0 RID: 32480 RVA: 0x0030452E File Offset: 0x0030272E
	public void ClearItems()
	{
		this.items.Clear();
		this.SelectedIndex = 0;
		this.MaxCount = 0;
		this.IsDirty = true;
	}

	// Token: 0x06007EE1 RID: 32481 RVA: 0x00304550 File Offset: 0x00302750
	public int AddItem(string item)
	{
		this.items.Add(item);
		this.MaxCount = this.items.Count;
		this.IsDirty = true;
		return this.items.Count - 1;
	}

	// Token: 0x04005E0B RID: 24075
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiController leftArrow;

	// Token: 0x04005E0C RID: 24076
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiController rightArrow;

	// Token: 0x04005E0D RID: 24077
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiController textArea;

	// Token: 0x04005E0E RID: 24078
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiV_Label lblTitle;

	// Token: 0x04005E0F RID: 24079
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiV_Label lblSelected;

	// Token: 0x04005E10 RID: 24080
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiView clickable;

	// Token: 0x04005E11 RID: 24081
	public XUiC_OptionsSelector.BoundsHandlingTypes BoundsHandling = XUiC_OptionsSelector.BoundsHandlingTypes.Wrap;

	// Token: 0x04005E12 RID: 24082
	[PublicizedFrom(EAccessModifier.Private)]
	public int selectedIndex = 1;

	// Token: 0x04005E13 RID: 24083
	public int MaxCount = 1;

	// Token: 0x04005E14 RID: 24084
	public int Step = 1;

	// Token: 0x04005E15 RID: 24085
	[PublicizedFrom(EAccessModifier.Private)]
	public List<string> items = new List<string>();

	// Token: 0x02000FC2 RID: 4034
	public enum BoundsHandlingTypes
	{
		// Token: 0x04005E17 RID: 24087
		Clamp,
		// Token: 0x04005E18 RID: 24088
		Wrap
	}
}
