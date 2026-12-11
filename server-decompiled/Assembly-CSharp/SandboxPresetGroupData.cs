using System;

// Token: 0x02000E58 RID: 3672
public struct SandboxPresetGroupData : IEquatable<SandboxPresetGroupData>
{
	// Token: 0x06007050 RID: 28752 RVA: 0x002B8DE0 File Offset: 0x002B6FE0
	public SandboxPresetGroupData(string _internalName, string _formattedName)
	{
		this.InternalName = _internalName;
		this.formattedName = _formattedName;
	}

	// Token: 0x06007051 RID: 28753 RVA: 0x002B8DF0 File Offset: 0x002B6FF0
	public override string ToString()
	{
		return this.formattedName;
	}

	// Token: 0x06007052 RID: 28754 RVA: 0x002B8DF8 File Offset: 0x002B6FF8
	public bool Equals(SandboxPresetGroupData _other)
	{
		return this.InternalName == _other.InternalName;
	}

	// Token: 0x06007053 RID: 28755 RVA: 0x002B8E0C File Offset: 0x002B700C
	public override bool Equals(object _obj)
	{
		if (_obj is SandboxPresetGroupData)
		{
			SandboxPresetGroupData sandboxPresetGroupData = (SandboxPresetGroupData)_obj;
			return this.Equals(sandboxPresetGroupData);
		}
		return false;
	}

	// Token: 0x06007054 RID: 28756 RVA: 0x002B8E31 File Offset: 0x002B7031
	public override int GetHashCode()
	{
		return ((this.InternalName != null) ? this.InternalName.GetHashCode() : 0) * 397;
	}

	// Token: 0x04005523 RID: 21795
	public readonly string InternalName;

	// Token: 0x04005524 RID: 21796
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly string formattedName;
}
