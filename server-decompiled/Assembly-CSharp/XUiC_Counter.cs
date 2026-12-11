using System;
using UnityEngine.Scripting;

// Token: 0x02000F26 RID: 3878
[Preserve]
public class XUiC_Counter : XUiController
{
	// Token: 0x140000CF RID: 207
	// (add) Token: 0x06007901 RID: 30977 RVA: 0x002DE694 File Offset: 0x002DC894
	// (remove) Token: 0x06007902 RID: 30978 RVA: 0x002DE6CC File Offset: 0x002DC8CC
	public event XUiEvent_OnCountChanged OnCountChanged;

	// Token: 0x17000E47 RID: 3655
	// (get) Token: 0x06007903 RID: 30979 RVA: 0x002DE701 File Offset: 0x002DC901
	// (set) Token: 0x06007904 RID: 30980 RVA: 0x002DE709 File Offset: 0x002DC909
	public int Count
	{
		get
		{
			return this.count;
		}
		set
		{
			this.count = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x06007905 RID: 30981 RVA: 0x002DE71C File Offset: 0x002DC91C
	public override void Init()
	{
		base.Init();
		this.countUp = base.GetChildById("countUp");
		this.countDown = base.GetChildById("countDown");
		this.countMax = base.GetChildById("countMax");
		this.counter = base.GetChildById("text");
		this.countUp.OnPress += this.HandleCountUpOnPress;
		this.countDown.OnPress += this.HandleCountDownOnPress;
		this.countMax.OnPress += this.HandleMaxCountOnPress;
		this.countUp.OnHold += delegate(XUiController _sender, EHoldType _event, float _duration, float _timedEvent)
		{
			if (_event == EHoldType.HoldTimed)
			{
				this.HandleCountUpOnPress(_sender, -1);
			}
		};
		this.countDown.OnHold += delegate(XUiController _sender, EHoldType _event, float _duration, float _timedEvent)
		{
			if (_event == EHoldType.HoldTimed)
			{
				this.HandleCountDownOnPress(_sender, -1);
			}
		};
		this.textInputChangedDelegate = new XUiEvent_InputOnChangedEventHandler(this.TextInput_OnChangeHandler);
		this.textInput = base.GetChildByType<XUiC_TextInput>();
		this.textInput.OnChangeHandler += this.textInputChangedDelegate;
		this.textInput.OnInputSelectedHandler += this.TextInput_HandleInputDeselected;
	}

	// Token: 0x06007906 RID: 30982 RVA: 0x002DE830 File Offset: 0x002DCA30
	[PublicizedFrom(EAccessModifier.Protected)]
	public void HandleCountChangedEvent()
	{
		if (this.OnCountChanged != null)
		{
			OnCountChangedEventArgs e = new OnCountChangedEventArgs();
			e.Count = this.Count;
			this.OnCountChanged(this, e);
			base.RefreshBindings();
		}
	}

	// Token: 0x06007907 RID: 30983 RVA: 0x002DE86C File Offset: 0x002DCA6C
	[PublicizedFrom(EAccessModifier.Protected)]
	public void TextInput_OnChangeHandler(XUiController _sender, string _text, bool _changeFromCode)
	{
		int num = 0;
		if (int.TryParse(_text, out num))
		{
			this.Count = num;
			if (this.Count > this.MaxCount)
			{
				this.Count = this.MaxCount;
				((XUiC_TextInput)_sender).Text = this.Count.ToString();
			}
			else if (this.Count <= 0)
			{
				this.Count = this.Step;
				((XUiC_TextInput)_sender).Text = this.Count.ToString();
			}
			this.HandleCountChangedEvent();
			return;
		}
		this.Count = this.Step;
		this.HandleCountChangedEvent();
	}

	// Token: 0x06007908 RID: 30984 RVA: 0x002DE908 File Offset: 0x002DCB08
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void HandleMaxCountOnPress(XUiController _sender, int _mouseButton)
	{
		this.Count = this.MaxCount;
		this.HandleCountChangedEvent();
	}

	// Token: 0x06007909 RID: 30985 RVA: 0x002DE91C File Offset: 0x002DCB1C
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.IsDirty)
		{
			this.textInput.OnChangeHandler -= this.textInputChangedDelegate;
			((XUiV_Label)this.counter.ViewComponent).Text = (this.textInput.Text = ((this.textInput.Text == "") ? "" : ((this.Count > 0) ? this.Count.ToString() : "-")));
			this.textInput.OnChangeHandler += this.textInputChangedDelegate;
			this.IsDirty = false;
			base.RefreshBindings();
		}
	}

