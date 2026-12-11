using System;

// Token: 0x02000EAF RID: 3759
public class XUiC_SelectableEntry : XUiController
{
	// Token: 0x17000DB0 RID: 3504
	// (get) Token: 0x06007463 RID: 29795 RVA: 0x002C52B3 File Offset: 0x002C34B3
	// (set) Token: 0x06007464 RID: 29796 RVA: 0x002C52BC File Offset: 0x002C34BC
	public bool IsSelected
	{
		get
		{
			return this.isSelected;
		}
		set
		{
			if (value)
			{
				if (this.xui.CurrentSelectedEntry != null)
				{
					this.xui.CurrentSelectedEntry.SelectedChanged(false);
					this.xui.CurrentSelectedEntry.isSelected = false;
				}
			}
			else if (this.xui.CurrentSelectedEntry == this)
			{
				this.xui.CurrentSelectedEntry.SelectedChanged(false);
				this.xui.CurrentSelectedEntry.isSelected = false;
				this.xui.CurrentSelectedEntry = null;
			}
			this.isSelected = value;
			if (this.isSelected)
			{
				this.xui.CurrentSelectedEntry = this;
			}
			this.SelectedChanged(this.isSelected);
		}
	}

	// Token: 0x06007465 RID: 29797 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void SelectedChanged(bool _isSelected)
	{
	}

	// Token: 0x040056E9 RID: 22249
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isSelected;
}
