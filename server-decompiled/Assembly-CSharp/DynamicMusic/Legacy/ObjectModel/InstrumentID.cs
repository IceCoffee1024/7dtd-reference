using System;
using System.Collections.Generic;
using MusicUtils.Enums;
using UnityEngine;

namespace DynamicMusic.Legacy.ObjectModel
{
	// Token: 0x02001B0E RID: 6926
	public class InstrumentID : Dictionary<PlacementType, string>
	{
		// Token: 0x14000118 RID: 280
		// (add) Token: 0x0600D08E RID: 53390 RVA: 0x004B7B3C File Offset: 0x004B5D3C
		// (remove) Token: 0x0600D08F RID: 53391 RVA: 0x004B7B74 File Offset: 0x004B5D74
		public event InstrumentID.LoadFinishedAction OnLoadFinished;

		// Token: 0x17001A5C RID: 6748
		// (get) Token: 0x0600D090 RID: 53392 RVA: 0x004B7BA9 File Offset: 0x004B5DA9
		// (set) Token: 0x0600D091 RID: 53393 RVA: 0x004B7BB1 File Offset: 0x004B5DB1
		public bool IsLoaded
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x0600D092 RID: 53394 RVA: 0x004B7BBA File Offset: 0x004B5DBA
		public InstrumentID()
			: base(3)
		{
			this.IsLoaded = false;
			this.ClipData = new EnumDictionary<PlacementType, float[]>(3);
			this.Clips = new EnumDictionary<PlacementType, AudioClip>(3);
		}

		// Token: 0x0600D093 RID: 53395 RVA: 0x004B7BF8 File Offset: 0x004B5DF8
		public void Load()
		{
			if (!this.IsLoaded)
			{
				if (this.thisEnumerator == null)
				{
					this.thisEnumerator = this.LoadClip();
				}
				this.thisEnumerator.MoveNext();
			}
		}

		// Token: 0x0600D094 RID: 53396 RVA: 0x004B7C22 File Offset: 0x004B5E22
		[PublicizedFrom(EAccessModifier.Private)]
		public IEnumerator<bool> LoadClip()
		{
			if (!this.IsLoaded)
			{
				foreach (KeyValuePair<PlacementType, string> kvp in this)
				{
					LoadManager.AssetRequestTask<AudioClip> requestTask = LoadManager.LoadAsset<AudioClip>(kvp.Value, null, null, false, false, false);
					while (!requestTask.IsDone)
					{
						yield return false;
					}
					AudioClip clip = requestTask.Asset;
					if (clip != null)
					{
						if (clip.loadState == AudioDataLoadState.Unloaded)
						{
							clip.LoadAudioData();
							while (clip.loadState != AudioDataLoadState.Loaded)
							{
								yield return false;
								if (clip.loadState == AudioDataLoadState.Failed)
								{
									Log.Warning(string.Format("clip load failed in {0}", this.Name));
									break;
								}
							}
						}
						if (!this.hasGrabbedClipProperties)
						{
							this.Frames = clip.samples;
							this.Channels = clip.channels;
							this.Frequency = clip.frequency;
							this.Samples = this.Frames * this.Channels;
							this.hasGrabbedClipProperties = true;
						}
						else if (this.Frames != clip.samples || this.Channels != clip.channels || this.Frequency != clip.frequency)
						{
							Log.Warning(string.Format("Inconsistent clip properties for clips in {0}", this.Name));
						}
						int samplesPerPass = 44100;
						int samplesGrabbed = 0;
						int samplesToGrab = Utils.FastMin(samplesPerPass, this.Samples - samplesGrabbed);
						float[] sampleData = MemoryPools.poolFloat.Alloc(this.Samples);
						float[] buffer = MemoryPools.poolFloat.Alloc(samplesPerPass);
						while (samplesGrabbed < this.Samples)
						{
							if (this.Samples - samplesGrabbed < samplesPerPass)
							{
								buffer = new float[this.Samples - samplesGrabbed];
							}
							clip.GetData(buffer, samplesGrabbed / 2);
							buffer.CopyTo(sampleData, samplesGrabbed);
							samplesGrabbed += samplesToGrab;
							yield return false;
						}
						MemoryPools.poolFloat.Free(buffer);
						this.ClipData.Add(kvp.Key, sampleData);
						yield return false;
						clip.UnloadAudioData();
						this.isClipLoaded = false;
						sampleData = null;
						buffer = null;
					}
					else
					{
						Log.Warning(string.Format("Loaded resource {0} could not be boxed as an AudioClip", kvp.Value));
					}
					requestTask = null;
					clip = null;
					kvp = default(KeyValuePair<PlacementType, string>);
				}
				Dictionary<PlacementType, string>.Enumerator enumerator = default(Dictionary<PlacementType, string>.Enumerator);
			}
			this.IsLoaded = true;
			InstrumentID.LoadFinishedAction onLoadFinished = this.OnLoadFinished;
			if (onLoadFinished != null)
			{
				onLoadFinished();
			}
			yield return true;
			yield break;
			yield break;
		}

		// Token: 0x0600D095 RID: 53397 RVA: 0x004B7C31 File Offset: 0x004B5E31
		[PublicizedFrom(EAccessModifier.Private)]
		public void OnRequestFinished(AudioClip clip)
		{
			this.isClipLoaded = true;
		}

		// Token: 0x0600D096 RID: 53398 RVA: 0x004B7C3C File Offset: 0x004B5E3C
		public void Unload()
		{
			foreach (float[] array in this.ClipData.Values)
			{
				MemoryPools.poolFloat.Free(array);
			}
			this.ClipData.Clear();
			this.thisEnumerator = null;
			this.IsLoaded = (this.hasGrabbedClipProperties = false);
			this.Frames = (this.Samples = (this.Channels = 0));
			this.Frequency = 44100;
		}

		// Token: 0x04009DF3 RID: 40435
		[PublicizedFrom(EAccessModifier.Private)]
		public IEnumerator<bool> thisEnumerator;

		// Token: 0x04009DF5 RID: 40437
		public static string BundlePath;

		// Token: 0x04009DF6 RID: 40438
		public string Name;

		// Token: 0x04009DF7 RID: 40439
		public string SourceName;

		// Token: 0x04009DF8 RID: 40440
		public float Volume = 1f;

		// Token: 0x04009DF9 RID: 40441
		public int Frames;

		// Token: 0x04009DFA RID: 40442
		public int Samples;

		// Token: 0x04009DFB RID: 40443
		public int Channels;

		// Token: 0x04009DFC RID: 40444
		public int Frequency = 44100;

		// Token: 0x04009DFD RID: 40445
		[PublicizedFrom(EAccessModifier.Private)]
		public EnumDictionary<PlacementType, AudioClip> Clips;

		// Token: 0x04009DFE RID: 40446
		public EnumDictionary<PlacementType, float[]> ClipData;

		// Token: 0x04009E00 RID: 40448
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hasGrabbedClipProperties;

		// Token: 0x04009E01 RID: 40449
		[PublicizedFrom(EAccessModifier.Private)]
		public bool isClipLoaded;

		// Token: 0x02001B0F RID: 6927
		// (Invoke) Token: 0x0600D098 RID: 53400
		public delegate void LoadFinishedAction();
	}
}
