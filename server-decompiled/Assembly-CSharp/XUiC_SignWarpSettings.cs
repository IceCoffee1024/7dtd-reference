using System;
using UnityEngine.Scripting;

// Token: 0x02001063 RID: 4195
[Preserve]
public abstract class XUiC_SignWarpSettings : XUiC_SignLayerSettings
{
	// Token: 0x17000F9A RID: 3994
	// (get) Token: 0x060084C7 RID: 33991
	public abstract SignData.SignWarp CurrentWarp
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get;
	}

	// Token: 0x060084C8 RID: 33992 RVA: 0x0032BC9E File Offset: 0x00329E9E
	public override void Init()
	{
		base.Init();
		this.btnRemove = (XUiC_SimpleButton)base.GetChildById("btnRemove");
		this.btnRemove.OnPressed += this.BtnRemove_OnPressed;
	}

	// Token: 0x060084C9 RID: 33993 RVA: 0x0032BCD4 File Offset: 0x00329ED4
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnRemove_OnPressed(XUiController _sender, int _mouseButton)
	{
		if (this.currentLayer == null)
		{
			Log.Error("Failed to remove warp. Layer reference is null.");
			return;
		}
		if (this.CurrentWarp == null)
		{
			Log.Error("Failed to remove warp. Warp reference is null.");
			return;
		}
		string name = this.CurrentWarp.GetType().Name;
		if (!this.currentLayer.warps.Contains(this.CurrentWarp))
		{
			Log.Error("Failed to remove " + name + ". Layer warp list does not contain referenced warp.");
			return;
		}
		Action<string, bool> onPreLayerSettingsChanged = this.OnPreLayerSettingsChanged;
		if (onPreLayerSettingsChanged != null)
		{
			onPreLayerSettingsChanged("Remove " + name, true);
		}
		this.currentLayer.warps.Remove(this.CurrentWarp);
		Action onLayerSettingsChanged = this.OnLayerSettingsChanged;
		if (onLayerSettingsChanged != null)
		{
			onLayerSettingsChanged();
		}
		Action onWarpRemoved = this.OnWarpRemoved;
		if (onWarpRemoved == null)
		{
			return;
		}
		onWarpRemoved();
	}

	// Token: 0x060084CA RID: 33994
	public abstract void SetWarp(SignData.SignWarp warp);

	// Token: 0x060084CB RID: 33995 RVA: 0x0032BD9B File Offset: 0x00329F9B
	public override void SetLayer(SignData.SignLayer layer)
	{
		this.currentLayer = layer;
	}

	// Token: 0x060084CC RID: 33996 RVA: 0x0032A35C File Offset: 0x0032855C
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_SignWarpSettings()
	{
	}

	// Token: 0x04006293 RID: 25235
	public Action OnWarpRemoved;

	// Token: 0x04006294 RID: 25236
	[PublicizedFrom(EAccessModifier.Protected)]
	public SignData.SignLayer currentLayer;

	// Token: 0x04006295 RID: 25237
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_SimpleButton btnRemove;
}
