using System;
using UnityEngine;

// Token: 0x020014D7 RID: 5335
public static class ServerHelper
{
	// Token: 0x0600A6E4 RID: 42724 RVA: 0x003E36EC File Offset: 0x003E18EC
	public static void SetupForServer(GameObject obj)
	{
		Component[] array = obj.GetComponentsInChildren<Renderer>();
		array = array;
		for (int i = 0; i < array.Length; i++)
		{
			((Renderer)array[i]).enabled = false;
		}
	}
}
