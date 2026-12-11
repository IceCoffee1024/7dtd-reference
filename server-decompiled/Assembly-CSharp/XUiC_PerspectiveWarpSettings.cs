using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02001068 RID: 4200
[Preserve]
public class XUiC_PerspectiveWarpSettings : XUiC_SignWarpSettings
{
	// Token: 0x17000F9F RID: 3999
	// (get) Token: 0x060084F0 RID: 34032 RVA: 0x0032C8FF File Offset: 0x0032AAFF
	public override SignData.SignWarp CurrentWarp
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.currentWarp;
		}
	}

	// Token: 0x060084F1 RID: 34033 RVA: 0x0032C908 File Offset: 0x0032AB08
	public override void Init()
	{
		base.Init();
		this.cbxRotationX = (XUiC_ComboBoxFloat)base.GetChildById("cbxRotationX").GetChildById("value");
		this.cbxRotationX.OnValueChangedGeneric += delegate(XUiController _)
		{
			this.OnValueChangedGeneric("Changed Perspective Rotation X");
		};
		this.cbxRotationY = (XUiC_ComboBoxFloat)base.GetChildById("cbxRotationY").GetChildById("value");
		this.cbxRotationY.OnValueChangedGeneric += delegate(XUiController _)
		{
			this.OnValueChangedGeneric("Changed Perspective Rotation Y");
		};
		this.cbxRotationZ = (XUiC_ComboBoxFloat)base.GetChildById("cbxRotationZ").GetChildById("value");
		this.cbxRotationZ.OnValueChangedGeneric += delegate(XUiController _)
		{
			this.OnValueChangedGeneric("Changed Perspective Rotation Z");
		};
		this.cbxStrength = (XUiC_ComboBoxFloat)base.GetChildById("cbxStrength").GetChildById("value");
		this.cbxStrength.OnValueChangedGeneric += delegate(XUiController _)
		{
			this.OnValueChangedGeneric("Changed Perspective Strength");
		};
		SignData.PerspectiveWarp perspectiveWarp = new SignData.PerspectiveWarp();
		base.SetDefaultValue("cbxRotationX", perspectiveWarp.rotation.x);
		base.SetDefaultValue("cbxRotationY", perspectiveWarp.rotation.y);
		base.SetDefaultValue("cbxRotationZ", perspectiveWarp.rotation.z);
		base.SetDefaultValue("cbxStrength", perspectiveWarp.strength);
	}

	// Token: 0x060084F2 RID: 34034 RVA: 0x0032CA64 File Offset: 0x0032AC64
	public override void SetWarp(SignData.SignWarp warp)
	{
		this.currentWarp = warp as SignData.PerspectiveWarp;
		if (this.currentWarp == null)
		{
			this.cbxRotationX.Value = 0.0;
			this.cbxRotationY.Value = 0.0;
			this.cbxRotationZ.Value = 0.0;
			this.cbxStrength.Value = 0.0;
			return;
		}
		this.cbxRotationX.Value = (double)this.currentWarp.rotation.x;
		this.cbxRotationY.Value = (double)this.currentWarp.rotation.y;
		this.cbxRotationZ.Value = (double)this.currentWarp.rotation.z;
		this.cbxStrength.Value = (double)this.currentWarp.strength;
	}

	// Token: 0x060084F3 RID: 34035 RVA: 0x0032CB44 File Offset: 0x0032AD44
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnValueChangedGeneric(string _changeDescription)
	{
		if (this.currentWarp == null)
		{
			return;
		}
		Action<string, bool> onPreLayerSettingsChanged = this.OnPreLayerSettingsChanged;
		if (onPreLayerSettingsChanged != null)
		{
			onPreLayerSettingsChanged(_changeDescription, false);
		}
		this.currentWarp.rotation = new Vector3((float)this.cbxRotationX.Value, (float)this.cbxRotationY.Value, (float)this.cbxRotationZ.Value);
		this.currentWarp.strength = (float)this.cbxStrength.Value;
		Action onLayerSettingsChanged = this.OnLayerSettingsChanged;
		if (onLayerSettingsChanged == null)
		{
			return;
		}
		onLayerSettingsChanged();
	}

	// Token: 0x040062A9 RID: 25257
	[PublicizedFrom(EAccessModifier.Private)]
	public SignData.PerspectiveWarp currentWarp;

	// Token: 0x040062AA RID: 25258
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ComboBoxFloat cbxRotationX;

	// Token: 0x040062AB RID: 25259
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ComboBoxFloat cbxRotationY;

	// Token: 0x040062AC RID: 25260
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ComboBoxFloat cbxRotationZ;

	// Token: 0x040062AD RID: 25261
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ComboBoxFloat cbxStrength;
}
