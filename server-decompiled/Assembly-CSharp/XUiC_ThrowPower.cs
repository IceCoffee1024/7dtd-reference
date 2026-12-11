using System;
using UnityEngine.Scripting;

// Token: 0x020010A5 RID: 4261
[Preserve]
public class XUiC_ThrowPower : XUiController
{
	// Token: 0x17000FE8 RID: 4072
	// (get) Token: 0x06008703 RID: 34563 RVA: 0x0033A36A File Offset: 0x0033856A
	// (set) Token: 0x06008704 RID: 34564 RVA: 0x0033A372 File Offset: 0x00338572
	public float CurrentPower
	{
		get
		{
			return this.currentPower;
		}
		set
		{
			if (value != this.currentPower)
			{
				this.currentPower = value;
				base.RefreshBindings();
			}
		}
	}

	// Token: 0x06008705 RID: 34565 RVA: 0x002B12F3 File Offset: 0x002AF4F3
	public override void OnOpen()
	{
		base.OnOpen();
		((XUiV_Window)this.viewComponent).ForceVisible(1f);
	}

	// Token: 0x06008706 RID: 34566 RVA: 0x0033A38A File Offset: 0x0033858A
	public override void OnClose()
	{
		base.OnClose();
		this.CurrentPower = 0f;
	}

	// Token: 0x06008707 RID: 34567 RVA: 0x0033A39D File Offset: 0x0033859D
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (_bindingName == "fill")
		{
			_value = this.currentPower.ToCultureInvariantString();
			return true;
		}
		return base.GetBindingValueInternal(ref _value, _bindingName);
	}

	// Token: 0x06008708 RID: 34568 RVA: 0x0033A3C4 File Offset: 0x003385C4
	public static void Status(LocalPlayerUI _playerUi, float _currentPower = -1f)
	{
		XUiC_ThrowPower windowByType = _playerUi.xui.GetWindowByType<XUiC_ThrowPower>();
		if (windowByType != null)
		{
			windowByType.CurrentPower = _currentPower;
			if (_currentPower >= 0f)
			{
				_playerUi.windowManager.Open(windowByType.windowGroup, false, true);
				return;
			}
			_playerUi.windowManager.Close(windowByType.windowGroup, false);
		}
	}

	// Token: 0x04006463 RID: 25699
	[PublicizedFrom(EAccessModifier.Private)]
	public float currentPower;
}
