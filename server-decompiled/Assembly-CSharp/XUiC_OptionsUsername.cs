using System;
using UnityEngine.Scripting;

// Token: 0x02000DD2 RID: 3538
[Preserve]
public class XUiC_OptionsUsername : XUiC_OptionsDialogBase
{
	// Token: 0x06006BB3 RID: 27571 RVA: 0x002A62BB File Offset: 0x002A44BB
	public override void Init()
	{
		base.Init();
		XUiC_OptionsUsername.ID = base.WindowGroup.Id;
	}

	// Token: 0x06006BB4 RID: 27572 RVA: 0x002A62D3 File Offset: 0x002A44D3
	[XuiBindEvent("OnSubmitHandler", "txtUsername")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void TxtUsername_OnSubmitHandler(XUiController _sender, string _text)
	{
		base.Event_ApplyOnPress(_sender, -1);
	}

	// Token: 0x06006BB5 RID: 27573 RVA: 0x002A62DD File Offset: 0x002A44DD
	[XuiBindEvent("OnChangeHandler", "txtUsername")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void TxtUsername_OnChangeHandler(XUiController _sender, string _text, bool _changeFromCode)
	{
		if (_changeFromCode)
		{
			return;
		}
		base.SetChanged();
	}

	// Token: 0x06006BB6 RID: 27574 RVA: 0x002A62E9 File Offset: 0x002A44E9
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void doSaveChangesInternal()
	{
		base.doSaveChangesInternal();
		GamePrefs.Set(EnumGamePrefs.PlayerName, this.txtUsername.Text);
	}

	// Token: 0x06006BB7 RID: 27575 RVA: 0x002A6303 File Offset: 0x002A4503
	public override void OnOpen()
	{
		base.OnOpen();
		this.txtUsername.Text = GamePrefs.GetString(EnumGamePrefs.PlayerName);
	}

	// Token: 0x17000BE3 RID: 3043
	// (get) Token: 0x06006BB8 RID: 27576 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool SupportsDefaults
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return false;
		}
	}

	// Token: 0x04005275 RID: 21109
	public static string ID = "";

	// Token: 0x04005276 RID: 21110
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_TextInput txtUsername;
}
