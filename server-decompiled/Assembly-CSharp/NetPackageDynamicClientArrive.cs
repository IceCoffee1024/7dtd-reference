using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000398 RID: 920
[Preserve]
public class NetPackageDynamicClientArrive : NetPackage
{
	// Token: 0x06001B38 RID: 6968 RVA: 0x000A1908 File Offset: 0x0009FB08
	public void BuildData()
	{
		foreach (DynamicMeshItem dynamicMeshItem in DynamicMeshManager.Instance.ItemsDictionary.Values)
		{
			this.Items.Add(this.FromPool(dynamicMeshItem));
		}
		Log.Out("Client package items: " + this.Items.Count.ToString());
	}

	// Token: 0x06001B39 RID: 6969 RVA: 0x000A198C File Offset: 0x0009FB8C
	[PublicizedFrom(EAccessModifier.Private)]
	public RegionItemData FromPool(DynamicMeshItem i)
	{
		return new RegionItemData(i.WorldPosition.x, i.WorldPosition.z, i.UpdateTime);
	}

	// Token: 0x06001B3A RID: 6970 RVA: 0x000A19B0 File Offset: 0x0009FBB0
	public override void read(PooledBinaryReader reader)
	{
		int num = reader.ReadInt32();
		this.Items = new List<RegionItemData>(num);
		for (int i = 0; i < num; i++)
		{
			int num2 = reader.ReadInt32();
			int num3 = reader.ReadInt32();
			int num4 = reader.ReadInt32();
			this.Items.Add(new RegionItemData(num2, num3, num4));
		}
	}

	// Token: 0x1700032D RID: 813
	// (get) Token: 0x06001B3B RID: 6971 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06001B3C RID: 6972 RVA: 0x000A1A08 File Offset: 0x0009FC08
	public override void write(PooledBinaryWriter writer)
	{
		base.write(writer);
		writer.Write(this.Items.Count);
		for (int i = 0; i < this.Items.Count; i++)
		{
			writer.Write(this.Items[i].X);
			writer.Write(this.Items[i].Z);
			writer.Write(this.Items[i].UpdateTime);
		}
	}

	// Token: 0x06001B3D RID: 6973 RVA: 0x000A1A88 File Offset: 0x0009FC88
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (DynamicMeshManager.CONTENT_ENABLED)
		{
			DynamicMeshServer.ClientMessageRecieved(this);
		}
	}

	// Token: 0x1700032E RID: 814
	// (get) Token: 0x06001B3E RID: 6974 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override int Channel
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x1700032F RID: 815
	// (get) Token: 0x06001B3F RID: 6975 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool Compress
	{
		get
		{
			return true;
		}
	}

	// Token: 0x04001194 RID: 4500
	public List<RegionItemData> Items = new List<RegionItemData>();
}
