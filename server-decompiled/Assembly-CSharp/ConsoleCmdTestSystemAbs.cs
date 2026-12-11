using System;

// Token: 0x020002B5 RID: 693
public abstract class ConsoleCmdTestSystemAbs : ConsoleCmdAbstract
{
	// Token: 0x060013F0 RID: 5104 RVA: 0x00079C00 File Offset: 0x00077E00
	public static void AssertAreApproximatelyEqual(long expected, long actual, long tolerance, string message)
	{
		Math.Abs(expected - actual);
	}

	// Token: 0x060013F1 RID: 5105 RVA: 0x00079C0C File Offset: 0x00077E0C
	public static void AssertArraysAreEqual<T>(T[] expected, T[] actual, string message)
	{
		for (int i = 0; i < expected.Length; i++)
		{
		}
	}

	// Token: 0x060013F2 RID: 5106 RVA: 0x00079C28 File Offset: 0x00077E28
	public static bool AssertException(Action action)
	{
		bool flag;
		try
		{
			action();
			flag = false;
		}
		catch (Exception ex)
		{
			Log.Out(string.Format("Expected exception:\n{0}", ex));
			flag = true;
		}
		return flag;
	}

	// Token: 0x060013F3 RID: 5107 RVA: 0x00079C68 File Offset: 0x00077E68
	public static bool ExecutesWithoutExceptions(params Action[] testCases)
	{
		bool flag = true;
		foreach (Action action in testCases)
		{
			flag &= ConsoleCmdTestSystemAbs.ExecutesWithoutException(action);
		}
		return flag;
	}

	// Token: 0x060013F4 RID: 5108 RVA: 0x00079C98 File Offset: 0x00077E98
	public static bool ExecutesWithoutException(Action testCase)
	{
		bool flag = true;
		try
		{
			Log.Out(testCase.Method.Name ?? "");
			testCase();
		}
		catch (Exception ex)
		{
			Log.Exception(ex, "Executed with Exception", "Tests", new SdtdErrorCodes?(SdtdErrorCodes.UnitTestError));
			flag = false;
		}
		finally
		{
			Log.Out(testCase.Method.Name + " result: " + (flag ? "<color=green>Success</color>" : "<color=red>Failure</color>") + ".");
		}
		return flag;
	}

	// Token: 0x060013F5 RID: 5109 RVA: 0x0006060F File Offset: 0x0005E80F
	[PublicizedFrom(EAccessModifier.Protected)]
	public ConsoleCmdTestSystemAbs()
	{
	}

	// Token: 0x04000D98 RID: 3480
	public const string SuccessString = "<color=green>Success</color>";

	// Token: 0x04000D99 RID: 3481
	public const string FailureString = "<color=red>Failure</color>";
}
