using System;
using UnityEngine;

namespace Audio
{
	// Token: 0x02001B8A RID: 7050
	public class Handle
	{
		// Token: 0x0600D312 RID: 54034 RVA: 0x004C7CE4 File Offset: 0x004C5EE4
		public Handle(string soundGroupName, AudioSource near, AudioSource far)
		{
			this.name = soundGroupName;
			this.nearSource = near;
			this.farSource = far;
			if (this.nearSource)
			{
				this.basePitch = this.nearSource.pitch;
				this.baseVolume = this.nearSource.volume;
			}
		}

		// Token: 0x0600D313 RID: 54035 RVA: 0x004C7D3C File Offset: 0x004C5F3C
		public void SetPitch(float pitch)
		{
			if (this.nearSource)
			{
				this.nearSource.pitch = pitch + this.basePitch;
			}
			if (this.farSource)
			{
				this.farSource.pitch = pitch + this.basePitch;
			}
		}

		// Token: 0x0600D314 RID: 54036 RVA: 0x004C7D8C File Offset: 0x004C5F8C
		public void SetVolume(float volume)
		{
			if (this.nearSource)
			{
				this.nearSource.volume = volume * this.baseVolume;
			}
			if (this.farSource)
			{
				this.farSource.volume = volume * this.baseVolume;
			}
		}

		// Token: 0x0600D315 RID: 54037 RVA: 0x004C7DD9 File Offset: 0x004C5FD9
		public void Stop(int entityId)
		{
			Manager.Stop(entityId, this.name);
		}

		// Token: 0x0600D316 RID: 54038 RVA: 0x004C7DE8 File Offset: 0x004C5FE8
		public float ClipLength()
		{
			if (this.nearSource)
			{
				return this.nearSource.clip.length;
			}
			if (this.farSource)
			{
				return this.farSource.clip.length;
			}
			return 0f;
		}

		// Token: 0x0600D317 RID: 54039 RVA: 0x004C7E38 File Offset: 0x004C6038
		public bool IsPlaying()
		{
			bool flag = false;
			if (this.nearSource != null)
			{
				flag = this.nearSource.isPlaying;
			}
			if (this.farSource != null)
			{
				flag |= this.farSource.isPlaying;
			}
			return flag;
		}

		// Token: 0x0400A0BC RID: 41148
		[PublicizedFrom(EAccessModifier.Private)]
		public string name;

		// Token: 0x0400A0BD RID: 41149
		[PublicizedFrom(EAccessModifier.Private)]
		public AudioSource nearSource;

		// Token: 0x0400A0BE RID: 41150
		[PublicizedFrom(EAccessModifier.Private)]
		public AudioSource farSource;

		// Token: 0x0400A0BF RID: 41151
		[PublicizedFrom(EAccessModifier.Private)]
		public float basePitch;

		// Token: 0x0400A0C0 RID: 41152
		[PublicizedFrom(EAccessModifier.Private)]
		public float baseVolume;
	}
}
