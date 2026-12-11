using System;
using UnityEngine.Scripting;

namespace DynamicMusic
{
	// Token: 0x02001AF8 RID: 6904
	[Preserve]
	public struct DynamicMusicSystemPassArbiter : IPassArbiter, IGamePrefsChangedListener, IPauseable
	{
		// Token: 0x17001A2C RID: 6700
		// (get) Token: 0x0600CFE4 RID: 53220 RVA: 0x004B5EFB File Offset: 0x004B40FB
		public bool WillAllowPass
		{
			get
			{
				return this.BoolContainer.Equals(224);
			}
		}

		// Token: 0x17001A2D RID: 6701
		// (set) Token: 0x0600CFE5 RID: 53221 RVA: 0x004B5F0D File Offset: 0x004B410D
		public bool DoesPlayerExist
		{
			set
			{
				this.SetBoolContainer(value, 64);
			}
		}

		// Token: 0x17001A2E RID: 6702
		// (set) Token: 0x0600CFE6 RID: 53222 RVA: 0x004B5F18 File Offset: 0x004B4118
		public bool IsGameUnPaused
		{
			[PublicizedFrom(EAccessModifier.Private)]
			set
			{
				this.SetBoolContainer(value, 32);
			}
		}

		// Token: 0x17001A2F RID: 6703
		// (set) Token: 0x0600CFE7 RID: 53223 RVA: 0x004B5F23 File Offset: 0x004B4123
		public bool IsDynamicMusicEnabled
		{
			set
			{
				this.SetBoolContainer(value, 128);
			}
		}

		// Token: 0x0600CFE8 RID: 53224 RVA: 0x004B5F31 File Offset: 0x004B4131
		public DynamicMusicSystemPassArbiter(bool _enabled)
		{
			this.BoolContainer = 0;
			this.IsDynamicMusicEnabled = _enabled;
			GamePrefs.AddChangeListener(this);
		}

		// Token: 0x0600CFE9 RID: 53225 RVA: 0x004B5F51 File Offset: 0x004B4151
		[PublicizedFrom(EAccessModifier.Private)]
		public void SetBoolContainer(bool _value, byte _place)
		{
			if (_value)
			{
				this.BoolContainer |= _place;
				return;
			}
			this.BoolContainer &= ~_place;
		}

		// Token: 0x0600CFEA RID: 53226 RVA: 0x004B5F77 File Offset: 0x004B4177
		public void OnGamePrefChanged(EnumGamePrefs _enum)
		{
			if (_enum == EnumGamePrefs.OptionsDynamicMusicEnabled)
			{
				this.IsDynamicMusicEnabled = GamePrefs.GetBool(_enum);
			}
		}

		// Token: 0x0600CFEB RID: 53227 RVA: 0x004B5F8D File Offset: 0x004B418D
		public void OnPause()
		{
			this.IsGameUnPaused = false;
		}

		// Token: 0x0600CFEC RID: 53228 RVA: 0x004B5F96 File Offset: 0x004B4196
		public void OnUnPause()
		{
			this.IsGameUnPaused = true;
		}

		// Token: 0x04009D90 RID: 40336
		[PublicizedFrom(EAccessModifier.Private)]
		public byte BoolContainer;
	}
}