	// Token: 0x0600790A RID: 30986 RVA: 0x002DE9C9 File Offset: 0x002DCBC9
	[PublicizedFrom(EAccessModifier.Protected)]
	public void HandleCountDownOnPress(XUiController _sender, int _mouseButton)
	{
		if (this.Count > 1)
		{
			this.Count -= this.Step;
			this.HandleStepClamping();
		}
		this.HandleCountChangedEvent();
		this.ForceTextRefresh();
	}

	// Token: 0x0600790B RID: 30987 RVA: 0x002DE9F9 File Offset: 0x002DCBF9
	[PublicizedFrom(EAccessModifier.Protected)]
	public void HandleCountUpOnPress(XUiController _sender, int _mouseButton)
	{
		if (this.Count < this.MaxCount)
		{
			this.Count += this.Step;
			this.HandleStepClamping();
			this.HandleCountChangedEvent();
			this.ForceTextRefresh();
		}
	}

	// Token: 0x0600790C RID: 30988 RVA: 0x002DEA2E File Offset: 0x002DCC2E
	public void SetToMaxCount()
	{
		this.Count = this.MaxCount;
		this.HandleStepClamping();
		this.HandleCountChangedEvent();
		this.ForceTextRefresh();
	}

	// Token: 0x0600790D RID: 30989 RVA: 0x002DEA4E File Offset: 0x002DCC4E
	public void SetCount(int count)
	{
		if (this.Count != count)
		{
			this.Count = count;
			this.HandleCountChangedEvent();
		}
	}

	// Token: 0x0600790E RID: 30990 RVA: 0x002DEA68 File Offset: 0x002DCC68
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleStepClamping()
	{
		if (this.Step > 1)
		{
			int num = this.Count % this.Step;
			if (num != 0)
			{
				this.Count -= num;
			}
		}
	}

	// Token: 0x0600790F RID: 30991 RVA: 0x002DEAA0 File Offset: 0x002DCCA0
	public void ForceTextRefresh()
	{
		((XUiV_Label)this.counter.ViewComponent).Text = (this.textInput.Text = this.count.ToString());
	}

	// Token: 0x06007910 RID: 30992 RVA: 0x002DEADB File Offset: 0x002DCCDB
	[PublicizedFrom(EAccessModifier.Protected)]
	public void TextInput_HandleInputDeselected(XUiController _sender, bool _selected)
	{
		if (!_selected)
		{
			this.ForceTextRefresh();
		}
	}

	// Token: 0x040059AC RID: 22956
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiController countUp;

	// Token: 0x040059AD RID: 22957
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiController countDown;

	// Token: 0x040059AE RID: 22958
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiController countMax;

	// Token: 0x040059AF RID: 22959
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiController counter;

	// Token: 0x040059B0 RID: 22960
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_TextInput textInput;

	// Token: 0x040059B1 RID: 22961
	[PublicizedFrom(EAccessModifier.Private)]
	public int count = 1;

	// Token: 0x040059B2 RID: 22962
	public int MaxCount = 1;

	// Token: 0x040059B3 RID: 22963
	public int Step = 1;

	// Token: 0x040059B4 RID: 22964
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiEvent_InputOnChangedEventHandler textInputChangedDelegate;
}
