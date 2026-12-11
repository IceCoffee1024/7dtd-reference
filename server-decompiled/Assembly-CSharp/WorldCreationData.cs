using System;
using System.Xml.Linq;

// Token: 0x02000C28 RID: 3112
public class WorldCreationData
{
	// Token: 0x06005E68 RID: 24168 RVA: 0x0024E1AC File Offset: 0x0024C3AC
	public WorldCreationData(string _levelDir)
	{
		try
		{
			XDocument xdocument = SdXDocument.Load(_levelDir + "/world.xml");
			if (xdocument.Root == null)
			{
				throw new Exception("No root node in world.xml!");
			}
			foreach (XElement xelement in xdocument.Root.Elements("property"))
			{
				this.Properties.Add(xelement, false);
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06005E69 RID: 24169 RVA: 0x0024E254 File Offset: 0x0024C454
	public void Apply(World _world, WorldState _worldState)
	{
		if (this.Properties.Values.ContainsKey("ProviderId"))
		{
			_worldState.providerId = (EnumChunkProviderId)int.Parse(this.Properties.Values["ProviderId"]);
		}
	}

	// Token: 0x0400494F RID: 18767
	public const string PropProviderId = "ProviderId";

	// Token: 0x04004950 RID: 18768
	public const string PropWorldEnvironment = "WorldEnvironment";

	// Token: 0x04004951 RID: 18769
	public const string PropWorldEnvironment_Prefab = "Prefab";

	// Token: 0x04004952 RID: 18770
	public const string PropWorldEnvironment_Class = "Class";

	// Token: 0x04004953 RID: 18771
	public DynamicProperties Properties = new DynamicProperties();
}
