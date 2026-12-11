using System;
using InControl;
using UnityEngine.Scripting;

// Token: 0x02000352 RID: 850
[UnityEngine.Scripting.Preserve]
public class XUiC_DiscordMainMenuButton : XUiController
{
	// Token: 0x06001888 RID: 6280 RVA: 0x0008B6DC File Offset: 0x000898DC
	public override void Init()
	{
		base.Init();
		XUiController childById = base.GetChildById("button");
		XUiV_Button xuiV_Button = ((childById != null) ? childById.ViewComponent : null) as XUiV_Button;
		if (xuiV_Button != null)
		{
			xuiV_Button.Controller.OnPress += delegate(XUiController _, int _)
			{
				this.toggleWindow();
			};
		}
	}

	// Token: 0x06001889 RID: 6281 RVA: 0x0008B728 File Offset: 0x00089928
	public override void OnOpen()
	{
		base.OnOpen();
		DiscordManager.Instance.StatusChanged += this.discordStatusChanged;
		DiscordManager.Instance.PendingActionsUpdate += this.discordPendingActionsUpdate;
		this.discordPendingActionsUpdate(DiscordManager.Instance.GetPendingActionsCount());
	}

	// Token: 0x0600188A RID: 6282 RVA: 0x0008B777 File Offset: 0x00089977
	public override void OnClose()
	{
		this.clearEvents();
		base.OnClose();
	}

	// Token: 0x0600188B RID: 6283 RVA: 0x0008B785 File Offset: 0x00089985
	public override void Cleanup()
	{
		this.clearEvents();
		base.Cleanup();
	}

	// Token: 0x0600188C RID: 6284 RVA: 0x0008B794 File Offset: 0x00089994
	public override void Update(float _dt)
	{
		base.Update(_dt);
		XUi xui = this.xui;
		bool? flag;
		if (xui == null)
		{
			flag = null;
		}
		else
		{
			LocalPlayerUI playerUI = xui.playerUI;
			if (playerUI == null)
			{
				flag = null;
			}
			else
			{
				PlayerActionsLocal playerInput = playerUI.playerInput;
				if (playerInput == null)
				{
					flag = null;
				}
				else
				{
					PlayerActionsGUI guiactions = playerInput.GUIActions;
					if (guiactions == null)
					{
						flag = null;
					}
					else
					{
						PlayerAction inspect = guiactions.Inspect;
						flag = ((inspect != null) ? new bool?(inspect.WasReleased) : null);
					}
				}
			}
		}
		bool? flag2 = flag;
		if (flag2.GetValueOrDefault() && XUiUtils.HotkeysAllowedFor(this.viewComponent, true))
		{
			this.toggleWindow();
		}
	}

	// Token: 0x0600188D RID: 6285 RVA: 0x0008B835 File Offset: 0x00089A35
	[PublicizedFrom(EAccessModifier.Private)]
	public void toggleWindow()
	{
		if (!DiscordManager.Instance.IsReady)
		{
			return;
		}
		XUiC_DiscordMainMenuFriends.ToggleWindow(this.xui);
		base.RefreshBindings();
	}

	// Token: 0x0600188E RID: 6286 RVA: 0x0008B855 File Offset: 0x00089A55
	[PublicizedFrom(EAccessModifier.Private)]
	public void clearEvents()
	{
		DiscordManager.Instance.StatusChanged -= this.discordStatusChanged;
		DiscordManager.Instance.PendingActionsUpdate -= this.discordPendingActionsUpdate;
	}

	// Token: 0x0600188F RID: 6287 RVA: 0x0008B883 File Offset: 0x00089A83
	[PublicizedFrom(EAccessModifier.Private)]
	public void discordStatusChanged(DiscordManager.EDiscordStatus _status)
	{
		base.RefreshBindings();
	}

	// Token: 0x06001890 RID: 6288 RVA: 0x0008B88B File Offset: 0x00089A8B
	[PublicizedFrom(EAccessModifier.Private)]
	public void discordPendingActionsUpdate(int _pendingActionsCount)
	{
		this.pendingActions = _pendingActionsCount;
		base.RefreshBindings();
	}

	// Token: 0x06001891 RID: 6289 RVA: 0x0008B89C File Offset: 0x00089A9C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (_bindingName == "discord_ready")
		{
			_value = DiscordManager.Instance.IsReady.ToString();
			return true;
		}
		if (_bindingName == "discord_open")
		{
			_value = XUiC_DiscordMainMenuFriends.IsOpen(this.xui).ToString();
			return true;
		}
		if (_bindingName == "pending_actions")
		{
			_value = this.pendingActions.ToString();
			return true;
		}
		if (!(_bindingName == "discord_name"))
		{
			return base.GetBindingValueInternal(ref _value, _bindingName);
		}
		DiscordManager.DiscordUser localUser = DiscordManager.Instance.LocalUser;
		_value = ((localUser != null) ? localUser.DiscordDisplayName : null) ?? "";
		return true;
	}

	// Token: 0x04000FC4 RID: 4036
	[PublicizedFrom(EAccessModifier.Private)]
	public int pendingActions;
}
