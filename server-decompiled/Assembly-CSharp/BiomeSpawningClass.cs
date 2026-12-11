using System;

// Token: 0x02000AFA RID: 2810
public class BiomeSpawningClass
{
	// Token: 0x06005381 RID: 21377 RVA: 0x002014B5 File Offset: 0x001FF6B5
	public static void Cleanup()
	{
		BiomeSpawningClass.list.Clear();
	}

	// Token: 0x04004144 RID: 16708
	public static DictionarySave<string, BiomeSpawnEntityGroupList> list = new DictionarySave<string, BiomeSpawnEntityGroupList>();
}
