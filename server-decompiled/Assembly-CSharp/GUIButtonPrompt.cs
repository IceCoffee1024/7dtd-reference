using System;
using Platform;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001249 RID: 4681
public class GUIButtonPrompt : MonoBehaviour
{
	// Token: 0x06009512 RID: 38162 RVA: 0x0038835B File Offset: 0x0038655B
	[PublicizedFrom(EAccessModifier.Private)]
	public void Awake()
	{
		this.image = base.GetComponent<Image>();
	}

	// Token: 0x06009513 RID: 38163 RVA: 0x00388369 File Offset: 0x00386569
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnEnable()
	{
		this.RefreshIcon();
	}

	// Token: 0x06009514 RID: 38164 RVA: 0x00388374 File Offset: 0x00386574
	public void RefreshIcon()
	{
		PlayerInputManager.InputStyle inputStyle = PlayerInputManager.InputStyleFromSelectedIconStyle();
		this.image.sprite = ((inputStyle == PlayerInputManager.InputStyle.PS4) ? this.PSSprite : this.XBSprite);
	}

	// Token: 0x04006FB1 RID: 28593
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public Sprite XBSprite;

	// Token: 0x04006FB2 RID: 28594
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public Sprite PSSprite;

	// Token: 0x04006FB3 RID: 28595
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Image image;
}
