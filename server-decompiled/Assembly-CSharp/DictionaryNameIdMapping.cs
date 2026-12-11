using System;

// Token: 0x0200141A RID: 5146
public class DictionaryNameIdMapping
{
	// Token: 0x0600A106 RID: 41222 RVA: 0x003CB5D8 File Offset: 0x003C97D8
	public int Add(string _name)
	{
		int num;
		this.namesToIds.TryGetValue(_name, out num);
		if (num == 0)
		{
			int num2 = this.nextId + 1;
			this.nextId = num2;
			num = num2;
			this.namesToIds[_name] = num;
		}
		return num;
	}

	// Token: 0x0600A107 RID: 41223 RVA: 0x003CB617 File Offset: 0x003C9817
	public void Clear()
	{
		this.nextId = 0;
		this.namesToIds.Clear();
	}

	// Token: 0x0600A108 RID: 41224 RVA: 0x003CB62C File Offset: 0x003C982C
	public int FindId(string _name)
	{
		int num;
		this.namesToIds.TryGetValue(_name, out num);
		return num;
	}

	// Token: 0x040079D0 RID: 31184
	public const int cIDNone = 0;

	// Token: 0x040079D1 RID: 31185
	[PublicizedFrom(EAccessModifier.Private)]
	public int nextId;

	// Token: 0x040079D2 RID: 31186
	[PublicizedFrom(EAccessModifier.Private)]
	public CaseInsensitiveStringDictionary<int> namesToIds = new CaseInsensitiveStringDictionary<int>();
}
