using System;
using UnityEngine;

// Token: 0x0200118D RID: 4493
public class XUiV_TextList : XUiV_LabelBase
{
	// Token: 0x1700113E RID: 4414
	// (get) Token: 0x06008F29 RID: 36649 RVA: 0x003613BB File Offset: 0x0035F5BB
	// (set) Token: 0x06008F2A RID: 36650 RVA: 0x003613C8 File Offset: 0x0035F5C8
	public float ScrollValue
	{
		get
		{
			return this.textList.scrollValue;
		}
		set
		{
			this.textList.scrollValue = value;
		}
	}

	// Token: 0x1700113F RID: 4415
	// (get) Token: 0x06008F2B RID: 36651 RVA: 0x003613D6 File Offset: 0x0035F5D6
	// (set) Token: 0x06008F2C RID: 36652 RVA: 0x003613DE File Offset: 0x0035F5DE
	[XuiXmlAttribute("max_paragraphs", false)]
	public int ParagraphHistory
	{
		get
		{
			return this.paragraphHistory;
		}
		set
		{
			if (value == this.paragraphHistory)
			{
				return;
			}
			this.paragraphHistory = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001140 RID: 4416
	// (get) Token: 0x06008F2D RID: 36653 RVA: 0x003613F7 File Offset: 0x0035F5F7
	// (set) Token: 0x06008F2E RID: 36654 RVA: 0x003613FF File Offset: 0x0035F5FF
	[XuiXmlAttribute("list_style", false)]
	public UITextList.Style ListStyle
	{
		get
		{
			return this.listStyle;
		}
		set
		{
			if (value == this.listStyle)
			{
				return;
			}
			this.listStyle = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001141 RID: 4417
	// (get) Token: 0x06008F2F RID: 36655 RVA: 0x00361418 File Offset: 0x0035F618
	// (set) Token: 0x06008F30 RID: 36656 RVA: 0x00361420 File Offset: 0x0035F620
	[XuiXmlAttribute("prefix_first_line", false)]
	public string FirstLinePrefix
	{
		get
		{
			return this.firstLinePrefix;
		}
		set
		{
			if (this.firstLinePrefix == value)
			{
				return;
			}
			this.firstLinePrefix = value;
			base.SetDirty();
		}
	}

	// Token: 0x06008F31 RID: 36657 RVA: 0x0036143E File Offset: 0x0035F63E
	public XUiV_TextList(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x06008F32 RID: 36658 RVA: 0x00361450 File Offset: 0x0035F650
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createComponents(GameObject _go)
	{
		base.createComponents(_go);
		_go.AddComponent<UITextList>();
	}

	// Token: 0x06008F33 RID: 36659 RVA: 0x00361460 File Offset: 0x0035F660
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void captureComponents()
	{
		base.captureComponents();
		this.textList = this.uiTransform.GetComponent<UITextList>();
	}

	// Token: 0x06008F34 RID: 36660 RVA: 0x00361479 File Offset: 0x0035F679
	public override void InitView()
	{
		base.EventOnDrag = true;
		base.EventOnScroll = true;
		base.InitView();
	}

	// Token: 0x06008F35 RID: 36661 RVA: 0x00361490 File Offset: 0x0035F690
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateData()
	{
		this.label.width = this.size.x;
		this.label.height = this.size.y;
		this.textList.paragraphHistory = this.paragraphHistory;
		this.textList.style = this.listStyle;
		base.updateData();
	}

	// Token: 0x06008F36 RID: 36662 RVA: 0x003614F1 File Offset: 0x0035F6F1
	public override void Cleanup()
	{
		this.textList.Clear();
		base.Cleanup();
	}

	// Token: 0x06008F37 RID: 36663 RVA: 0x00361504 File Offset: 0x0035F704
	public void AddLine(string _line)
	{
		if (!string.IsNullOrEmpty(this.firstLinePrefix))
		{
			_line = this.firstLinePrefix + _line;
		}
		_line = this.getFormattedText(_line);
		this.textList.Add(_line);
	}

	// Token: 0x04006908 RID: 26888
	[PublicizedFrom(EAccessModifier.Protected)]
	public UITextList textList;

	// Token: 0x04006909 RID: 26889
	[PublicizedFrom(EAccessModifier.Protected)]
	public UITextList.Style listStyle;

	// Token: 0x0400690A RID: 26890
	[PublicizedFrom(EAccessModifier.Protected)]
	public string firstLinePrefix;

	// Token: 0x0400690B RID: 26891
	[PublicizedFrom(EAccessModifier.Protected)]
	public int paragraphHistory = 50;
}
