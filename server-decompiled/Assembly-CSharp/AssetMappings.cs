using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001247 RID: 4679
public class AssetMappings
{
	// Token: 0x170011EB RID: 4587
	// (get) Token: 0x0600950D RID: 38157 RVA: 0x003882B0 File Offset: 0x003864B0
	public int Count
	{
		get
		{
			return this.list.Count;
		}
	}

	// Token: 0x0600950E RID: 38158 RVA: 0x003882BD File Offset: 0x003864BD
	public void Add(string name, string address)
	{
		this.list.Add(new AssetMappings.AssetAddress
		{
			name = name,
			address = address
		});
	}

	// Token: 0x0600950F RID: 38159 RVA: 0x003882E0 File Offset: 0x003864E0
	public Dictionary<string, string> ToDictionary()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (AssetMappings.AssetAddress assetAddress in this.list)
		{
			dictionary.Add(assetAddress.name, assetAddress.address);
		}
		return dictionary;
	}

	// Token: 0x04006FAE RID: 28590
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public List<AssetMappings.AssetAddress> list = new List<AssetMappings.AssetAddress>();

	// Token: 0x02001248 RID: 4680
	[Serializable]
	public class AssetAddress
	{
		// Token: 0x04006FAF RID: 28591
		public string name;

		// Token: 0x04006FB0 RID: 28592
		public string address;
	}
}
