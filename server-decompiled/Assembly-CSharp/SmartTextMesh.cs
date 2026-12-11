using System;
using System.Text;
using UnityEngine;

// Token: 0x020013A7 RID: 5031
[RequireComponent(typeof(TextMesh))]
public class SmartTextMesh : MonoBehaviour
{
	// Token: 0x170012EC RID: 4844
	// (get) Token: 0x06009E2A RID: 40490 RVA: 0x003BD9E7 File Offset: 0x003BBBE7
	// (set) Token: 0x06009E2B RID: 40491 RVA: 0x003BD9EF File Offset: 0x003BBBEF
	public string UnwrappedText
	{
		get
		{
			return this.unwrappedText;
		}
		set
		{
			if (value != this.unwrappedText)
			{
				this.unwrappedText = value ?? "";
				this.NeedsLayout = true;
			}
		}
	}

	// Token: 0x170012ED RID: 4845
	// (get) Token: 0x06009E2C RID: 40492 RVA: 0x003BDA16 File Offset: 0x003BBC16
	// (set) Token: 0x06009E2D RID: 40493 RVA: 0x003BDA24 File Offset: 0x003BBC24
	public float MaxWidthReal
	{
		get
		{
			return this.MaxWidth * 2f;
		}
		set
		{
			this.MaxWidth = value / 2f;
		}
	}

	// Token: 0x06009E2E RID: 40494 RVA: 0x003BDA34 File Offset: 0x003BBC34
	public void Start()
	{
		this.TheMesh = base.GetComponent<TextMesh>();
		if (this.ConvertNewLines && this.UnwrappedText != null)
		{
			this.UnwrappedText = this.UnwrappedText.Replace("\\n", "\n");
		}
		if (this.UnwrappedText == null)
		{
			this.UnwrappedText = "";
		}
	}

	// Token: 0x06009E2F RID: 40495 RVA: 0x003BDA90 File Offset: 0x003BBC90
	[PublicizedFrom(EAccessModifier.Private)]
	public void LateUpdate()
	{
		if (!this.NeedsLayout)
		{
			return;
		}
		this.NeedsLayout = false;
		if (this.MaxWidth == 0f)
		{
			this.TheMesh.text = this.UnwrappedText;
			return;
		}
		if (this.SeperatedLinesMode)
		{
			this.FormatSeparateLines();
			return;
		}
		this.WrapTextToWidth();
	}

