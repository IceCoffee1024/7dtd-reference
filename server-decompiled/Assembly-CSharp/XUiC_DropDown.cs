using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000E9D RID: 3741
[Preserve]
public class XUiC_DropDown : XUiController
{
	// Token: 0x140000AB RID: 171
	// (add) Token: 0x0600737B RID: 29563 RVA: 0x002C3008 File Offset: 0x002C1208
	// (remove) Token: 0x0600737C RID: 29564 RVA: 0x002C3040 File Offset: 0x002C1240
	public event XUiEvent_InputOnSubmitEventHandler OnSubmitHandler;

	// Token: 0x140000AC RID: 172
	// (add) Token: 0x0600737D RID: 29565 RVA: 0x002C3078 File Offset: 0x002C1278
	// (remove) Token: 0x0600737E RID: 29566 RVA: 0x002C30B0 File Offset: 0x002C12B0
	public event XUiC_DropDown.XUiEvent_InputOnChangedEventHandler OnChangeHandler;

	// Token: 0x17000D7B RID: 3451
	// (get) Token: 0x0600737F RID: 29567 RVA: 0x002C30E5 File Offset: 0x002C12E5
	public int PageLength
	{
		get
		{
			XUiC_DropDown.Entry[] array = this.listEntryControllers;
			if (array == null)
			{
				return 1;
			}
			return array.Length;
		}
	}

