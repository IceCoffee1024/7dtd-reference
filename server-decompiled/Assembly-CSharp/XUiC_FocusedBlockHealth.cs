using System;
using UnityEngine.Scripting;

// Token: 0x02000F55 RID: 3925
[Preserve]
public class XUiC_FocusedBlockHealth : XUiController
{
	// Token: 0x17000E74 RID: 3700
	// (get) Token: 0x06007AAA RID: 31402 RVA: 0x002E7B0E File Offset: 0x002E5D0E
	// (set) Token: 0x06007AAB RID: 31403 RVA: 0x002E7B16 File Offset: 0x002E5D16
	public string Text
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.text;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (value != this.text)
			{
				this.text = value ?? "";
				this.IsDirty = true;
			}
		}
	}

	// Token: 0x17000E75 RID: 3701
	// (get) Token: 0x06007AAC RID: 31404 RVA: 0x002E7B3D File Offset: 0x002E5D3D
	// (set) Token: 0x06007AAD RID: 31405 RVA: 0x002E7B45 File Offset: 0x002E5D45
	public float Fill
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.fill;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (value != this.fill)
			{
				this.fill = value;
				this.IsDirty = true;
			}
		}
	}

	// Token: 0x06007AAE RID: 31406 RVA: 0x002E7B5E File Offset: 0x002E5D5E
	public override void Init()
	{
		base.Init();
		XUiC_FocusedBlockHealth.ID = base.WindowGroup.Id;
	}

	// Token: 0x06007AAF RID: 31407 RVA: 0x0008AD05 File Offset: 0x00088F05
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.IsDirty)
		{
			base.RefreshBindings();
			this.IsDirty = false;
		}
	}

	// Token: 0x06007AB0 RID: 31408 RVA: 0x002E7B76 File Offset: 0x002E5D76
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (_bindingName == "text")
		{
			_value = this.text;
			return true;
		}
		if (!(_bindingName == "fill"))
		{
			return base.GetBindingValueInternal(ref _value, _bindingName);
		}
		_value = this.fill.ToCultureInvariantString();
		return true;
	}

	// Token: 0x06007AB1 RID: 31409 RVA: 0x002E7BB8 File Offset: 0x002E5DB8
	public static void SetData(LocalPlayerUI _playerUi, string _text, float _fill)
	{
		if (_playerUi != null && _playerUi.xui != null)
		{
			XUiController xuiController = _playerUi.xui.FindWindowGroupByName(XUiC_FocusedBlockHealth.ID);
			XUiC_FocusedBlockHealth xuiC_FocusedBlockHealth = ((xuiController != null) ? xuiController.GetChildByType<XUiC_FocusedBlockHealth>() : null);
			if (xuiC_FocusedBlockHealth == null)
			{
				return;
			}
			xuiC_FocusedBlockHealth.Text = _text;
			xuiC_FocusedBlockHealth.Fill = _fill;
			if (_text == null)
			{
				_playerUi.windowManager.Close(XUiC_FocusedBlockHealth.ID);
				return;
			}
			_playerUi.windowManager.Open(XUiC_FocusedBlockHealth.ID, false);
		}
	}

	// Token: 0x06007AB2 RID: 31410 RVA: 0x002E7C30 File Offset: 0x002E5E30
	public static bool IsWindowOpen(LocalPlayerUI _playerUi)
	{
		return _playerUi.windowManager.IsWindowOpen(XUiC_FocusedBlockHealth.ID);
	}

	// Token: 0x04005AF4 RID: 23284
	public static string ID = "";

	// Token: 0x04005AF5 RID: 23285
	[PublicizedFrom(EAccessModifier.Private)]
	public string text = "";

	// Token: 0x04005AF6 RID: 23286
	[PublicizedFrom(EAccessModifier.Private)]
	public float fill;
}
