using System;
using UnityEngine.Scripting;

// Token: 0x02000E9B RID: 3739
[Preserve]
public class XUiC_ComboBoxBool : XUiC_ComboBox<bool>
{
	// Token: 0x17000D67 RID: 3431
	// (get) Token: 0x0600733F RID: 29503 RVA: 0x002C2647 File Offset: 0x002C0847
	// (set) Token: 0x06007340 RID: 29504 RVA: 0x002C264F File Offset: 0x002C084F
	[XuiXmlAttribute("localization_prefix", false)]
	public string LocalizationPrefix { get; set; }

	// Token: 0x17000D68 RID: 3432
	// (get) Token: 0x06007341 RID: 29505 RVA: 0x002C2658 File Offset: 0x002C0858
	// (set) Token: 0x06007342 RID: 29506 RVA: 0x002C2660 File Offset: 0x002C0860
	public override bool Value
	{
		get
		{
			return this.currentValue;
		}
		set
		{
			if (this.currentValue != value)
			{
				this.currentValue = value;
				this.IsDirty = true;
				this.UpdateLabel();
			}
		}
	}

	// Token: 0x17000D69 RID: 3433
	// (get) Token: 0x06007343 RID: 29507 RVA: 0x002C267F File Offset: 0x002C087F
	// (set) Token: 0x06007344 RID: 29508 RVA: 0x002C268E File Offset: 0x002C088E
	public override double RelativeValue
	{
		get
		{
			return (double)(this.Value ? 1 : 0);
		}
		set
		{
			if (!this.UsesIndexMarkers)
			{
				return;
			}
			this.Value = value >= 0.5;
		}
	}

	// Token: 0x17000D6A RID: 3434
	// (get) Token: 0x06007345 RID: 29509 RVA: 0x002C26AE File Offset: 0x002C08AE
	// (set) Token: 0x06007346 RID: 29510 RVA: 0x002C26BD File Offset: 0x002C08BD
	public override long ValueGeneric
	{
		get
		{
			return this.Value ? 1L : 0L;
		}
		set
		{
			this.Value = value != 0L;
		}
	}

	// Token: 0x17000D6B RID: 3435
	// (get) Token: 0x06007347 RID: 29511 RVA: 0x002C26CA File Offset: 0x002C08CA
	// (set) Token: 0x06007348 RID: 29512 RVA: 0x000027FC File Offset: 0x000009FC
	public override long ValueMinGeneric
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	// Token: 0x17000D6C RID: 3436
	// (get) Token: 0x06007349 RID: 29513 RVA: 0x00038E1F File Offset: 0x0003701F
	// (set) Token: 0x0600734A RID: 29514 RVA: 0x000027FC File Offset: 0x000009FC
	public override long ValueMaxGeneric
	{
		get
		{
			return 1L;
		}
		set
		{
		}
	}

	// Token: 0x17000D6D RID: 3437
	// (get) Token: 0x0600734B RID: 29515 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override int IndexElementCount
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return 2;
		}
	}

	// Token: 0x17000D6E RID: 3438
	// (get) Token: 0x0600734C RID: 29516 RVA: 0x002C26CE File Offset: 0x002C08CE
	public override int IndexMarkerIndex
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			if (!this.currentValue)
			{
				return 0;
			}
			return 1;
		}
	}

	// Token: 0x0600734D RID: 29517 RVA: 0x002C26DC File Offset: 0x002C08DC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateLabel()
	{
		if (this.CustomValueFormatter != null)
		{
			base.ValueText = this.CustomValueFormatter(this.currentValue);
			return;
		}
		base.ValueText = ((!string.IsNullOrEmpty(this.LocalizationPrefix)) ? Localization.Get(this.LocalizationPrefix + (this.currentValue ? "On" : "Off"), false, null) : (this.currentValue ? "Yes" : "No"));
	}

	// Token: 0x0600734E RID: 29518 RVA: 0x002C2758 File Offset: 0x002C0958
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isDifferentValue(bool _oldVal, bool _currentValue)
	{
		return _oldVal != _currentValue;
	}

	// Token: 0x0600734F RID: 29519 RVA: 0x002C2761 File Offset: 0x002C0961
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void BackPressed()
	{
		this.currentValue = !this.currentValue;
	}

	// Token: 0x06007350 RID: 29520 RVA: 0x002C2761 File Offset: 0x002C0961
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void ForwardPressed()
	{
		this.currentValue = !this.currentValue;
	}

	// Token: 0x06007351 RID: 29521 RVA: 0x00010C96 File Offset: 0x0000EE96
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isMax()
	{
		return false;
	}

	// Token: 0x06007352 RID: 29522 RVA: 0x00010C96 File Offset: 0x0000EE96
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isMin()
	{
		return false;
	}

	// Token: 0x06007353 RID: 29523 RVA: 0x00010C96 File Offset: 0x0000EE96
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isEmpty()
	{
		return false;
	}

	// Token: 0x06007354 RID: 29524 RVA: 0x002C1543 File Offset: 0x002BF743
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void incrementalChangeValue(double _value)
	{
		this.TryPageUp();
	}
}