	// Token: 0x06009E30 RID: 40496 RVA: 0x003BDAE4 File Offset: 0x003BBCE4
	public bool CanRenderString(string _text)
	{
		foreach (char c in _text.Trim())
		{
			if (c != '\n' && !this.TheMesh.font.HasCharacter(c))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06009E31 RID: 40497 RVA: 0x003BDB2C File Offset: 0x003BBD2C
	public unsafe void WrapTextToWidth()
	{
		this.TheMesh.font.RequestCharactersInTexture(this.unwrappedText, this.TheMesh.fontSize, this.TheMesh.fontStyle);
		float textWidth = this.GetTextWidth(this.TheMesh, " ");
		ReadOnlySpan<char> readOnlySpan = this.unwrappedText;
		readOnlySpan = readOnlySpan.Trim();
		int num = 0;
		int num2 = 1;
		int num3 = 0;
		float num4 = 0f;
		this.wrappedText.Clear();
		while (num < readOnlySpan.Length && num2 <= this.MaxLines)
		{
			int num5 = readOnlySpan.Slice(num).IndexOfAny(' ', '\n');
			if (num5 < 0)
			{
				num5 = readOnlySpan.Length;
			}
			else
			{
				num5 += num;
			}
			ReadOnlySpan<char> readOnlySpan2 = readOnlySpan.Slice(num, num5 - num);
			float textWidth2 = this.GetTextWidth(this.TheMesh, readOnlySpan2);
			float num6 = ((num4 > 0f) ? (num4 + textWidth + textWidth2) : textWidth2);
			if (num6 > this.MaxWidthReal)
			{
				if (num4 > 0f)
				{
					this.wrappedText.Append(readOnlySpan.Slice(num3, num - 1 - num3));
					this.wrappedText.Append('\n');
					num3 = (num = num);
					num2++;
					num4 = 0f;
				}
				else
				{
					float num7 = 1.2f * textWidth2 / this.MaxWidthReal;
					int num8 = (int)((float)readOnlySpan2.Length / num7);
					this.wrappedText.Append(readOnlySpan2.Slice(0, num8));
					this.wrappedText.Append('…');
					this.wrappedText.Append('\n');
					num3 = (num = num5 + 1);
					num2++;
					num4 = 0f;
				}
			}
			else if (num5 >= readOnlySpan.Length || *readOnlySpan[num5] == 10)
			{
				this.wrappedText.Append(readOnlySpan.Slice(num3, num5 - num3));
				this.wrappedText.Append('\n');
				num2++;
				num3 = (num = num5 + 1);
				num4 = 0f;
			}
			else
			{
				num4 = num6;
				num = num5 + 1;
			}
		}
		if (this.wrappedText.Length > 0 && this.wrappedText[this.wrappedText.Length - 1] == '\n')
		{
			num2--;
			this.wrappedText.Length--;
			if (num < readOnlySpan.Length)
			{
				this.wrappedText.Append('…');
			}
		}
		this.TheMesh.text = this.wrappedText.ToString();
	}

	// Token: 0x06009E32 RID: 40498 RVA: 0x003BDDB8 File Offset: 0x003BBFB8
	[PublicizedFrom(EAccessModifier.Private)]
	public void FormatSeparateLines()
	{
		this.TheMesh.font.RequestCharactersInTexture(this.unwrappedText, this.TheMesh.fontSize, this.TheMesh.fontStyle);
		float textWidth = this.GetTextWidth(this.TheMesh, " ");
		ReadOnlySpan<char> readOnlySpan = this.unwrappedText;
		readOnlySpan = readOnlySpan.Trim();
		this.wrappedText.Clear();
		string[] array = readOnlySpan.ToString().Split('\n', StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(' ', StringSplitOptions.None);
			float num = 0f;
			for (int j = 0; j < array2.Length; j++)
			{
				ReadOnlySpan<char> readOnlySpan2 = array2[j];
				float textWidth2 = this.GetTextWidth(this.TheMesh, readOnlySpan2);
				float num2 = ((num > 0f) ? (num + textWidth + textWidth2) : textWidth2);
				if (num2 > this.MaxWidthReal)
				{
					this.wrappedText.Append('…');
					break;
				}
				if (j != 0)
				{
					this.wrappedText.Append(' ');
				}
				this.wrappedText.Append(readOnlySpan2);
				num = num2;
			}
			if (i < array.Length - 1)
			{
				this.wrappedText.Append('\n');
			}
		}
		this.TheMesh.text = this.wrappedText.ToString();
	}

	// Token: 0x06009E33 RID: 40499 RVA: 0x003BDF1C File Offset: 0x003BC11C
	[PublicizedFrom(EAccessModifier.Private)]
	public unsafe float GetTextWidth(TextMesh _textMesh, ReadOnlySpan<char> _s)
	{
		Font font = _textMesh.font;
		int fontSize = _textMesh.fontSize;
		FontStyle fontStyle = _textMesh.fontStyle;
		int num = 0;
		ReadOnlySpan<char> readOnlySpan = _s;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			char c = (char)(*readOnlySpan[i]);
			CharacterInfo characterInfo;
			if (font.GetCharacterInfo(c, out characterInfo, fontSize, fontStyle))
			{
				num += characterInfo.advance;
			}
			else
			{
				Log.Warning(string.Format("No character info for symbol '{0}'", c));
			}
		}
		return (float)num * _textMesh.characterSize * Mathf.Abs(_textMesh.transform.lossyScale.x) * 0.1f;
	}

	// Token: 0x040077A8 RID: 30632
	public TextMesh TheMesh;

	// Token: 0x040077A9 RID: 30633
	[TextArea]
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public string unwrappedText;

	// Token: 0x040077AA RID: 30634
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public readonly StringBuilder wrappedText = new StringBuilder();

	// Token: 0x040077AB RID: 30635
	public float MaxWidth;

	// Token: 0x040077AC RID: 30636
	public int MaxLines;

	// Token: 0x040077AD RID: 30637
	public bool NeedsLayout = true;

	// Token: 0x040077AE RID: 30638
	public bool ConvertNewLines;

	// Token: 0x040077AF RID: 30639
	public bool SeperatedLinesMode;
}
