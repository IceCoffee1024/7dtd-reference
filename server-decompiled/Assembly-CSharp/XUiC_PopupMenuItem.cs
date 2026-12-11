using System;
using UnityEngine.Scripting;

// Token: 0x02000D66 RID: 3430
[Preserve]
public class XUiC_PopupMenuItem : XUiController
{
	// Token: 0x17000B1F RID: 2847
	// (get) Token: 0x060067EC RID: 26604 RVA: 0x00294983 File Offset: 0x00292B83
	[XuiXmlBinding("menuicon")]
	public string Icon
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_PopupMenuItem.Entry entry = this.itemEntry;
			return ((entry != null) ? entry.IconName : null) ?? "";
		}
	}

	// Token: 0x17000B20 RID: 2848
	// (get) Token: 0x060067ED RID: 26605 RVA: 0x002949A0 File Offset: 0x00292BA0
	[XuiXmlBinding("menutext")]
	public string Text
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_PopupMenuItem.Entry entry = this.itemEntry;
			return ((entry != null) ? entry.Text : null) ?? "";
		}
	}

	// Token: 0x17000B21 RID: 2849
	// (get) Token: 0x060067EE RID: 26606 RVA: 0x002949BD File Offset: 0x00292BBD
	[XuiXmlBinding("enabled")]
	public bool EntryEnabled
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_PopupMenuItem.Entry entry = this.itemEntry;
			return entry != null && entry.IsEnabled;
		}
	}

	// Token: 0x17000B22 RID: 2850
	// (get) Token: 0x060067EF RID: 26607 RVA: 0x002949D0 File Offset: 0x00292BD0
	[XuiXmlBinding("hovered")]
	public bool EntryHovered
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.isOver;
		}
	}

	// Token: 0x17000B23 RID: 2851
	// (get) Token: 0x060067F0 RID: 26608 RVA: 0x002949D8 File Offset: 0x00292BD8
	[XuiXmlBinding("type")]
	public XUiC_PopupMenuItem.EEntryType EntryType
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_PopupMenuItem.Entry entry = this.itemEntry;
			if (entry == null)
			{
				return XUiC_PopupMenuItem.EEntryType.Button;
			}
			return entry.EntryType;
		}
	}

	// Token: 0x060067F1 RID: 26609 RVA: 0x002949EB File Offset: 0x00292BEB
	public override void Init()
	{
		base.Init();
		this.label.Overflow = UILabel.Overflow.ResizeFreely;
	}

	// Token: 0x060067F2 RID: 26610 RVA: 0x002949FF File Offset: 0x00292BFF
	[XuiBindEvent("OnHoveredStateChanged", "slider")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void sliderHoveredChanged(XUiController _sender, bool _isOverMainArea, bool _isOverAnyPart)
	{
		this.OnHovered(this, _isOverAnyPart);
	}

	// Token: 0x060067F3 RID: 26611 RVA: 0x00294A09 File Offset: 0x00292C09
	[XuiBindEvent("OnHover", null)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnHovered(XUiController _sender, bool _isOver)
	{
		this.isOver = _isOver;
		this.parentPopup.IsOver = _isOver;
		base.RefreshBindings();
	}

	// Token: 0x060067F4 RID: 26612 RVA: 0x00294A24 File Offset: 0x00292C24
	[XuiBindEvent("OnPress", null)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void onPressed(XUiController _sender, int _mouseButton)
	{
		XUiC_PopupMenuItem.Entry entry = this.itemEntry;
		if (entry == null)
		{
			return;
		}
		if (entry.EntryType != XUiC_PopupMenuItem.EEntryType.Button)
		{
			return;
		}
		this.parentPopup.Close();
		if (entry.IsEnabled)
		{
			entry.HandleItemClicked();
		}
	}

	// Token: 0x060067F5 RID: 26613 RVA: 0x00294A5E File Offset: 0x00292C5E
	[XuiBindEvent("OnValueChanged", "slider")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void onValueChanged(XUiController _sender, double _oldValue, double _newValue)
	{
		if (this.itemEntry == null)
		{
			return;
		}
		if (this.itemEntry.EntryType != XUiC_PopupMenuItem.EEntryType.Slider)
		{
			return;
		}
		if (this.itemEntry.IsEnabled)
		{
			this.itemEntry.HandleValueChanged(_newValue);
		}
	}

	// Token: 0x060067F6 RID: 26614 RVA: 0x00294A94 File Offset: 0x00292C94
	public int SetEntry(XUiC_PopupMenuItem.Entry _entry)
	{
		this.itemEntry = _entry;
		base.RefreshBindings();
		this.label.SetTextImmediately(this.label.Text);
		base.ViewComponent.IsVisible = _entry != null;
		if (_entry == null)
		{
			return 0;
		}
		if (_entry.EntryType == XUiC_PopupMenuItem.EEntryType.Slider)
		{
			this.slider.Value = _entry.Value;
			this.slider.Enabled = _entry.IsEnabled;
		}
		if (_entry.EntryType != XUiC_PopupMenuItem.EEntryType.Button)
		{
			return this.parentPopup.SliderMinWidth;
		}
		return (int)this.label.PrintedSize.x;
	}

	// Token: 0x04005037 RID: 20535
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isOver;

	// Token: 0x04005038 RID: 20536
	[XuiBindParent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_PopupMenu parentPopup;

	// Token: 0x04005039 RID: 20537
	[XuiBindComponent("lblText", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_Label label;

	// Token: 0x0400503A RID: 20538
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_ComboBoxFloat slider;

	// Token: 0x0400503B RID: 20539
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_PopupMenuItem.Entry itemEntry;

	// Token: 0x02000D67 RID: 3431
	public enum EEntryType
	{
		// Token: 0x0400503D RID: 20541
		Button,
		// Token: 0x0400503E RID: 20542
		Slider
	}

	// Token: 0x02000D68 RID: 3432
	public class Entry
	{
		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x060067F8 RID: 26616 RVA: 0x00294B28 File Offset: 0x00292D28
		// (set) Token: 0x060067F9 RID: 26617 RVA: 0x00294B30 File Offset: 0x00292D30
		public object Tag { get; set; }

		// Token: 0x1400008C RID: 140
		// (add) Token: 0x060067FA RID: 26618 RVA: 0x00294B3C File Offset: 0x00292D3C
		// (remove) Token: 0x060067FB RID: 26619 RVA: 0x00294B74 File Offset: 0x00292D74
		public event XUiC_PopupMenuItem.Entry.MenuItemClickedDelegate ItemClicked;

		// Token: 0x1400008D RID: 141
		// (add) Token: 0x060067FC RID: 26620 RVA: 0x00294BAC File Offset: 0x00292DAC
		// (remove) Token: 0x060067FD RID: 26621 RVA: 0x00294BE4 File Offset: 0x00292DE4
		public event XUiC_PopupMenuItem.Entry.MenuItemValueChangedDelegate ValueChanged;

		// Token: 0x060067FE RID: 26622 RVA: 0x00294C19 File Offset: 0x00292E19
		public void HandleItemClicked()
		{
			XUiC_PopupMenuItem.Entry.MenuItemClickedDelegate itemClicked = this.ItemClicked;
			if (itemClicked == null)
			{
				return;
			}
			itemClicked(this);
		}

		// Token: 0x060067FF RID: 26623 RVA: 0x00294C2C File Offset: 0x00292E2C
		public void HandleValueChanged(double _newValue)
		{
			this.Value = _newValue;
			XUiC_PopupMenuItem.Entry.MenuItemValueChangedDelegate valueChanged = this.ValueChanged;
			if (valueChanged == null)
			{
				return;
			}
			valueChanged(this, this.Value);
		}

		// Token: 0x06006800 RID: 26624 RVA: 0x00294C4C File Offset: 0x00292E4C
		public Entry(string _text, string _iconName, bool _isEnabled = true, object _tag = null, XUiC_PopupMenuItem.Entry.MenuItemClickedDelegate _handler = null)
		{
			this.Text = _text;
			this.IconName = _iconName;
			this.IsEnabled = _isEnabled;
			this.Tag = _tag;
			this.EntryType = XUiC_PopupMenuItem.EEntryType.Button;
			if (_handler != null)
			{
				this.ItemClicked += _handler;
			}
		}

		// Token: 0x06006801 RID: 26625 RVA: 0x00294C84 File Offset: 0x00292E84
		public Entry(string _text, string _iconName, double _initialValue, bool _isEnabled = true, object _tag = null, XUiC_PopupMenuItem.Entry.MenuItemValueChangedDelegate _handler = null)
		{
			this.Text = _text;
			this.IconName = _iconName;
			this.IsEnabled = _isEnabled;
			this.Tag = _tag;
			this.EntryType = XUiC_PopupMenuItem.EEntryType.Slider;
			this.Value = _initialValue;
			if (_handler != null)
			{
				this.ValueChanged += _handler;
			}
		}

		// Token: 0x0400503F RID: 20543
		public readonly string Text;

		// Token: 0x04005040 RID: 20544
		public readonly string IconName;

		// Token: 0x04005041 RID: 20545
		public readonly bool IsEnabled;

		// Token: 0x04005042 RID: 20546
		public double Value;

		// Token: 0x04005044 RID: 20548
		public readonly XUiC_PopupMenuItem.EEntryType EntryType;

		// Token: 0x02000D69 RID: 3433
		// (Invoke) Token: 0x06006803 RID: 26627
		public delegate void MenuItemClickedDelegate(XUiC_PopupMenuItem.Entry _entry);

		// Token: 0x02000D6A RID: 3434
		// (Invoke) Token: 0x06006807 RID: 26631
		public delegate void MenuItemValueChangedDelegate(XUiC_PopupMenuItem.Entry _entry, double _newValue);
	}
}
