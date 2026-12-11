using System;
using UnityEngine.Scripting;

// Token: 0x02000F6C RID: 3948
[Preserve]
public class XUiC_InteractionPrompt : XUiController
{
	// Token: 0x17000E82 RID: 3714
	// (get) Token: 0x06007B6B RID: 31595 RVA: 0x002EC685 File Offset: 0x002EA885
	// (set) Token: 0x06007B6C RID: 31596 RVA: 0x002EC68D File Offset: 0x002EA88D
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
				this.text = value;
				this.IsDirty = true;
			}
		}
	}

	// Token: 0x06007B6D RID: 31597 RVA: 0x002EC6AB File Offset: 0x002EA8AB
	public override void Init()
	{
		base.Init();
		XUiC_InteractionPrompt.ID = base.WindowGroup.Id;
	}

	// Token: 0x06007B6E RID: 31598 RVA: 0x0008AD05 File Offset: 0x00088F05
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.IsDirty)
		{
			base.RefreshBindings();
			this.IsDirty = false;
		}
	}

	// Token: 0x06007B6F RID: 31599 RVA: 0x002EC6C3 File Offset: 0x002EA8C3
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (_bindingName == "text")
		{
			_value = this.text;
			return true;
		}
		return base.GetBindingValueInternal(ref _value, _bindingName);
	}

	// Token: 0x06007B70 RID: 31600 RVA: 0x002EC6E4 File Offset: 0x002EA8E4
	public static void SetText(LocalPlayerUI _playerUi, string _text)
	{
		if (_playerUi != null && _playerUi.xui != null)
		{
			XUiController xuiController = _playerUi.xui.FindWindowGroupByName(XUiC_InteractionPrompt.ID);
			XUiC_InteractionPrompt xuiC_InteractionPrompt = ((xuiController != null) ? xuiController.GetChildByType<XUiC_InteractionPrompt>() : null);
			if (xuiC_InteractionPrompt == null)
			{
				return;
			}
			xuiC_InteractionPrompt.Text = _text;
			if (string.IsNullOrEmpty(_text))
			{
				_playerUi.windowManager.Close(XUiC_InteractionPrompt.ID);
				return;
			}
			_playerUi.windowManager.Open(XUiC_InteractionPrompt.ID, false);
		}
	}

	// Token: 0x04005B92 RID: 23442
	public static string ID = "";

	// Token: 0x04005B93 RID: 23443
	[PublicizedFrom(EAccessModifier.Private)]
	public string text;
}
