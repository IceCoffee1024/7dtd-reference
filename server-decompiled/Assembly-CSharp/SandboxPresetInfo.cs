using System;
using SandboxOptions;

// Token: 0x02000E59 RID: 3673
public struct SandboxPresetInfo : IEquatable<SandboxPresetInfo>
{
	// Token: 0x06007055 RID: 28757 RVA: 0x002B8E50 File Offset: 0x002B7050
	public SandboxPresetInfo(SandboxOptionPreset _preset)
	{
		this.InternalName = _preset.Name;
		this.FormattedName = _preset.DisplayName;
		this.Description = _preset.DisplayDescription;
		this.Icon = _preset.Icon;
		this.Difficulty = (int)_preset.DifficultyRating;
		this.IsUserPreset = _preset.IsUserPreset;
		this.SandboxCode = _preset.SandboxCode;
		this.IsCustomPreset = _preset.IsCustomPreset;
	}

	// Token: 0x06007056 RID: 28758 RVA: 0x002B8EBD File Offset: 0x002B70BD
	public override string ToString()
	{
		return this.FormattedName;
	}

	// Token: 0x06007057 RID: 28759 RVA: 0x002B8EC5 File Offset: 0x002B70C5
	public bool Equals(SandboxPresetInfo _other)
	{
		return this.InternalName == _other.InternalName;
	}

	// Token: 0x06007058 RID: 28760 RVA: 0x002B8ED8 File Offset: 0x002B70D8
	public override bool Equals(object _obj)
	{
		if (_obj is SandboxPresetInfo)
		{
			SandboxPresetInfo sandboxPresetInfo = (SandboxPresetInfo)_obj;
			return this.Equals(sandboxPresetInfo);
		}
		return false;
	}

	// Token: 0x06007059 RID: 28761 RVA: 0x002B8EFD File Offset: 0x002B70FD
	public override int GetHashCode()
	{
		if (this.InternalName == null)
		{
			return 0;
		}
		return this.InternalName.GetHashCode();
	}

	// Token: 0x04005525 RID: 21797
	public readonly string InternalName;

	// Token: 0x04005526 RID: 21798
	public readonly string FormattedName;

	// Token: 0x04005527 RID: 21799
	public readonly string Description;

	// Token: 0x04005528 RID: 21800
	public readonly string Icon;

	// Token: 0x04005529 RID: 21801
	public readonly int Difficulty;

	// Token: 0x0400552A RID: 21802
	public readonly bool IsUserPreset;

	// Token: 0x0400552B RID: 21803
	public readonly bool IsCustomPreset;

	// Token: 0x0400552C RID: 21804
	public string SandboxCode;
}
