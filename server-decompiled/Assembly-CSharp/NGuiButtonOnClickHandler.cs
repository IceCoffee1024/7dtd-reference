using System;
using UnityEngine;

// Token: 0x020012C5 RID: 4805
public class NGuiButtonOnClickHandler : MonoBehaviour
{
	// Token: 0x0600982D RID: 38957 RVA: 0x003952A6 File Offset: 0x003934A6
	public virtual void OnClick()
	{
		if (this.OnClickDelegate != null)
		{
			this.OnClickDelegate.NGuiButtonOnClick(base.transform);
		}
	}

	// Token: 0x0600982E RID: 38958 RVA: 0x003952C1 File Offset: 0x003934C1
	public virtual void OnDoubleClick()
	{
		if (this.OnDoubleClickDelegate != null)
		{
			this.OnDoubleClickDelegate.NGuiButtonOnDoubleClick(base.transform);
		}
	}

	// Token: 0x0600982F RID: 38959 RVA: 0x003952DC File Offset: 0x003934DC
	public void OnHover(bool _isOver)
	{
		if (this.OnHoverDelegate != null)
		{
			this.OnHoverDelegate.NGuiButtonOnHover(base.transform, _isOver);
		}
	}

	// Token: 0x06009830 RID: 38960 RVA: 0x003952F8 File Offset: 0x003934F8
	public void OnIsHeld()
	{
		if (this.OnIsHeldDelegate != null)
		{
			this.OnIsHeldDelegate.NGuiButtonOnIsHeld(base.transform);
		}
	}

	// Token: 0x040071D8 RID: 29144
	public INGuiButtonOnClick OnClickDelegate;

	// Token: 0x040071D9 RID: 29145
	public INGuiButtonOnDoubleClick OnDoubleClickDelegate;

	// Token: 0x040071DA RID: 29146
	public INGuiButtonOnHover OnHoverDelegate;

	// Token: 0x040071DB RID: 29147
	public INGuiButtonOnIsHeld OnIsHeldDelegate;
}
