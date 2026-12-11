using System;
using UnityEngine.Scripting;

// Token: 0x0200105B RID: 4187
[Preserve]
public abstract class XUiC_SignLayerSettings : XUiController
{
	// Token: 0x0600847F RID: 33919
	public abstract void SetLayer(SignData.SignLayer layer);

	// Token: 0x06008480 RID: 33920 RVA: 0x00329CC4 File Offset: 0x00327EC4
	[PublicizedFrom(EAccessModifier.Protected)]
	public void SetDefaultValue(string id, object value)
	{
		XUiC_SignEditorControl xuiC_SignEditorControl = base.GetChildById(id) as XUiC_SignEditorControl;
		if (xuiC_SignEditorControl != null)
		{
			xuiC_SignEditorControl.defaultValue = value;
		}
	}

	// Token: 0x06008481 RID: 33921 RVA: 0x00089A49 File Offset: 0x00087C49
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_SignLayerSettings()
	{
	}

	// Token: 0x04006256 RID: 25174
	public Action<string, bool> OnPreLayerSettingsChanged;

	// Token: 0x04006257 RID: 25175
	public Action OnLayerSettingsChanged;
}
