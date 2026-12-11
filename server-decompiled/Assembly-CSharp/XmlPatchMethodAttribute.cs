using System;
using JetBrains.Annotations;

// Token: 0x0200153F RID: 5439
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
[MeansImplicitUse]
public class XmlPatchMethodAttribute : Attribute
{
	// Token: 0x0600AAA3 RID: 43683 RVA: 0x003F8AEA File Offset: 0x003F6CEA
	public XmlPatchMethodAttribute(string _patchName)
	{
		this.PatchName = _patchName;
	}

	// Token: 0x0600AAA4 RID: 43684 RVA: 0x003F8B00 File Offset: 0x003F6D00
	public XmlPatchMethodAttribute(string _patchName, bool _requiresXpath)
	{
		this.PatchName = _patchName;
		this.RequiresXpath = _requiresXpath;
	}

	// Token: 0x04007E1A RID: 32282
	public readonly string PatchName;

	// Token: 0x04007E1B RID: 32283
	public readonly bool RequiresXpath = true;
}
