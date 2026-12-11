using System;
using System.Collections.Generic;
using DynamicMusic.Legacy.ObjectModel;
using MusicUtils.Enums;
using UnityEngine;

namespace DynamicMusic.Legacy
{
	// Token: 0x02001B05 RID: 6917
	public class LayerStreamer
	{
		// Token: 0x17001A4B RID: 6731
		// (get) Token: 0x0600D03E RID: 53310 RVA: 0x004B695D File Offset: 0x004B4B5D
		// (set) Token: 0x0600D03F RID: 53311 RVA: 0x004B6965 File Offset: 0x004B4B65
		public bool HasReachedLastHyperbar
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001A4C RID: 6732
		// (get) Token: 0x0600D040 RID: 53312 RVA: 0x004B696E File Offset: 0x004B4B6E
		public bool IsPlaying
		{
			get
			{
				return this.Src && this.Src.isPlaying;
			}
		}

		// Token: 0x0600D041 RID: 53313 RVA: 0x004B698A File Offset: 0x004B4B8A
		public static LayerStreamer Create(Layer _layer, LayerConfig _layerConfig, ThreatLevelStreamer _parent = null)
		{
			return new LayerStreamer(_layer, _layerConfig, _parent);
		}

		// Token: 0x0600D042 RID: 53314 RVA: 0x004B6994 File Offset: 0x004B4B94
		[PublicizedFrom(EAccessModifier.Private)]
		public LayerStreamer(Layer _layer, LayerConfig _layerConfig, ThreatLevelStreamer _parent)
		{
			this.parentId = _parent.id;
			this.HasReachedLastHyperbar = false;
			this.LayerConfig = _layerConfig;
			this.instrumentID = _layer.GetInstrumentID();
			if (this.instrumentID.IsLoaded)
			{
				this.OnClipSetLoad();
				return;
			}
			this.instrumentID.OnLoadFinished += this.OnClipSetLoad;
		}

		// Token: 0x0600D043 RID: 53315 RVA: 0x004B69F8 File Offset: 0x004B4BF8
		[PublicizedFrom(EAccessModifier.Private)]
		public void OnClipSetLoad()
		{
			this.Src = global::UnityEngine.Object.Instantiate<AudioSource>(Resources.Load<AudioSource>(this.instrumentID.SourceName));
			this.Src.volume = this.instrumentID.Volume;
			this.Src.clip = AudioClip.Create(this.instrumentID.Name, this.instrumentID.Frames, this.instrumentID.Channels, this.instrumentID.Frequency, true, new AudioClip.PCMReaderCallback(this.FillStream));
			this.InitFinished = true;
		}

		// Token: 0x0600D044 RID: 53316 RVA: 0x004B6A88 File Offset: 0x004B4C88
		public void Cleanup()
		{
			if (this.Src)
			{
				global::UnityEngine.Object.Destroy(this.Src.gameObject);
			}
			this.instrumentID.OnLoadFinished -= this.OnClipSetLoad;
			this.instrumentID.Unload();
		}

		// Token: 0x0600D045 RID: 53317 RVA: 0x004B6AD4 File Offset: 0x004B4CD4
		public void Play(double _time)
		{
			this.Src.PlayScheduled(_time);
			this.Src.loop = true;
		}

		// Token: 0x0600D046 RID: 53318 RVA: 0x004B6AEE File Offset: 0x004B4CEE
		public void Pause()
		{
			if (this.Src && this.Src.isPlaying)
			{
				this.Src.Pause();
			}
		}

		// Token: 0x0600D047 RID: 53319 RVA: 0x004B6B15 File Offset: 0x004B4D15
		public void UnPause()
		{
			if (this.Src)
			{
				this.Src.UnPause();
			}
		}

		// Token: 0x0600D048 RID: 53320 RVA: 0x004B6B2F File Offset: 0x004B4D2F
		public void Stop()
		{
			if (this.Src && this.Src.isPlaying)
			{
				this.Src.Stop();
			}
		}

		// Token: 0x0600D049 RID: 53321 RVA: 0x004B6B58 File Offset: 0x004B4D58
		public void Tick()
		{
			if (this.HasReachedLastHyperbar && this.Src && this.Src.loop)
			{
				this.Src.loop = false;
				Log.Out(string.Format("Set loop to false on {0}", this.instrumentID.Name));
			}
		}

		// Token: 0x0600D04A RID: 53322 RVA: 0x004B6BB0 File Offset: 0x004B4DB0
		[PublicizedFrom(EAccessModifier.Private)]
		public void FillStream(float[] data)
		{
			if (!this.InFillStream)
			{
				this.InFillStream = true;
				int num = data.Length;
				for (int i = 0; i < num; i++)
				{
					if (this.cursor == 0)
					{
						Dictionary<byte, PlacementType> layerConfig = this.LayerConfig;
						int num2 = this.hyperbar;
						this.hyperbar = num2 + 1;
						PlacementType placementType;
						if (layerConfig.TryGetValue((byte)num2, out placementType))
						{
							this.currentClipData = this.instrumentID.ClipData[placementType];
							this.HasReachedLastHyperbar = placementType == PlacementType.End;
						}
						else
						{
							this.currentClipData = null;
						}
					}
					data[i] = ((this.currentClipData != null) ? this.currentClipData[this.cursor] : 0f);
					this.cursor++;
					this.cursor %= this.instrumentID.Samples;
				}
				this.InFillStream = false;
				return;
			}
			Log.Warning("FillStream was called while it was still running.");
		}

		// Token: 0x04009DC0 RID: 40384
		public bool InitFinished;

		// Token: 0x04009DC2 RID: 40386
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly int parentId;

		// Token: 0x04009DC3 RID: 40387
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly InstrumentID instrumentID;

		// Token: 0x04009DC4 RID: 40388
		[PublicizedFrom(EAccessModifier.Private)]
		public LayerConfig LayerConfig;

		// Token: 0x04009DC5 RID: 40389
		[PublicizedFrom(EAccessModifier.Private)]
		public AudioSource Src;

		// Token: 0x04009DC6 RID: 40390
		[PublicizedFrom(EAccessModifier.Private)]
		public int hyperbar;

		// Token: 0x04009DC7 RID: 40391
		[PublicizedFrom(EAccessModifier.Private)]
		public int cursor;

		// Token: 0x04009DC8 RID: 40392
		[PublicizedFrom(EAccessModifier.Private)]
		public float[] currentClipData;

		// Token: 0x04009DC9 RID: 40393
		[PublicizedFrom(EAccessModifier.Private)]
		public bool InFillStream;
	}
}