	// Token: 0x17000D7C RID: 3452
	// (get) Token: 0x06007380 RID: 29568 RVA: 0x002C30F5 File Offset: 0x002C12F5
	// (set) Token: 0x06007381 RID: 29569 RVA: 0x002C30FD File Offset: 0x002C12FD
	[XuiXmlBinding("dropdown_open")]
	public bool DropdownOpen
	{
		get
		{
			return this.dropdownOpen;
		}
		set
		{
			if (value == this.dropdownOpen)
			{
				return;
			}
			this.dropdownOpen = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D7D RID: 3453
	// (get) Token: 0x06007382 RID: 29570 RVA: 0x002C3117 File Offset: 0x002C1317
	// (set) Token: 0x06007383 RID: 29571 RVA: 0x002C3120 File Offset: 0x002C1320
	public int Page
	{
		get
		{
			return this.page;
		}
		set
		{
			int num = Mathf.Clamp(value, 0, this.LastPage);
			if (num == this.page)
			{
				return;
			}
			this.page = num;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D7E RID: 3454
	// (get) Token: 0x06007384 RID: 29572 RVA: 0x002C3153 File Offset: 0x002C1353
	public int LastPage
	{
		get
		{
			return Math.Max(0, Mathf.CeilToInt((float)this.filteredEntries.Count / (float)this.PageLength) - 1);
		}
	}

	// Token: 0x17000D7F RID: 3455
	// (get) Token: 0x06007385 RID: 29573 RVA: 0x002C3176 File Offset: 0x002C1376
	public int EntryCount
	{
		get
		{
			return this.filteredEntries.Count;
		}
	}

	// Token: 0x17000D80 RID: 3456
	// (get) Token: 0x06007386 RID: 29574 RVA: 0x002C3183 File Offset: 0x002C1383
	// (set) Token: 0x06007387 RID: 29575 RVA: 0x002C3190 File Offset: 0x002C1390
	public string Text
	{
		get
		{
			return this.TextInput.Text;
		}
		set
		{
			if (value == this.TextInput.Text)
			{
				return;
			}
			this.TextInput.Text = value;
			this.UpdateFilteredList();
		}
	}

	// Token: 0x17000D81 RID: 3457
	// (get) Token: 0x06007388 RID: 29576 RVA: 0x002C31B8 File Offset: 0x002C13B8
	// (set) Token: 0x06007389 RID: 29577 RVA: 0x002C31C0 File Offset: 0x002C13C0
	[XuiXmlAttribute("dropdown_hovercolor", false)]
	public Color DropdownHoverColor
	{
		get
		{
			return this.dropdownHoverColor;
		}
		set
		{
			if (value == this.dropdownHoverColor)
			{
				return;
			}
			this.dropdownHoverColor = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D82 RID: 3458
	// (get) Token: 0x0600738A RID: 29578 RVA: 0x002C31DF File Offset: 0x002C13DF
	// (set) Token: 0x0600738B RID: 29579 RVA: 0x002C31E7 File Offset: 0x002C13E7
	[XuiXmlAttribute("dropdown_textcolor", false)]
	public Color DropdownTextColor
	{
		get
		{
			return this.dropdownTextColor;
		}
		set
		{
			if (value == this.dropdownTextColor)
			{
				return;
			}
			this.dropdownTextColor = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D83 RID: 3459
	// (get) Token: 0x0600738C RID: 29580 RVA: 0x002C3206 File Offset: 0x002C1406
	[XuiXmlBinding("valid_input")]
	public bool ValidInput
	{
		get
		{
			return this.AllowCustomValue || (this.TextInput != null && this.AllEntries.Contains(this.Text));
		}
	}

	// Token: 0x17000D84 RID: 3460
	// (get) Token: 0x0600738D RID: 29581 RVA: 0x002C322D File Offset: 0x002C142D
	// (set) Token: 0x0600738E RID: 29582 RVA: 0x002C3235 File Offset: 0x002C1435
	[XuiXmlAttribute("thumbareasize", false)]
	public float ThumbAreaSize
	{
		get
		{
			return this.thumbAreaSize;
		}
		set
		{
			if (Mathf.Approximately(this.thumbAreaSize, value))
			{
				return;
			}
			this.thumbAreaSize = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D85 RID: 3461
	// (get) Token: 0x0600738F RID: 29583 RVA: 0x002C3254 File Offset: 0x002C1454
	// (set) Token: 0x06007390 RID: 29584 RVA: 0x002C325C File Offset: 0x002C145C
	[XuiXmlAttribute("sortentries", false)]
	public bool SortEntries
	{
		get
		{
			return this.sortEntries;
		}
		set
		{
			if (value == this.sortEntries)
			{
				return;
			}
			this.sortEntries = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D86 RID: 3462
	// (get) Token: 0x06007391 RID: 29585 RVA: 0x002C3276 File Offset: 0x002C1476
	// (set) Token: 0x06007392 RID: 29586 RVA: 0x002C327E File Offset: 0x002C147E
	[XuiXmlAttribute("clearonopen", false)]
	public bool ClearOnOpen
	{
		get
		{
			return this.clearOnOpen;
		}
		set
		{
			if (value == this.clearOnOpen)
			{
				return;
			}
			this.clearOnOpen = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D87 RID: 3463
	// (get) Token: 0x06007393 RID: 29587 RVA: 0x002C3298 File Offset: 0x002C1498
	// (set) Token: 0x06007394 RID: 29588 RVA: 0x002C32A0 File Offset: 0x002C14A0
	[XuiXmlAttribute("allowcustomvalue", false)]
	public bool AllowCustomValue
	{
		get
		{
			return this.allowCustomValue;
		}
		set
		{
			if (value == this.allowCustomValue)
			{
				return;
			}
			this.allowCustomValue = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D88 RID: 3464
	// (get) Token: 0x06007395 RID: 29589 RVA: 0x002C32BA File Offset: 0x002C14BA
	[XuiXmlBinding("thumb_size")]
	public int ThumbSize
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return Mathf.RoundToInt(this.ThumbAreaSize / (float)(this.LastPage + 1));
		}
	}

	// Token: 0x17000D89 RID: 3465
	// (get) Token: 0x06007396 RID: 29590 RVA: 0x002C32D1 File Offset: 0x002C14D1
	[XuiXmlBinding("thumb_position")]
	public int ThumbPosition
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return Mathf.RoundToInt((float)this.Page / (float)(this.LastPage + 1) * this.ThumbAreaSize);
		}
	}

	// Token: 0x06007397 RID: 29591 RVA: 0x002C32F0 File Offset: 0x002C14F0
	public override void Init()
	{
		base.Init();
		XUiController childById = base.GetChildById("pageUp");
		if (childById != null)
		{
			childById.OnPress += this.handlePageUpPress;
		}
		XUiController childById2 = base.GetChildById("pageDown");
		if (childById2 != null)
		{
			childById2.OnPress += this.handlePageDownPress;
		}
		this.handlePageDownAction = new Func<bool>(this.handlePageDown);
		this.handlePageUpAction = new Func<bool>(this.handlePageUp);
		for (int i = 0; i < this.listEntryControllers.Length; i++)
		{
			if (this.listEntryControllers[i] != null)
			{
				this.listEntryControllers[i].Owner = this;
			}
			else
			{
				Log.Warning("[XUi] DropDown elements do not have the correct controller set (should be \"XUiC_DropDown+Entry\")");
			}
		}
		XUiController childById3 = base.GetChildById("btnDropdown");
		if (childById3 != null)
		{
			childById3.OnPress += this.BtnDropdown_OnPress;
		}
	}

	// Token: 0x06007398 RID: 29592 RVA: 0x002C33C1 File Offset: 0x002C15C1
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnDropdown_OnPress(XUiController _sender, int _mouseButton)
	{
		this.DropdownOpen = !this.DropdownOpen;
	}

	// Token: 0x06007399 RID: 29593 RVA: 0x002C33D2 File Offset: 0x002C15D2
	[XuiBindEvent("OnInputSelectedHandler", "TextInput")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnInputSelected(XUiController _sender, bool _selected)
	{
		if (_selected)
		{
			this.DropdownOpen = true;
			return;
		}
		ThreadManager.StartCoroutine(this.closeDropdownLater());
	}

	// Token: 0x0600739A RID: 29594 RVA: 0x002C33EB File Offset: 0x002C15EB
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator closeDropdownLater()
	{
		while (this.xui.playerUI.playerInput.GUIActions.LeftClick.IsPressed)
		{
			yield return null;
		}
		yield return null;
		if (!this.TextInput.IsSelected)
		{
			this.DropdownOpen = false;
		}
		yield break;
	}

	// Token: 0x0600739B RID: 29595 RVA: 0x002C33FA File Offset: 0x002C15FA
	[XuiBindEvent("OnSubmitHandler", "TextInput")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnInputSubmit(XUiController _sender, string _text)
	{
		this.DropdownOpen = false;
		this.TextInput.SetSelected(false, false);
		this.OnInputChanged(_sender, _text, false);
		this.sendSubmitEvent();
	}

	// Token: 0x0600739C RID: 29596 RVA: 0x002C341F File Offset: 0x002C161F
	[XuiBindEvent("OnChangeHandler", "TextInput")]
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnInputChanged(XUiController _sender, string _text, bool _changeFromCode)
	{
		this.UpdateFilteredList();
		base.RefreshBindings();
		this.sendChangedEvent(_changeFromCode);
	}

	// Token: 0x0600739D RID: 29597 RVA: 0x002C3434 File Offset: 0x002C1634
	[PublicizedFrom(EAccessModifier.Private)]
	public void sendChangedEvent(bool _changeFromCode)
	{
		XUiC_DropDown.XUiEvent_InputOnChangedEventHandler onChangeHandler = this.OnChangeHandler;
		if (onChangeHandler == null)
		{
			return;
		}
		onChangeHandler(this, this.Text, this.ValidInput, _changeFromCode);
	}

	// Token: 0x0600739E RID: 29598 RVA: 0x002C3454 File Offset: 0x002C1654
	[PublicizedFrom(EAccessModifier.Private)]
	public void sendSubmitEvent()
	{
		XUiEvent_InputOnSubmitEventHandler onSubmitHandler = this.OnSubmitHandler;
		if (onSubmitHandler == null)
		{
			return;
		}
		onSubmitHandler(this, this.Text);
	}

	// Token: 0x0600739F RID: 29599 RVA: 0x002C3470 File Offset: 0x002C1670
	public void UpdateFilteredList()
	{
		XUiC_TextInput textInput = this.TextInput;
		string text = ((textInput != null) ? textInput.Text : null);
		this.filteredEntries.Clear();
		if (!string.IsNullOrEmpty(text))
		{
			using (List<string>.Enumerator enumerator = this.AllEntries.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string text2 = enumerator.Current;
					if (text2.ContainsCaseInsensitive(text))
					{
						this.filteredEntries.Add(text2);
					}
				}
				goto IL_007B;
			}
		}
		this.filteredEntries.AddRange(this.AllEntries);
		IL_007B:
		if (this.SortEntries)
		{
			this.filteredEntries.Sort();
		}
		this.Page = 0;
		this.IsDirty = true;
	}

	// Token: 0x060073A0 RID: 29600 RVA: 0x002C352C File Offset: 0x002C172C
	[XuiBindEvent("OnScroll", null)]
	[XuiBindEvent("OnScroll", "listEntryControllers")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleOnScroll(XUiController _sender, float _delta)
	{
		if (_delta > 0f)
		{
			this.handlePageDown();
			return;
		}
		this.handlePageUp();
	}

	// Token: 0x060073A1 RID: 29601 RVA: 0x002C3545 File Offset: 0x002C1745
	[PublicizedFrom(EAccessModifier.Private)]
	public void handlePageDownPress(XUiController _sender, int _mouseButton)
	{
		this.handlePageDown();
	}

	// Token: 0x060073A2 RID: 29602 RVA: 0x002C354E File Offset: 0x002C174E
	[PublicizedFrom(EAccessModifier.Private)]
	public void handlePageUpPress(XUiController _sender, int _mouseButton)
	{
		this.handlePageUp();
	}

	// Token: 0x060073A3 RID: 29603 RVA: 0x002C3558 File Offset: 0x002C1758
	[PublicizedFrom(EAccessModifier.Private)]
	public bool handlePageDown()
	{
		if (!this.TextInput.IsSelected)
		{
			this.TextInput.SetSelected(true, false);
		}
		if (this.page > 0)
		{
			int num = this.Page;
			this.Page = num - 1;
			return true;
		}
		return false;
	}

	// Token: 0x060073A4 RID: 29604 RVA: 0x002C359C File Offset: 0x002C179C
	[PublicizedFrom(EAccessModifier.Private)]
	public bool handlePageUp()
	{
		if (!this.TextInput.IsSelected)
		{
			this.TextInput.SetSelected(true, false);
		}
		if ((this.page + 1) * this.PageLength < this.filteredEntries.Count)
		{
			int num = this.Page;
			this.Page = num + 1;
			return true;
		}
		return false;
	}

	// Token: 0x060073A5 RID: 29605 RVA: 0x002C35F4 File Offset: 0x002C17F4
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateCurrentPageContents()
	{
		for (int i = 0; i < this.PageLength; i++)
		{
			int num = i + this.PageLength * this.page;
			this.listEntryControllers[i].Text = ((num < this.filteredEntries.Count) ? this.filteredEntries[num] : null);
		}
	}

	// Token: 0x060073A6 RID: 29606 RVA: 0x002C364C File Offset: 0x002C184C
	public override void Update(float _dt)
	{
		if (this.IsDirty)
		{
			if (this.page > this.LastPage)
			{
				this.Page = this.LastPage;
			}
			this.updateCurrentPageContents();
			base.RefreshBindings();
			this.IsDirty = false;
		}
		base.Update(_dt);
		if (base.ViewComponent.IsVisible)
		{
			XUi.HandlePaging(this.xui, this.handlePageUpAction, this.handlePageDownAction, false);
		}
	}

	// Token: 0x060073A7 RID: 29607 RVA: 0x002C36BA File Offset: 0x002C18BA
	public override void OnOpen()
	{
		base.OnOpen();
		if (this.ClearOnOpen)
		{
			this.Text = string.Empty;
		}
		this.DropdownOpen = false;
		this.IsDirty = true;
		base.RefreshBindings();
	}

	// Token: 0x0400569B RID: 22171
	public readonly List<string> AllEntries = new List<string>();

	// Token: 0x0400569C RID: 22172
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<string> filteredEntries = new List<string>();

	// Token: 0x0400569D RID: 22173
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_DropDown.Entry[] listEntryControllers;

	// Token: 0x0400569E RID: 22174
	[XuiBindComponent("input", false)]
	public readonly XUiC_TextInput TextInput;

	// Token: 0x0400569F RID: 22175
	[PublicizedFrom(EAccessModifier.Private)]
	public Func<bool> handlePageDownAction;

	// Token: 0x040056A0 RID: 22176
	[PublicizedFrom(EAccessModifier.Private)]
	public Func<bool> handlePageUpAction;

	// Token: 0x040056A1 RID: 22177
	[PublicizedFrom(EAccessModifier.Private)]
	public float thumbAreaSize;

	// Token: 0x040056A2 RID: 22178
	[PublicizedFrom(EAccessModifier.Private)]
	public Color dropdownHoverColor;

	// Token: 0x040056A3 RID: 22179
	[PublicizedFrom(EAccessModifier.Private)]
	public Color dropdownTextColor;

	// Token: 0x040056A4 RID: 22180
	[PublicizedFrom(EAccessModifier.Private)]
	public bool sortEntries;

	// Token: 0x040056A5 RID: 22181
	[PublicizedFrom(EAccessModifier.Private)]
	public bool clearOnOpen;

	// Token: 0x040056A6 RID: 22182
	[PublicizedFrom(EAccessModifier.Private)]
	public bool allowCustomValue = true;

	// Token: 0x040056A7 RID: 22183
	[PublicizedFrom(EAccessModifier.Private)]
	public int page;

	// Token: 0x040056A8 RID: 22184
	[PublicizedFrom(EAccessModifier.Private)]
	public bool dropdownOpen;

	// Token: 0x02000E9E RID: 3742
	[Preserve]
	public class Entry : XUiController
	{
		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x060073A9 RID: 29609 RVA: 0x002C370E File Offset: 0x002C190E
		// (set) Token: 0x060073AA RID: 29610 RVA: 0x002C371F File Offset: 0x002C191F
		[XuiXmlBinding("name")]
		public string Text
		{
			get
			{
				return this.text ?? "";
			}
			set
			{
				if (value == this.text)
				{
					return;
				}
				this.text = value;
				this.IsDirty = true;
			}
		}

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x060073AB RID: 29611 RVA: 0x002C373E File Offset: 0x002C193E
		[XuiXmlBinding("textcolor")]
		public Color TextColor
		{
			get
			{
				if (this.Owner == null)
				{
					return new Color(100f, 100f, 100f);
				}
				if (!this.hovered)
				{
					return this.Owner.DropdownTextColor;
				}
				return this.Owner.DropdownHoverColor;
			}
		}

		// Token: 0x060073AC RID: 29612 RVA: 0x002C377C File Offset: 0x002C197C
		public override void OnOpen()
		{
			base.OnOpen();
			this.hovered = false;
			this.IsDirty = true;
		}

		// Token: 0x060073AD RID: 29613 RVA: 0x002C3792 File Offset: 0x002C1992
		[XuiBindEvent("OnPress", null)]
		[PublicizedFrom(EAccessModifier.Protected)]
		public void OnPressed(XUiController _sender, int _mouseButton)
		{
			this.Owner.Text = this.text;
			this.Owner.DropdownOpen = false;
			this.Owner.sendChangedEvent(false);
			this.Owner.sendSubmitEvent();
		}

		// Token: 0x060073AE RID: 29614 RVA: 0x002C37C8 File Offset: 0x002C19C8
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void OnHovered(bool _isOver)
		{
			base.OnHovered(_isOver);
			this.hovered = _isOver;
			this.IsDirty = true;
		}

		// Token: 0x060073AF RID: 29615 RVA: 0x00293A3B File Offset: 0x00291C3B
		public override void Update(float _dt)
		{
			base.Update(_dt);
			base.handleDirtyUpdateDefault();
		}

		// Token: 0x040056A9 RID: 22185
		public XUiC_DropDown Owner;

		// Token: 0x040056AA RID: 22186
		[PublicizedFrom(EAccessModifier.Private)]
		public string text;

		// Token: 0x040056AB RID: 22187
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hovered;
	}

	// Token: 0x02000E9F RID: 3743
	// (Invoke) Token: 0x060073B2 RID: 29618
	public delegate void XUiEvent_InputOnChangedEventHandler(XUiController _sender, string _text, bool _validInput, bool _changeFromCode);
}
