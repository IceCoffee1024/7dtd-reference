using System;
using Twitch;
using UnityEngine.Scripting;

// Token: 0x02000F3A RID: 3898
[Preserve]
public class XUiC_DeathBar : XUiController
{
	// Token: 0x17000E56 RID: 3670
	// (get) Token: 0x060079A8 RID: 31144 RVA: 0x002E204A File Offset: 0x002E024A
	// (set) Token: 0x060079A9 RID: 31145 RVA: 0x002E2052 File Offset: 0x002E0252
	public EntityAlive Target { get; set; }

	// Token: 0x060079AA RID: 31146 RVA: 0x002E205B File Offset: 0x002E025B
	public override void Init()
	{
		base.Init();
		this.IsDirty = true;
		this.viewComponent.IsVisible = false;
	}

	// Token: 0x060079AB RID: 31147 RVA: 0x002E2078 File Offset: 0x002E0278
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.LocalPlayer == null && this.xui != null && this.xui.playerUI != null && this.xui.playerUI.entityPlayer != null)
		{
			this.LocalPlayer = this.xui.playerUI.entityPlayer;
		}
		if (this.LocalPlayer == null)
		{
			return;
		}
		if (this.LocalPlayer.IsAlive())
		{
			this.viewComponent.IsVisible = false;
			return;
		}
		if (this.deathText != TwitchManager.DeathText)
		{
			this.deathText = TwitchManager.DeathText;
			base.RefreshBindings();
		}
	}

	// Token: 0x060079AC RID: 31148 RVA: 0x002E2138 File Offset: 0x002E0338
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (!(_bindingName == "death_text"))
		{
			if (!(_bindingName == "visible"))
			{
				return base.GetBindingValueInternal(ref _value, _bindingName);
			}
			if (this.LocalPlayer == null)
			{
				_value = "false";
				return true;
			}
			if (this.LocalPlayer.IsAlive())
			{
				_value = "false";
				return true;
			}
			if (TwitchManager.DeathText == "")
			{
				_value = "false";
				return true;
			}
			_value = "true";
			return true;
		}
		else
		{
			if (this.LocalPlayer == null)
			{
				_value = "";
				return true;
			}
			_value = this.deathText;
			return true;
		}
	}

	// Token: 0x04005A34 RID: 23092
	[PublicizedFrom(EAccessModifier.Private)]
	public string deathText = "";

	// Token: 0x04005A35 RID: 23093
	[PublicizedFrom(EAccessModifier.Private)]
	public EntityPlayerLocal LocalPlayer;
}
