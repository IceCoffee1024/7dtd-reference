using System;

// Token: 0x0200065B RID: 1627
public class BuffManager
{
	// Token: 0x060034CD RID: 13517 RVA: 0x0015DD60 File Offset: 0x0015BF60
	public static void Cleanup()
	{
		if (BuffManager.Buffs != null)
		{
			BuffManager.Buffs.Clear();
			BuffManager.Buffs = null;
		}
	}

	// Token: 0x060034CE RID: 13518 RVA: 0x0015DD79 File Offset: 0x0015BF79
	public static void AddBuff(BuffClass _buffClass)
	{
		BuffManager.Buffs[_buffClass.Name] = _buffClass;
	}

	// Token: 0x060034CF RID: 13519 RVA: 0x0015DD8C File Offset: 0x0015BF8C
	public static BuffClass GetBuff(string _name)
	{
		BuffClass buffClass;
		BuffManager.Buffs.TryGetValue(_name, out buffClass);
		return buffClass;
	}

	// Token: 0x040029E6 RID: 10726
	public static CaseInsensitiveStringDictionary<BuffClass> Buffs;
}
