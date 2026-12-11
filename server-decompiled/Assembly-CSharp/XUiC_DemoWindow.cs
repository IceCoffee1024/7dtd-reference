using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000F3B RID: 3899
[Preserve]
public class XUiC_DemoWindow : XUiController
{
	// Token: 0x060079AE RID: 31150 RVA: 0x002E21ED File Offset: 0x002E03ED
	public override void Init()
	{
		base.Init();
		XUiC_DemoWindow.ID = base.WindowGroup.Id;
	}

	// Token: 0x060079AF RID: 31151 RVA: 0x002A3853 File Offset: 0x002A1A53
	public override void OnOpen()
	{
		base.OnOpen();
		GameManager.Instance.Pause(true);
	}

	// Token: 0x060079B0 RID: 31152 RVA: 0x002A3866 File Offset: 0x002A1A66
	public override void OnClose()
	{
		base.OnClose();
		GameManager.Instance.Pause(false);
	}

	// Token: 0x060079B1 RID: 31153 RVA: 0x002D8A63 File Offset: 0x002D6C63
	public override void Update(float _dt)
	{
		base.Update(_dt);
	}

	// Token: 0x060079B2 RID: 31154 RVA: 0x002E2208 File Offset: 0x002E0408
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		if (bindingName == "is_xbox")
		{
			value = (DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX).IsCurrent().ToString();
			return true;
		}
		if (!(bindingName == "is_ps5"))
		{
			return base.GetBindingValueInternal(ref value, bindingName);
		}
		value = (DeviceFlag.PS5.IsCurrent() || (DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX).IsCurrent()).ToString();
		return true;
	}

	// Token: 0x04005A36 RID: 23094
	public static string ID = "";
}
