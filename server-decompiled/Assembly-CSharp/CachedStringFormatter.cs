using System;
using System.Collections.Generic;

// Token: 0x020013E6 RID: 5094
public class CachedStringFormatter<T1>
{
	// Token: 0x0600A00B RID: 40971 RVA: 0x003C7DBD File Offset: 0x003C5FBD
	public CachedStringFormatter(Func<T1, string> _formatterFunc)
	{
		this.formatter = _formatterFunc;
	}

	// Token: 0x0600A00C RID: 40972 RVA: 0x003C7DD8 File Offset: 0x003C5FD8
	public string Format(T1 _v1)
	{
		bool flag;
		return this.Format(_v1, out flag);
	}

	// Token: 0x0600A00D RID: 40973 RVA: 0x003C7DF0 File Offset: 0x003C5FF0
	public string Format(T1 _v1, out bool _valueChanged)
	{
		_valueChanged = this.cachedResult == null;
		if (!this.comparer1.Equals(this.oldValue1, _v1))
		{
			this.oldValue1 = _v1;
			_valueChanged = true;
		}
		if (_valueChanged)
		{
			this.cachedResult = this.formatter(_v1);
		}
		return this.cachedResult;
	}

	// Token: 0x0400792C RID: 31020
	[PublicizedFrom(EAccessModifier.Protected)]
	public Func<T1, string> formatter;

	// Token: 0x0400792D RID: 31021
	[PublicizedFrom(EAccessModifier.Private)]
	public string cachedResult;

	// Token: 0x0400792E RID: 31022
	[PublicizedFrom(EAccessModifier.Private)]
	public T1 oldValue1;

	// Token: 0x0400792F RID: 31023
	[PublicizedFrom(EAccessModifier.Protected)]
	public IEqualityComparer<T1> comparer1 = EqualityComparer<T1>.Default;
}
