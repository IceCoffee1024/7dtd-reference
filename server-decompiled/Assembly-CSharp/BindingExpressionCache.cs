using System;
using System.Collections.Generic;
using NCalc;
using NCalc.Domain;

// Token: 0x02001107 RID: 4359
public static class BindingExpressionCache
{
	// Token: 0x06008A5B RID: 35419 RVA: 0x0034E8E4 File Offset: 0x0034CAE4
	public static Expression GetExpression(string _expressionString, EvaluateOptions _options)
	{
		LogicalExpression logicalExpression;
		if (!BindingExpressionCache.parsedExpressions.TryGetValue(_expressionString, out logicalExpression))
		{
			logicalExpression = BindingExpressionCache.compile(_expressionString);
			BindingExpressionCache.parsedExpressions[_expressionString] = logicalExpression;
		}
		if (logicalExpression != null)
		{
			return new Expression(logicalExpression, _options);
		}
		return null;
	}

	// Token: 0x06008A5C RID: 35420 RVA: 0x0034E920 File Offset: 0x0034CB20
	[PublicizedFrom(EAccessModifier.Private)]
	public static LogicalExpression compile(string _expressionString)
	{
		LogicalExpression logicalExpression;
		try
		{
			logicalExpression = Expression.Compile(_expressionString, true);
		}
		catch (Exception ex)
		{
			Log.Exception(ex, "[XUi] Binding expression can not be parsed: " + _expressionString, "Engine.XUi", new SdtdErrorCodes?(SdtdErrorCodes.XUiBindingError));
			logicalExpression = null;
		}
		return logicalExpression;
	}

	// Token: 0x040066EE RID: 26350
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Dictionary<string, LogicalExpression> parsedExpressions = new Dictionary<string, LogicalExpression>(StringComparer.Ordinal);
}
