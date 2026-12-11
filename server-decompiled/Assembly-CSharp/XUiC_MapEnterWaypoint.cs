using System;
using UnityEngine.Scripting;

// Token: 0x02000FA5 RID: 4005
[Preserve]
public class XUiC_MapEnterWaypoint : XUiController
{
	// Token: 0x06007E15 RID: 32277 RVA: 0x002FF818 File Offset: 0x002FDA18
	public override void Init()
	{
		base.Init();
		this.txtInput = (XUiC_TextInput)this.windowGroup.Controller.GetChildById("waypointInput");
		if (this.txtInput != null)
		{
			this.txtInput.Text = string.Empty;
		}
		if (this.txtInput != null)
		{
			this.txtInput.OnSubmitHandler += this.waypointOnSubmitHandler;
		}
	}

	// Token: 0x06007E16 RID: 32278 RVA: 0x002FF882 File Offset: 0x002FDA82
	[PublicizedFrom(EAccessModifier.Private)]
	public void waypointOnInputAbortedHandler(XUiController _sender)
	{
		((XUiC_MapArea)this.xui.GetWindow("mapArea").Controller).closeAllPopups();
	}

	// Token: 0x06007E17 RID: 32279 RVA: 0x002FF8A3 File Offset: 0x002FDAA3
	[PublicizedFrom(EAccessModifier.Private)]
	public void waypointOnSubmitHandler(XUiController _sender, string _text)
	{
		((XUiC_MapArea)this.xui.GetWindow("mapArea").Controller).OnWaypointCreated(_text);
	}

	// Token: 0x06007E18 RID: 32280 RVA: 0x002FF8C5 File Offset: 0x002FDAC5
	public void Show(Vector2i _position)
	{
		XUiV_Window window = this.xui.GetWindow("mapAreaEnterWaypointName");
		window.Position = _position;
		window.IsVisible = true;
		this.txtInput.Text = string.Empty;
		this.txtInput.SelectOrVirtualKeyboard(true);
	}

	// Token: 0x04005D8F RID: 23951
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TextInput txtInput;
}
