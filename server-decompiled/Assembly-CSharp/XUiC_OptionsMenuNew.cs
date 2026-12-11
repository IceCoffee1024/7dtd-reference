using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000DCC RID: 3532
[Preserve]
public class XUiC_OptionsMenuNew : XUiController
{
	// Token: 0x17000BC2 RID: 3010
	// (get) Token: 0x06006B67 RID: 27495 RVA: 0x002A37CC File Offset: 0x002A19CC
	[XuiXmlBinding("video_options_simplified")]
	public bool VideoOptionsSimplified
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			OptionsVideoWindowMode optionsVideoWindow = UIOptions.OptionsVideoWindow;
			if (optionsVideoWindow == OptionsVideoWindowMode.Simplified)
			{
				return true;
			}
			if (optionsVideoWindow != OptionsVideoWindowMode.Detailed)
			{
				Log.Error(string.Format("Unknown video options menu {0}", UIOptions.OptionsVideoWindow));
				return false;
			}
			return false;
		}
	}

	// Token: 0x17000BC3 RID: 3011
	// (get) Token: 0x06006B68 RID: 27496 RVA: 0x002A3806 File Offset: 0x002A1A06
	[XuiXmlBinding("has_block_list")]
	public bool HasBlockList
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return BlockedPlayerList.Instance != null;
		}
	}

	// Token: 0x06006B69 RID: 27497 RVA: 0x002A3810 File Offset: 0x002A1A10
	public override void Init()
	{
		base.Init();
		XUiC_OptionsMenuNew.ParentSelector = base.GetParentByType<XUiC_WindowSelector>();
		UIOptions.OnOptionsVideoWindowChanged += this.OnVideoOptionsWindowChanged;
	}

	// Token: 0x06006B6A RID: 27498 RVA: 0x002A3834 File Offset: 0x002A1A34
	public override void Cleanup()
	{
		base.Cleanup();
		XUiC_OptionsMenuNew.ParentSelector = null;
		UIOptions.OnOptionsVideoWindowChanged -= this.OnVideoOptionsWindowChanged;
	}

	// Token: 0x06006B6B RID: 27499 RVA: 0x0008ACDD File Offset: 0x00088EDD
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnVideoOptionsWindowChanged(OptionsVideoWindowMode _mode)
	{
		this.IsDirty = true;
	}

	// Token: 0x06006B6C RID: 27500 RVA: 0x0008AD05 File Offset: 0x00088F05
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.IsDirty)
		{
			base.RefreshBindings();
			this.IsDirty = false;
		}
	}

	// Token: 0x06006B6D RID: 27501 RVA: 0x002A3853 File Offset: 0x002A1A53
	public override void OnOpen()
	{
		base.OnOpen();
		GameManager.Instance.Pause(true);
	}

	// Token: 0x06006B6E RID: 27502 RVA: 0x002A3866 File Offset: 0x002A1A66
	public override void OnClose()
	{
		base.OnClose();
		GameManager.Instance.Pause(false);
	}

	// Token: 0x0400520A RID: 21002
	public static XUiC_WindowSelector ParentSelector;
}
