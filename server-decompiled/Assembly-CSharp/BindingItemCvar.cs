using System;

// Token: 0x02001118 RID: 4376
public class BindingItemCvar : BindingItem
{
	// Token: 0x06008AA3 RID: 35491 RVA: 0x003501DC File Offset: 0x0034E3DC
	public BindingItemCvar(BindingInfo _parent, string _sourceText)
		: base(_sourceText)
	{
		this.fieldName = this.fieldName.Replace("cvar(", "").Replace(")", "");
		if (this.fieldName.IndexOf(':') >= 0)
		{
			string[] array = this.fieldName.Split(':', StringSplitOptions.None);
			this.fieldName = array[0];
			this.format = array[1];
		}
		for (XUiController xuiController = _parent.View.Controller; xuiController != null; xuiController = xuiController.Parent)
		{
			if (xuiController.GetType() != typeof(XUiController))
			{
				xuiController.Bindings.AddBinding(_parent);
				return;
			}
		}
	}

	// Token: 0x06008AA4 RID: 35492 RVA: 0x00350288 File Offset: 0x0034E488
	public override string GetValue()
	{
		return XUiM_Player.GetPlayer().GetCVar(this.fieldName).ToString(this.format);
	}

	// Token: 0x0400672D RID: 26413
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly string format;
}
