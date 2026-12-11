using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200137B RID: 4987
[CreateAssetMenu(fileName = "NewIdPalette", menuName = "ID Maps/ID Palette", order = 0)]
public class IdPalette : ScriptableObject
{
	// Token: 0x170012D7 RID: 4823
	// (get) Token: 0x06009D10 RID: 40208 RVA: 0x003B660F File Offset: 0x003B480F
	public static IdPalette Instance
	{
		get
		{
			if (IdPalette._instance)
			{
				return IdPalette._instance;
			}
			IdPalette._instance = Resources.Load<IdPalette>("IdPalette");
			if (IdPalette._instance == null)
			{
				Debug.LogError("IdPalette.Instance: Couldn't find Resources/IdPalette.asset. Create one IdPalette and place it under a Resources folder.");
			}
			return IdPalette._instance;
		}
	}

	// Token: 0x06009D11 RID: 40209 RVA: 0x003B664E File Offset: 0x003B484E
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[PublicizedFrom(EAccessModifier.Private)]
	public static void ResetStatic()
	{
		IdPalette._instance = null;
	}

	// Token: 0x06009D12 RID: 40210 RVA: 0x003B6656 File Offset: 0x003B4856
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnEnable()
	{
		if (IdPalette._instance != null && IdPalette._instance != this)
		{
			Debug.LogWarning("Multiple IdPalette instances loaded. Using the first one: " + IdPalette._instance.name);
			return;
		}
		IdPalette._instance = this;
	}

	// Token: 0x0400766F RID: 30319
	public List<PaletteEntry> entries = new List<PaletteEntry>();

	// Token: 0x04007670 RID: 30320
	public const string ResourcesPath = "IdPalette";

	// Token: 0x04007671 RID: 30321
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static IdPalette _instance;
}
