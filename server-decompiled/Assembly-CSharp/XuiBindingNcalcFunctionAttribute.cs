using System;
using JetBrains.Annotations;

// Token: 0x0200112A RID: 4394
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = false)]
[MeansImplicitUse]
public class XuiBindingNcalcFunctionAttribute : Attribute
{
	// Token: 0x06008B17 RID: 35607 RVA: 0x000021B6 File Offset: 0x000003B6
	public XuiBindingNcalcFunctionAttribute()
	{
	}

	// Token: 0x06008B18 RID: 35608 RVA: 0x003524EC File Offset: 0x003506EC
	public XuiBindingNcalcFunctionAttribute(object _errorResultValue, int _expectedArgumentCount, string _functionName = null)
	{
		this.FunctionName = _functionName;
		this.ExpectedArgumentCount = _expectedArgumentCount;
		this.ErrorResult = _errorResultValue;
	}

	// Token: 0x04006757 RID: 26455
	public readonly string FunctionName;

	// Token: 0x04006758 RID: 26456
	public readonly int ExpectedArgumentCount;

	// Token: 0x04006759 RID: 26457
	public readonly object ErrorResult;
}
