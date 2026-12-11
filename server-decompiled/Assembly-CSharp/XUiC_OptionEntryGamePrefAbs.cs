using System;
using UnityEngine.Scripting;

// Token: 0x02000DB2 RID: 3506
[Preserve]
public abstract class XUiC_OptionEntryGamePrefAbs : XUiC_OptionEntryComboAbs
{
	// Token: 0x17000B73 RID: 2931
	// (get) Token: 0x06006A0B RID: 27147 RVA: 0x0029F0FB File Offset: 0x0029D2FB
	public EnumGamePrefs? GamePref
	{
		get
		{
			return this.gamePref;
		}
	}

	// Token: 0x17000B74 RID: 2932
	// (get) Token: 0x06006A0C RID: 27148
	public abstract GamePrefs.EnumType expectedPrefType
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get;
	}

	// Token: 0x17000B75 RID: 2933
	// (get) Token: 0x06006A0D RID: 27149
	// (set) Token: 0x06006A0E RID: 27150
	public abstract object SelectedValue { get; set; }

	// Token: 0x06006A0F RID: 27151 RVA: 0x0029F103 File Offset: 0x0029D303
	public override void Init()
	{
		base.Init();
		this.parseGamePref();
	}

	// Token: 0x06006A10 RID: 27152 RVA: 0x0029F114 File Offset: 0x0029D314
	public sealed override void ApplySelection()
	{
		if (this.gamePref == null)
		{
			return;
		}
		if (this.DoSaveOverride != null && !this.DoSaveOverride())
		{
			XUiC_OptionEntryAbs.DebugLog(string.Format("*NOT* SAVING VALUE FOR {0}, disabled by override", this.gamePref));
			return;
		}
		this.applySelectionInternal();
		this.IsDirty = true;
	}

	// Token: 0x06006A11 RID: 27153
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract void applySelectionInternal();

	// Token: 0x06006A12 RID: 27154 RVA: 0x0029F16C File Offset: 0x0029D36C
	[PublicizedFrom(EAccessModifier.Private)]
	public void parseGamePref()
	{
		if (string.IsNullOrEmpty(base.PrefName))
		{
			Log.Error("[XUi] " + base.GetType().Name + ": No GamePref specified. Hierarchy: " + base.GetXuiHierarchy());
			return;
		}
		EnumGamePrefs enumGamePrefs;
		if (!EnumUtils.TryParse<EnumGamePrefs>(base.PrefName, out enumGamePrefs, true))
		{
			Log.Error(string.Concat(new string[]
			{
				"[XUi] ",
				base.GetType().Name,
				": Given GamePref '",
				base.PrefName,
				"' does not exist. Hierarchy: ",
				base.GetXuiHierarchy()
			}));
			return;
		}
		GamePrefs.EnumType? prefType = GamePrefs.GetPrefType(enumGamePrefs);
		if (prefType == null)
		{
			Log.Error(string.Format("[XUi] {0}: Given GamePref '{1}' does not have a pref type. Hierarchy: {2}", base.GetType().Name, enumGamePrefs, base.GetXuiHierarchy()));
			return;
		}
		GamePrefs.EnumType expectedPrefType = this.expectedPrefType;
		if (prefType.Value != expectedPrefType)
		{
			Log.Error(string.Format("[XUi] {0}: Given GamePref '{1}' is not a {2} pref. Hierarchy: {3}", new object[]
			{
				base.GetType().Name,
				enumGamePrefs,
				expectedPrefType.ToStringCached<GamePrefs.EnumType>(),
				base.GetXuiHierarchy()
			}));
			return;
		}
		this.gamePref = new EnumGamePrefs?(enumGamePrefs);
	}

	// Token: 0x06006A13 RID: 27155 RVA: 0x0029F298 File Offset: 0x0029D498
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_OptionEntryGamePrefAbs()
	{
	}

	// Token: 0x04005192 RID: 20882
	public Func<bool> DoSaveOverride;

	// Token: 0x04005193 RID: 20883
	[PublicizedFrom(EAccessModifier.Protected)]
	public EnumGamePrefs? gamePref;
}
