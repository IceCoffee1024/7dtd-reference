using System;

// Token: 0x02001116 RID: 4374
public abstract class BindingItem
{
	// Token: 0x06008A9D RID: 35485 RVA: 0x0034FFD5 File Offset: 0x0034E1D5
	[PublicizedFrom(EAccessModifier.Protected)]
	public BindingItem(string _sourceText)
	{
		this.SourceText = _sourceText;
		this.fieldName = _sourceText.Substring(1, _sourceText.Length - 2);
	}

	// Token: 0x06008A9E RID: 35486
	public abstract string GetValue();

	// Token: 0x06008A9F RID: 35487 RVA: 0x0034FFF9 File Offset: 0x0034E1F9
	public virtual bool TryGetTypedValue(out object _value)
	{
		_value = null;
		return false;
	}

	// Token: 0x04006727 RID: 26407
	[PublicizedFrom(EAccessModifier.Protected)]
	public string fieldName;

	// Token: 0x04006728 RID: 26408
	public readonly string SourceText;
}
