using System;
using System.Collections.Generic;
using UnityEngine;

namespace Audio
{
	// Token: 0x02001B7F RID: 7039
	public class XmlData
	{
		// Token: 0x0600D2F9 RID: 54009 RVA: 0x004C7530 File Offset: 0x004C5730
		public XmlData()
		{
			this.soundGroupName = "Invalid";
			this.maxVoices = 1;
			this.maxVoicesPerEntity = 5;
			this.audioClipMap = new List<ClipSourceMap>();
			this.noiseData = new NoiseData();
			this.localCrouchVolumeScale = 0.5f;
			this.crouchNoiseScale = 0.5f;
			this.noiseScale = 1f;
			this.maxRepeatRate = 0.1f;
			this.prioritizeNewNodes = false;
			this.stopOldestNode = false;
			this.voicesPlaying = 0;
			this.lastRecordedPlayTime = Time.time;
			this.lastClipLenght = 0f;
			this.maxVolume = 1f;
			this.sequence = false;
			this.runningVolumeScale = 1f;
			this.lowestPitch = 1f;
			this.highestPitch = 1f;
			this.distantFadeStart = -1f;
			this.distantFadeEnd = -1f;
			this.channel = XmlData.Channel.Environment;
			this.priority = 99;
		}

		// Token: 0x0600D2FA RID: 54010 RVA: 0x004C7634 File Offset: 0x004C5834
		public bool CanAddANewVoice()
		{
			if (this.maxRepeatRate > 0f)
			{
				float time = Time.time;
				float num = time - this.lastRecordedPlayTime;
				if (num < this.maxRepeatRate)
				{
					return false;
				}
				float num2 = this.maxRepeatRate;
				if (this.prioritizeNewNodes && this.lastClipLenght > 0f)
				{
					num2 = this.lastClipLenght;
				}
				this.voicesPlaying = Utils.FastClamp(this.voicesPlaying - (int)(num / num2), 0, 999);
				if (this.voicesPlaying >= this.maxVoices)
				{
					if (this.prioritizeNewNodes)
					{
						this.stopOldestNode = true;
						return true;
					}
					return false;
				}
				else
				{
					this.voicesPlaying++;
					this.lastRecordedPlayTime = time;
				}
			}
			return true;
		}

		// Token: 0x0600D2FB RID: 54011 RVA: 0x004C76E1 File Offset: 0x004C58E1
		public List<ClipSourceMap> GetClipList()
		{
			if (Manager.Instance.bUseAltSounds && this.altAudioClipMap != null)
			{
				return this.altAudioClipMap;
			}
			if (this.hasProfanity && GamePrefs.GetBool(EnumGamePrefs.OptionsFilterProfanity))
			{
				return this.cleanClipMap;
			}
			return this.audioClipMap;
		}

		// Token: 0x0600D2FC RID: 54012 RVA: 0x004C7720 File Offset: 0x004C5920
		public ClipSourceMap GetRandomClip()
		{
			List<ClipSourceMap> clipList = this.GetClipList();
			int num = 0;
			int count = clipList.Count;
			if (count > 1)
			{
				if (count == 2)
				{
					num = this.randomLastIndex ^ 1;
				}
				else
				{
					num = Manager.random.RandomRange(count - 1);
					if (num >= this.randomLastIndex)
					{
						num++;
					}
				}
				this.randomLastIndex = num;
			}
			else if (count == 0)
			{
				Log.Warning("No Clips in Audio ClipSourceMap " + this.soundGroupName + ", " + ((this.hasProfanity && GamePrefs.GetBool(EnumGamePrefs.OptionsFilterProfanity)) ? "using 'no profanity' map:" : ""));
				return null;
			}
			return clipList[num];
		}

		// Token: 0x0600D2FD RID: 54013 RVA: 0x004C77BA File Offset: 0x004C59BA
		public void AddAltClipSourceMap(ClipSourceMap csm)
		{
			if (this.altAudioClipMap == null)
			{
				this.altAudioClipMap = new List<ClipSourceMap>();
			}
			this.altAudioClipMap.Add(csm);
		}

		// Token: 0x0400A077 RID: 41079
		public string soundGroupName;

		// Token: 0x0400A078 RID: 41080
		public int maxVoices;

		// Token: 0x0400A079 RID: 41081
		public List<ClipSourceMap> audioClipMap;

		// Token: 0x0400A07A RID: 41082
		public List<ClipSourceMap> altAudioClipMap;

		// Token: 0x0400A07B RID: 41083
		public List<ClipSourceMap> cleanClipMap;

		// Token: 0x0400A07C RID: 41084
		public NoiseData noiseData;

		// Token: 0x0400A07D RID: 41085
		public float localCrouchVolumeScale;

		// Token: 0x0400A07E RID: 41086
		public float runningVolumeScale;

		// Token: 0x0400A07F RID: 41087
		public float crouchNoiseScale;

		// Token: 0x0400A080 RID: 41088
		public float noiseScale;

		// Token: 0x0400A081 RID: 41089
		public float maxRepeatRate;

		// Token: 0x0400A082 RID: 41090
		public bool prioritizeNewNodes;

		// Token: 0x0400A083 RID: 41091
		public bool stopOldestNode;

		// Token: 0x0400A084 RID: 41092
		public int voicesPlaying;

		// Token: 0x0400A085 RID: 41093
		public float lastRecordedPlayTime;

		// Token: 0x0400A086 RID: 41094
		public float lastClipLenght;

		// Token: 0x0400A087 RID: 41095
		public bool playImmediate;

		// Token: 0x0400A088 RID: 41096
		public bool sequence;

		// Token: 0x0400A089 RID: 41097
		public float maxVolume;

		// Token: 0x0400A08A RID: 41098
		public float lowestPitch;

		// Token: 0x0400A08B RID: 41099
		public float highestPitch;

		// Token: 0x0400A08C RID: 41100
		public float distantFadeStart;

		// Token: 0x0400A08D RID: 41101
		public float distantFadeEnd;

		// Token: 0x0400A08E RID: 41102
		public int maxVoicesPerEntity;

		// Token: 0x0400A08F RID: 41103
		public bool hasProfanity;

		// Token: 0x0400A090 RID: 41104
		public XmlData.Channel channel;

		// Token: 0x0400A091 RID: 41105
		public int priority;

		// Token: 0x0400A092 RID: 41106
		public bool vibratesController = true;

		// Token: 0x0400A093 RID: 41107
		public float vibrationStrengthMultiplier = 1f;

		// Token: 0x0400A094 RID: 41108
		[PublicizedFrom(EAccessModifier.Private)]
		public int randomLastIndex;

		// Token: 0x02001B80 RID: 7040
		public enum Channel
		{
			// Token: 0x0400A096 RID: 41110
			Mouth,
			// Token: 0x0400A097 RID: 41111
			Environment
		}
	}
}
