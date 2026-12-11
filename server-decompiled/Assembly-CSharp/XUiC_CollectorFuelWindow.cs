using System;
using UnityEngine.Scripting;

// Token: 0x02000F14 RID: 3860
[Preserve]
public class XUiC_CollectorFuelWindow : XUiController
{
	// Token: 0x0600786C RID: 30828 RVA: 0x002DA523 File Offset: 0x002D8723
	public override void Init()
	{
		base.Init();
		this.fuelGrid = base.GetChildByType<XUiC_CollectorFuelGrid>();
		if (this.fuelGrid != null)
		{
			this.fuelGrid.Owner = this;
		}
	}

	// Token: 0x0600786D RID: 30829 RVA: 0x002DA54B File Offset: 0x002D874B
	public override void OnOpen()
	{
		base.OnOpen();
		base.RefreshBindings();
	}

	// Token: 0x0600786E RID: 30830 RVA: 0x002DA559 File Offset: 0x002D8759
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.IsDirty)
		{
			this.IsDirty = false;
			base.RefreshBindings();
			this.xui.RecenterWindowGroup(this.windowGroup, false);
		}
	}

	// Token: 0x0600786F RID: 30831 RVA: 0x002DA58C File Offset: 0x002D878C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (_bindingName == "fuel_row_count")
		{
			_value = ((this.fuelGrid == null) ? "0" : this.fuelGrid.GetHeight().ToString());
			return true;
		}
		return base.GetBindingValueInternal(ref _value, _bindingName);
	}

	// Token: 0x0400594E RID: 22862
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_CollectorFuelGrid fuelGrid;
}
