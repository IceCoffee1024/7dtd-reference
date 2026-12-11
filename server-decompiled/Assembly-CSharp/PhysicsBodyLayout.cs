using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

// Token: 0x0200090F RID: 2319
public class PhysicsBodyLayout
{
	// Token: 0x17000726 RID: 1830
	// (get) Token: 0x0600428E RID: 17038 RVA: 0x001A289F File Offset: 0x001A0A9F
	public string Name
	{
		get
		{
			return this.name;
		}
	}

	// Token: 0x17000727 RID: 1831
	// (get) Token: 0x0600428F RID: 17039 RVA: 0x001A28A7 File Offset: 0x001A0AA7
	public List<PhysicsBodyColliderConfiguration> Colliders
	{
		get
		{
			return this.colliders;
		}
	}

	// Token: 0x06004290 RID: 17040 RVA: 0x001A28B0 File Offset: 0x001A0AB0
	[PublicizedFrom(EAccessModifier.Private)]
	public static PhysicsBodyLayout New(string _name)
	{
		if (PhysicsBodyLayout.bodyLayouts.ContainsKey(_name))
		{
			throw new Exception("duplicate physics body!");
		}
		PhysicsBodyLayout physicsBodyLayout = new PhysicsBodyLayout();
		physicsBodyLayout.name = _name;
		PhysicsBodyLayout.bodyLayouts[_name] = physicsBodyLayout;
		return physicsBodyLayout;
	}

	// Token: 0x06004291 RID: 17041 RVA: 0x001A28F0 File Offset: 0x001A0AF0
	public static PhysicsBodyLayout New()
	{
		int num = 0;
		string text;
		for (;;)
		{
			text = string.Format("unnamed{0}", num);
			if (!PhysicsBodyLayout.bodyLayouts.ContainsKey(text))
			{
				break;
			}
			num++;
		}
		return PhysicsBodyLayout.New(text);
	}

	// Token: 0x06004292 RID: 17042 RVA: 0x001A2929 File Offset: 0x001A0B29
	public bool Rename(string newName)
	{
		if (PhysicsBodyLayout.bodyLayouts.ContainsKey(newName))
		{
			return false;
		}
		PhysicsBodyLayout.bodyLayouts.Remove(this.name);
		PhysicsBodyLayout.bodyLayouts[newName] = this;
		this.name = newName;
		return true;
	}

	// Token: 0x06004293 RID: 17043 RVA: 0x001A295F File Offset: 0x001A0B5F
	public static bool Remove(string _name)
	{
		return PhysicsBodyLayout.bodyLayouts.Remove(_name);
	}

	// Token: 0x06004294 RID: 17044 RVA: 0x001A296C File Offset: 0x001A0B6C
	public static PhysicsBodyLayout Find(string _name)
	{
		PhysicsBodyLayout physicsBodyLayout = null;
		PhysicsBodyLayout.bodyLayouts.TryGetValue(_name, out physicsBodyLayout);
		return physicsBodyLayout;
	}

	// Token: 0x17000728 RID: 1832
	// (get) Token: 0x06004295 RID: 17045 RVA: 0x001A298C File Offset: 0x001A0B8C
	public static PhysicsBodyLayout[] BodyLayouts
	{
		get
		{
			PhysicsBodyLayout[] array = new PhysicsBodyLayout[PhysicsBodyLayout.bodyLayouts.Count];
			PhysicsBodyLayout.bodyLayouts.CopyValuesTo<string, PhysicsBodyLayout>(array);
			return array;
		}
	}

	// Token: 0x06004296 RID: 17046 RVA: 0x001A29B5 File Offset: 0x001A0BB5
	public static void Reset()
	{
		PhysicsBodyLayout.bodyLayouts.Clear();
	}

	// Token: 0x06004297 RID: 17047 RVA: 0x001A29C4 File Offset: 0x001A0BC4
	public static PhysicsBodyLayout Read(XElement _e)
	{
		if (!_e.HasAttribute("name"))
		{
			throw new Exception("Physics body needs a name");
		}
		PhysicsBodyLayout physicsBodyLayout = PhysicsBodyLayout.New(_e.GetAttribute("name"));
		foreach (XElement xelement in _e.Elements("collider"))
		{
			physicsBodyLayout.colliders.Add(PhysicsBodyColliderConfiguration.Read(xelement));
		}
		return physicsBodyLayout;
	}

	// Token: 0x06004298 RID: 17048 RVA: 0x001A2A5C File Offset: 0x001A0C5C
	public void Write(XmlElement _elem)
	{
		XmlElement xmlElement = _elem.AddXmlElement("body").SetAttrib("name", this.name);
		for (int i = 0; i < this.colliders.Count; i++)
		{
			this.colliders[i].Write(xmlElement);
		}
	}

	// Token: 0x04003624 RID: 13860
	[PublicizedFrom(EAccessModifier.Private)]
	public static Dictionary<string, PhysicsBodyLayout> bodyLayouts = new Dictionary<string, PhysicsBodyLayout>();

	// Token: 0x04003625 RID: 13861
	[PublicizedFrom(EAccessModifier.Private)]
	public List<PhysicsBodyColliderConfiguration> colliders = new List<PhysicsBodyColliderConfiguration>();

	// Token: 0x04003626 RID: 13862
	[PublicizedFrom(EAccessModifier.Private)]
	public string name;
}
