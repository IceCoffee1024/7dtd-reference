using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SystemInformation;
using Unity.Profiling;
using UnityEngine;

// Token: 0x0200154A RID: 5450
public static class PerformanceProfiler
{
	// Token: 0x14000108 RID: 264
	// (add) Token: 0x0600AAE7 RID: 43751 RVA: 0x003FE03C File Offset: 0x003FC23C
	// (remove) Token: 0x0600AAE8 RID: 43752 RVA: 0x003FE070 File Offset: 0x003FC270
	public static event Action<int, int, PerformanceProfiler.PerformanceMetrics> OnRunComplete;

	// Token: 0x14000109 RID: 265
	// (add) Token: 0x0600AAE9 RID: 43753 RVA: 0x003FE0A4 File Offset: 0x003FC2A4
	// (remove) Token: 0x0600AAEA RID: 43754 RVA: 0x003FE0D8 File Offset: 0x003FC2D8
	public static event Action<PerformanceProfiler.AggregateMetrics> OnSessionComplete;

	// Token: 0x0600AAEB RID: 43755 RVA: 0x003FE10C File Offset: 0x003FC30C
	public static void BeginSession(string directory, int runCount, string prefix = null)
	{
		if (PerformanceProfiler.isInSession)
		{
			Debug.LogWarning("[PerformanceProfiler] Session already in progress.");
			return;
		}
		if (runCount < 1)
		{
			Debug.LogWarning("[PerformanceProfiler] runCount must be >= 1.");
			return;
		}
		PerformanceProfiler.isInSession = true;
		PerformanceProfiler.sessionRunTarget = runCount;
		PerformanceProfiler.sessionRunsCompleted = 0;
		PerformanceProfiler.sessionRunMetrics.Clear();
		PerformanceProfiler.sessionDirectory = directory ?? DateTime.Now.ToString("yyyyMMdd_HHmmss");
		PerformanceProfiler.sessionPrefix = prefix;
		Debug.Log(string.Format("[PerformanceProfiler] Session '{0}' begun — {1} run(s) planned.", PerformanceProfiler.sessionDirectory, runCount));
	}

	// Token: 0x0600AAEC RID: 43756 RVA: 0x003FE192 File Offset: 0x003FC392
	public static void AbortSession()
	{
		if (!PerformanceProfiler.isInSession)
		{
			return;
		}
		if (PerformanceProfiler.isCapturing)
		{
			PerformanceProfiler.StopCapture(false);
		}
		PerformanceProfiler.isInSession = false;
		PerformanceProfiler.sessionPrefix = null;
		PerformanceProfiler.sessionRunMetrics.Clear();
		Debug.Log("[PerformanceProfiler] Session aborted.");
	}

	// Token: 0x0600AAED RID: 43757 RVA: 0x003FE1CC File Offset: 0x003FC3CC
	public static void StartCapture(string directory = null, string prefix = null, int targetFps = 30)
	{
		if (PerformanceProfiler.isCapturing)
		{
			Debug.LogWarning("[PerformanceProfiler] Capture already in progress.");
			return;
		}
		PerformanceProfiler.frameTimeData.Clear();
		PerformanceProfiler.frameTimeData.Capacity = 5000;
		PerformanceProfiler.frameExtraData.Clear();
		PerformanceProfiler.frameExtraData.Capacity = 5000;
		PerformanceProfiler.lastRunSpikeEvents.Clear();
		PerformanceProfiler.lastRunSpikeEvents.Capacity = 1000;
		PerformanceProfiler.profilePrefix = prefix;
		PerformanceProfiler.targetFramerate = targetFps;
		PerformanceProfiler.captureStartTime = DateTime.Now;
		PerformanceProfiler.captureDirectory = (PerformanceProfiler.isInSession ? PerformanceProfiler.sessionDirectory : (directory ?? DateTime.Now.ToString("yyyyMMdd_HHmmss")));
		if (!PerformanceProfiler.TryCreateProfilerRecorder())
		{
			Debug.LogWarning("[PerformanceProfiler] ProfilerRecorder not available — using Time.deltaTime.");
		}
		PerformanceProfiler.memoryProfiler = ProfilerCaptureUtils.CreateMemoryProfiler();
		PerformanceProfiler.memorySnapshotStart = null;
		PerformanceProfiler.isCapturing = true;
		GameObject gameObject = new GameObject("PerformanceProfilerCapture");
		gameObject.hideFlags = HideFlags.HideAndDontSave;
		PerformanceProfiler.captureComponent = gameObject.AddComponent<PerformanceProfiler.FrameTimeCapture>();
		global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
		string text = ((prefix != null) ? (" [" + prefix + "]") : "");
		Debug.Log(string.Format("[PerformanceProfiler] Capture started{0}. Target: {1} FPS.", text, PerformanceProfiler.targetFramerate));
	}

	// Token: 0x0600AAEE RID: 43758 RVA: 0x003FE2F4 File Offset: 0x003FC4F4
	public static PerformanceProfiler.PerformanceMetrics StopCapture(bool saveOutput = true)
	{
		if (!PerformanceProfiler.isCapturing)
		{
			Debug.LogWarning("[PerformanceProfiler] No capture in progress.");
			return default(PerformanceProfiler.PerformanceMetrics);
		}
		PerformanceProfiler.isCapturing = false;
		if (PerformanceProfiler.captureComponent != null)
		{
			global::UnityEngine.Object.Destroy(PerformanceProfiler.captureComponent.gameObject);
			PerformanceProfiler.captureComponent = null;
		}
		if (PerformanceProfiler.frameTimeRecorder.Valid)
		{
			PerformanceProfiler.frameTimeRecorder.Dispose();
		}
		float num = (float)(DateTime.Now - PerformanceProfiler.captureStartTime).TotalSeconds;
		if (PerformanceProfiler.frameTimeData.Count == 0)
		{
			Debug.LogError("[PerformanceProfiler] No frame data captured.");
			return default(PerformanceProfiler.PerformanceMetrics);
		}
		Debug.Log(string.Format("[PerformanceProfiler] Capture stopped — {0} frames over {1:F2}s.", PerformanceProfiler.frameTimeData.Count, num));
		PerformanceProfiler.PerformanceMetrics performanceMetrics = PerformanceProfiler.CalculateMetrics(num);
		if (saveOutput)
		{
			string text = PerformanceProfiler.BuildBasePath(PerformanceProfiler.captureDirectory);
			PerformanceProfiler.SaveRawData(Path.Combine(text, "perf_raw_" + PerformanceProfiler.profilePrefix + ".csv"));
			PerformanceProfiler.SaveAnalysis(Path.Combine(text, "perf_analysis_" + PerformanceProfiler.profilePrefix + ".csv"), performanceMetrics);
			PerformanceProfiler.SaveSpikeEvents(Path.Combine(text, "perf_spikes_" + PerformanceProfiler.profilePrefix + ".csv"), PerformanceProfiler.lastRunSpikeEvents);
			PerformanceProfiler.SaveMemorySnapshot(Path.Combine(text, "perf_memory_" + PerformanceProfiler.profilePrefix + ".csv"));
			Debug.Log("Saved performance output to " + text + ".");
		}
		if (PerformanceProfiler.memoryProfiler != null)
		{
			PerformanceProfiler.memoryProfiler.Cleanup();
			PerformanceProfiler.memoryProfiler = null;
		}
		PerformanceProfiler.LogSummary(performanceMetrics);
		if (PerformanceProfiler.isInSession)
		{
			PerformanceProfiler.sessionRunMetrics.Add(performanceMetrics);
			int num2 = PerformanceProfiler.sessionRunsCompleted++;
			Action<int, int, PerformanceProfiler.PerformanceMetrics> onRunComplete = PerformanceProfiler.OnRunComplete;
			if (onRunComplete != null)
			{
				onRunComplete(num2, PerformanceProfiler.sessionRunTarget, performanceMetrics);
			}
			Debug.Log(string.Format("[PerformanceProfiler] Session run {0}/{1} complete.", PerformanceProfiler.sessionRunsCompleted, PerformanceProfiler.sessionRunTarget));
			if (PerformanceProfiler.sessionRunsCompleted >= PerformanceProfiler.sessionRunTarget)
			{
				PerformanceProfiler.FinalizeSession();
			}
		}
		else
		{
			Action<int, int, PerformanceProfiler.PerformanceMetrics> onRunComplete2 = PerformanceProfiler.OnRunComplete;
			if (onRunComplete2 != null)
			{
				onRunComplete2(0, 1, performanceMetrics);
			}
		}
		return performanceMetrics;
	}

	// Token: 0x0600AAEF RID: 43759 RVA: 0x003FE50C File Offset: 0x003FC70C
	public static IReadOnlyList<PerformanceProfiler.SpikeEvent> GetLastRunSpikeEvents()
	{
		return PerformanceProfiler.lastRunSpikeEvents;
	}

	// Token: 0x0600AAF0 RID: 43760 RVA: 0x003FE513 File Offset: 0x003FC713
	public static bool IsCapturing()
	{
		return PerformanceProfiler.isCapturing;
	}

	// Token: 0x0600AAF1 RID: 43761 RVA: 0x003FE51A File Offset: 0x003FC71A
	public static int GetCurrentFrameCount()
	{
		return PerformanceProfiler.frameTimeData.Count;
	}

	// Token: 0x0600AAF2 RID: 43762 RVA: 0x003FE526 File Offset: 0x003FC726
	public static float GetLastFrameTime()
	{
		return PerformanceProfiler.lastFrameTime;
	}

	// Token: 0x0600AAF3 RID: 43763 RVA: 0x003FE530 File Offset: 0x003FC730
	[PublicizedFrom(EAccessModifier.Private)]
	public static void FinalizeSession()
	{
		PerformanceProfiler.AggregateMetrics aggregateMetrics = PerformanceProfiler.CalculateAggregateMetrics(PerformanceProfiler.sessionRunMetrics);
		string text = PerformanceProfiler.BuildBasePath(PerformanceProfiler.sessionDirectory);
		string text2 = (string.IsNullOrEmpty(PerformanceProfiler.sessionPrefix) ? "perf_aggregate.csv" : ("perf_aggregate_" + PerformanceProfiler.sessionPrefix + ".csv"));
		PerformanceProfiler.SaveAggregateAnalysis(Path.Combine(text, text2), aggregateMetrics);
		PerformanceProfiler.LogAggregateSummary(aggregateMetrics);
		Action<PerformanceProfiler.AggregateMetrics> onSessionComplete = PerformanceProfiler.OnSessionComplete;
		if (onSessionComplete != null)
		{
			onSessionComplete(aggregateMetrics);
		}
		PerformanceProfiler.isInSession = false;
		PerformanceProfiler.sessionPrefix = null;
		PerformanceProfiler.sessionRunMetrics.Clear();
		Debug.Log("[PerformanceProfiler] Session '" + PerformanceProfiler.sessionDirectory + "' complete.");
	}

	// Token: 0x0600AAF4 RID: 43764 RVA: 0x003FE5CC File Offset: 0x003FC7CC
	[PublicizedFrom(EAccessModifier.Private)]
	public static void CaptureFrameTime()
	{
		if (!PerformanceProfiler.isCapturing)
		{
			return;
		}
		float num = 0f;
		if (PerformanceProfiler.frameTimeRecorder.Valid)
		{
			num = (float)PerformanceProfiler.frameTimeRecorder.LastValue / 1000000f;
		}
		if (num <= 0f)
		{
			num = Time.deltaTime * 1000f;
		}
		if (num <= 0f || num >= 1000f)
		{
			return;
		}
		long currentTextureMemory = (long)Texture.currentTextureMemory;
		World world = GameManager.Instance.World;
		PerformanceProfiler.frameTimeData.Add(num);
		PerformanceProfiler.frameExtraData.Add(new PerformanceProfiler.FrameInfo
		{
			systemTextureMemory = currentTextureMemory,
			systemTextureMemoryDelta = currentTextureMemory - PerformanceProfiler.lastSystemTextureMemory,
			texStreamCurrentMB = Texture.currentTextureMemory / 1048576f,
			texStreamTargetMB = Texture.targetTextureMemory / 1048576f,
			texStreamDesiredMB = Texture.desiredTextureMemory / 1048576f,
			texStreamBudgetMB = (QualitySettings.streamingMipmapsActive ? QualitySettings.streamingMipmapsMemoryBudget : (-1f)),
			gcHeapMemoryMB = (float)GC.GetTotalMemory(false) / 1048576f,
			rssMemoryMB = (float)GetRSS.GetCurrentRSS() / 1024f / 1024f,
			chunkCount = Chunk.InstanceCount,
			displayedChunkObjects = ((world != null) ? world.m_ChunkManager.GetDisplayedChunkGameObjectsCount() : 0),
			enemyCount = GameStats.GetInt(EnumGameStats.EnemyCount),
			entityCount = ((world != null) ? world.Entities.Count : 0),
			entityInstanceCount = Entity.InstanceCount,
			itemCount = EntityItem.ItemInstanceCount,
			timeSinceLevelLoadMin = Time.timeSinceLevelLoad / 60f
		});
		PerformanceProfiler.lastSystemTextureMemory = currentTextureMemory;
		PerformanceProfiler.lastFrameTime = num;
	}

	// Token: 0x0600AAF5 RID: 43765 RVA: 0x003FE774 File Offset: 0x003FC974
	[PublicizedFrom(EAccessModifier.Private)]
	public static float[] CalculateRollingBaseline()
	{
		int count = PerformanceProfiler.frameTimeData.Count;
		float[] array = new float[count];
		List<float> list = new List<float>(61);
		for (int i = 0; i < count; i++)
		{
			int num = Math.Max(0, i - 30);
			int num2 = Math.Min(count - 1, i + 30);
			list.Clear();
			for (int j = num; j <= num2; j++)
			{
				if (j != i)
				{
					list.Add(PerformanceProfiler.frameTimeData[j]);
				}
			}
			list.Sort();
			array[i] = ((list.Count == 0) ? PerformanceProfiler.frameTimeData[i] : list[list.Count / 2]);
		}
		return array;
	}

	// Token: 0x0600AAF6 RID: 43766 RVA: 0x003FE81C File Offset: 0x003FCA1C
	[PublicizedFrom(EAccessModifier.Private)]
	public static List<PerformanceProfiler.SpikeEvent> ExtractSpikeEvents(float[] baseline)
	{
		int count = PerformanceProfiler.frameTimeData.Count;
		bool[] array = new bool[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = baseline[i] > 0f && PerformanceProfiler.frameTimeData[i] > baseline[i] * 2f;
		}
		List<ValueTuple<int, int>> list = new List<ValueTuple<int, int>>();
		int j = 0;
		while (j < count)
		{
			if (!array[j])
			{
				j++;
			}
			else
			{
				int num = j;
				while (j < count && array[j])
				{
					j++;
				}
				list.Add(new ValueTuple<int, int>(num, j - 1));
			}
		}
		for (int k = list.Count - 1; k > 0; k--)
		{
			if (list[k].Item1 - list[k - 1].Item2 - 1 < 3)
			{
				list[k - 1] = new ValueTuple<int, int>(list[k - 1].Item1, list[k].Item2);
				list.RemoveAt(k);
			}
		}
		List<PerformanceProfiler.SpikeEvent> list2 = new List<PerformanceProfiler.SpikeEvent>(list.Count);
		foreach (ValueTuple<int, int> valueTuple in list)
		{
			int item = valueTuple.Item1;
			int item2 = valueTuple.Item2;
			float num2 = 0f;
			float num3 = 0f;
			for (int l = item; l <= item2; l++)
			{
				num2 += PerformanceProfiler.frameTimeData[l];
				if (PerformanceProfiler.frameTimeData[l] > num3)
				{
					num3 = PerformanceProfiler.frameTimeData[l];
				}
			}
			float num4 = 0f;
			int num5 = Math.Max(1, item - 1);
			int num6 = Math.Min(count - 1, item2 + 1);
			for (int m = num5; m <= num6; m++)
			{
				float num7 = PerformanceProfiler.frameExtraData[m - 1].gcHeapMemoryMB - PerformanceProfiler.frameExtraData[m].gcHeapMemoryMB;
				if (num7 > num4)
				{
					num4 = num7;
				}
			}
			list2.Add(new PerformanceProfiler.SpikeEvent
			{
				startFrame = item,
				durationFrames = item2 - item + 1,
				totalDurationMs = num2,
				peakFrameTimeMs = num3,
				baselineFrameTimeMs = baseline[item],
				peakMultiple = ((baseline[item] > 0f) ? (num3 / baseline[item]) : 0f),
				isGcAttributed = (num4 >= 0.5f),
				gcHeapDropMB = ((num4 >= 0.5f) ? num4 : 0f)
			});
		}
		return list2;
	}

	// Token: 0x0600AAF7 RID: 43767 RVA: 0x003FEAD0 File Offset: 0x003FCCD0
	[PublicizedFrom(EAccessModifier.Private)]
	public static List<int> DetectGcCollections()
	{
		List<int> list = new List<int>();
		for (int i = 1; i < PerformanceProfiler.frameExtraData.Count; i++)
		{
			if (PerformanceProfiler.frameExtraData[i - 1].gcHeapMemoryMB - PerformanceProfiler.frameExtraData[i].gcHeapMemoryMB >= 0.5f)
			{
				list.Add(i);
			}
		}
		return list;
	}

	// Token: 0x0600AAF8 RID: 43768 RVA: 0x003FEB2C File Offset: 0x003FCD2C
	[PublicizedFrom(EAccessModifier.Private)]
	public static PerformanceProfiler.PerformanceMetrics CalculateMetrics(float captureDuration)
	{
		PerformanceProfiler.<>c__DisplayClass49_0 CS$<>8__locals1 = new PerformanceProfiler.<>c__DisplayClass49_0();
		CS$<>8__locals1.m = default(PerformanceProfiler.PerformanceMetrics);
		if (PerformanceProfiler.frameTimeData.Count == 0)
		{
			return CS$<>8__locals1.m;
		}
		List<float> list = new List<float>(PerformanceProfiler.frameTimeData);
		list.Sort();
		CS$<>8__locals1.m.totalFramesCaptured = PerformanceProfiler.frameTimeData.Count;
		CS$<>8__locals1.m.captureDurationSeconds = captureDuration;
		CS$<>8__locals1.m.averageFrameTime = PerformanceProfiler.frameTimeData.Average();
		CS$<>8__locals1.m.averageFPS = 1000f / CS$<>8__locals1.m.averageFrameTime;
		CS$<>8__locals1.m.minFrameTime = list[0];
		CS$<>8__locals1.m.maxFrameTime = list[list.Count - 1];
		CS$<>8__locals1.m.fivePercentLow = PerformanceProfiler.GetPercentile(list, 95f);
		CS$<>8__locals1.m.onePercentLow = PerformanceProfiler.GetPercentile(list, 99f);
		CS$<>8__locals1.m.pointOnePercentLow = PerformanceProfiler.GetPercentile(list, 99.9f);
		float num = PerformanceProfiler.frameTimeData.Sum<float>((float f) => (f - CS$<>8__locals1.m.averageFrameTime) * (f - CS$<>8__locals1.m.averageFrameTime));
		CS$<>8__locals1.m.standardDeviation = Mathf.Sqrt(num / (float)CS$<>8__locals1.m.totalFramesCaptured);
		CS$<>8__locals1.m.coefficientOfVariation = CS$<>8__locals1.m.standardDeviation / CS$<>8__locals1.m.averageFrameTime;
		float num2 = 1000f / (float)PerformanceProfiler.targetFramerate;
		float num3 = num2 * 1.2f;
		float num4 = num2 * 1.5f;
		int num5 = 0;
		foreach (float num6 in PerformanceProfiler.frameTimeData)
		{
			if (num6 > num3)
			{
				PerformanceProfiler.<>c__DisplayClass49_0 CS$<>8__locals2 = CS$<>8__locals1;
				CS$<>8__locals2.m.framePacingViolations20 = CS$<>8__locals2.m.framePacingViolations20 + 1;
				num5++;
			}
			else
			{
				num5 = 0;
			}
			if (num6 > num4)
			{
				PerformanceProfiler.<>c__DisplayClass49_0 CS$<>8__locals3 = CS$<>8__locals1;
				CS$<>8__locals3.m.framePacingViolations50 = CS$<>8__locals3.m.framePacingViolations50 + 1;
			}
			CS$<>8__locals1.m.maxConsecutiveBadFrames = Mathf.Max(CS$<>8__locals1.m.maxConsecutiveBadFrames, num5);
		}
		CS$<>8__locals1.m.framePacingViolationPercent20 = (float)CS$<>8__locals1.m.framePacingViolations20 / (float)CS$<>8__locals1.m.totalFramesCaptured * 100f;
		CS$<>8__locals1.m.framePacingViolationPercent50 = (float)CS$<>8__locals1.m.framePacingViolations50 / (float)CS$<>8__locals1.m.totalFramesCaptured * 100f;
		List<PerformanceProfiler.SpikeEvent> list2 = PerformanceProfiler.ExtractSpikeEvents(PerformanceProfiler.CalculateRollingBaseline());
		PerformanceProfiler.lastRunSpikeEvents = list2;
		CS$<>8__locals1.m.spikeEventCount = list2.Count;
		CS$<>8__locals1.m.gcAttributedSpikeCount = list2.Count<PerformanceProfiler.SpikeEvent>((PerformanceProfiler.SpikeEvent s) => s.isGcAttributed);
		CS$<>8__locals1.m.nonGcAttributedSpikeCount = list2.Count<PerformanceProfiler.SpikeEvent>((PerformanceProfiler.SpikeEvent s) => !s.isGcAttributed);
		CS$<>8__locals1.m.gcAttributedSpikePercent = ((list2.Count > 0) ? ((float)CS$<>8__locals1.m.gcAttributedSpikeCount / (float)list2.Count * 100f) : 0f);
		if (list2.Count > 0)
		{
			CS$<>8__locals1.m.meanSpikeDurationMs = list2.Average<PerformanceProfiler.SpikeEvent>((PerformanceProfiler.SpikeEvent s) => s.totalDurationMs);
			CS$<>8__locals1.m.maxSpikeDurationMs = list2.Max<PerformanceProfiler.SpikeEvent>((PerformanceProfiler.SpikeEvent s) => s.totalDurationMs);
			List<PerformanceProfiler.SpikeEvent> list3 = list2.Where<PerformanceProfiler.SpikeEvent>((PerformanceProfiler.SpikeEvent s) => s.isGcAttributed).ToList<PerformanceProfiler.SpikeEvent>();
			List<PerformanceProfiler.SpikeEvent> list4 = list2.Where<PerformanceProfiler.SpikeEvent>((PerformanceProfiler.SpikeEvent s) => !s.isGcAttributed).ToList<PerformanceProfiler.SpikeEvent>();
			PerformanceProfiler.<>c__DisplayClass49_0 CS$<>8__locals4 = CS$<>8__locals1;
			float num7;
			if (list3.Count <= 0)
			{
				num7 = 0f;
			}
			else
			{
				num7 = list3.Average<PerformanceProfiler.SpikeEvent>((PerformanceProfiler.SpikeEvent s) => s.totalDurationMs);
			}
			CS$<>8__locals4.m.meanGcSpikeMs = num7;
			PerformanceProfiler.<>c__DisplayClass49_0 CS$<>8__locals5 = CS$<>8__locals1;
			float num8;
			if (list4.Count <= 0)
			{
				num8 = 0f;
			}
			else
			{
				num8 = list4.Average<PerformanceProfiler.SpikeEvent>((PerformanceProfiler.SpikeEvent s) => s.totalDurationMs);
			}
			CS$<>8__locals5.m.meanNonGcSpikeMs = num8;
		}
		if (list2.Count >= 2)
		{
			float num9 = 0f;
			for (int i = 1; i < list2.Count; i++)
			{
				num9 += (float)(list2[i].startFrame - list2[i - 1].startFrame);
			}
			float num10 = num9 / (float)(list2.Count - 1);
			CS$<>8__locals1.m.meanTimeBetweenSpikesSec = num10 * (captureDuration / (float)CS$<>8__locals1.m.totalFramesCaptured);
		}
		List<int> list5 = PerformanceProfiler.DetectGcCollections();
		CS$<>8__locals1.m.estimatedGcCollectionCount = list5.Count;
		if (list5.Count >= 2)
		{
			float num11 = 0f;
			for (int j = 1; j < list5.Count; j++)
			{
				num11 += (float)(list5[j] - list5[j - 1]);
			}
			float num12 = num11 / (float)(list5.Count - 1);
			CS$<>8__locals1.m.meanGcIntervalSec = num12 * (captureDuration / (float)CS$<>8__locals1.m.totalFramesCaptured);
		}
		return CS$<>8__locals1.m;
	}

	// Token: 0x0600AAF9 RID: 43769 RVA: 0x003FF094 File Offset: 0x003FD294
	[PublicizedFrom(EAccessModifier.Private)]
	public static PerformanceProfiler.AggregateMetrics CalculateAggregateMetrics(List<PerformanceProfiler.PerformanceMetrics> runs)
	{
		PerformanceProfiler.AggregateMetrics agg = default(PerformanceProfiler.AggregateMetrics);
		if (runs.Count == 0)
		{
			return agg;
		}
		agg.runCount = runs.Count;
		agg.meanAverageFrameTime = runs.Average<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.averageFrameTime);
		agg.meanAverageFPS = runs.Average<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.averageFPS);
		agg.meanFivePercentLow = runs.Average<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.fivePercentLow);
		agg.meanOnePercentLow = runs.Average<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.onePercentLow);
		agg.meanPointOnePercentLow = runs.Average<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.pointOnePercentLow);
		agg.meanFramePacingViolationPercent20 = runs.Average<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.framePacingViolationPercent20);
		agg.meanFramePacingViolationPercent50 = runs.Average<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.framePacingViolationPercent50);
		agg.meanMaxConsecutiveBadFrames = (float)runs.Average<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.maxConsecutiveBadFrames);
		agg.meanSpikeEventCount = (float)runs.Average<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.spikeEventCount);
		agg.meanGcAttributedSpikePercent = runs.Average<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.gcAttributedSpikePercent);
		agg.meanTimeBetweenSpikesSec = runs.Average<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.meanTimeBetweenSpikesSec);
		agg.meanEstimatedGcCollectionCount = (float)runs.Average<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.estimatedGcCollectionCount);
		agg.meanGcIntervalSec = runs.Average<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.meanGcIntervalSec);
		agg.totalFramesCaptured = runs.Sum<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.totalFramesCaptured);
		agg.totalCaptureDurationSeconds = runs.Sum<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.captureDurationSeconds);
		agg.bestRunAverageFPS = runs.Max<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.averageFPS);
		agg.worstRunAverageFPS = runs.Min<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => r.averageFPS);
		float num = runs.Sum<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => (r.averageFPS - agg.meanAverageFPS) * (r.averageFPS - agg.meanAverageFPS));
		float num2 = runs.Sum<PerformanceProfiler.PerformanceMetrics>((PerformanceProfiler.PerformanceMetrics r) => (r.onePercentLow - agg.meanOnePercentLow) * (r.onePercentLow - agg.meanOnePercentLow));
		agg.stdDevAverageFPS = Mathf.Sqrt(num / (float)runs.Count);
		agg.stdDevOnePercentLow = Mathf.Sqrt(num2 / (float)runs.Count);
		return agg;
	}

	// Token: 0x0600AAFA RID: 43770 RVA: 0x003FF464 File Offset: 0x003FD664
	[PublicizedFrom(EAccessModifier.Private)]
	public static float GetPercentile(List<float> sorted, float percentile)
	{
		if (sorted.Count == 0)
		{
			return 0f;
		}
		if (sorted.Count == 1)
		{
			return sorted[0];
		}
		float num = percentile / 100f * (float)(sorted.Count - 1);
		int num2 = (int)num;
		float num3 = num - (float)num2;
		if (num2 + 1 >= sorted.Count)
		{
			return sorted[num2];
		}
		return sorted[num2] * (1f - num3) + sorted[num2 + 1] * num3;
	}

	// Token: 0x0600AAFB RID: 43771 RVA: 0x003FF4D8 File Offset: 0x003FD6D8
	[PublicizedFrom(EAccessModifier.Private)]
	public static string BuildBasePath(string directory)
	{
		string text = GameIO.GetPostTerminationAccessiblePath();
		text = text + "PerformanceCaptures/" + directory + "/";
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	// Token: 0x0600AAFC RID: 43772 RVA: 0x003FF510 File Offset: 0x003FD710
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool TryCreateProfilerRecorder()
	{
		foreach (string text in new string[] { "Main Thread", "CPU Frame Time", "Frame Time", "CPU Usage" })
		{
			try
			{
				PerformanceProfiler.frameTimeRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, text, 15, ProfilerRecorderOptions.Default);
				if (PerformanceProfiler.frameTimeRecorder.Valid)
				{
					Debug.Log("[PerformanceProfiler] Using recorder: " + text);
					return true;
				}
				PerformanceProfiler.frameTimeRecorder.Dispose();
			}
			catch
			{
			}
		}
		return false;
	}

	// Token: 0x0600AAFD RID: 43773 RVA: 0x003FF5AC File Offset: 0x003FD7AC
	[PublicizedFrom(EAccessModifier.Private)]
	public static void SaveRawData(string filepath)
	{
		try
		{
			using (StreamWriter streamWriter = new StreamWriter(filepath))
			{
				streamWriter.WriteLine("Frame,FrameTime(ms),SystemTextureMem,SystemTextureMemDelta,TexStreamCurrent(MB),TexStreamTarget(MB),TexStreamDesired(MB),TexStreamBudget(MB),GCHeap(MB),RSS(MB),Chunks,DisplayedCGOs,Enemies,Entities,EntityInstances,Items,TimeSinceLevelLoad(min)");
				for (int i = 0; i < PerformanceProfiler.frameTimeData.Count; i++)
				{
					PerformanceProfiler.FrameInfo frameInfo = PerformanceProfiler.frameExtraData[i];
					streamWriter.WriteLine(string.Concat(new string[]
					{
						string.Format("{0},{1:F3},", i + 1, PerformanceProfiler.frameTimeData[i]),
						string.Format("{0},{1},", frameInfo.systemTextureMemory, frameInfo.systemTextureMemoryDelta),
						string.Format("{0:F2},{1:F2},{2:F2},{3:F2},", new object[] { frameInfo.texStreamCurrentMB, frameInfo.texStreamTargetMB, frameInfo.texStreamDesiredMB, frameInfo.texStreamBudgetMB }),
						string.Format("{0:F2},{1:F2},", frameInfo.gcHeapMemoryMB, frameInfo.rssMemoryMB),
						string.Format("{0},{1},", frameInfo.chunkCount, frameInfo.displayedChunkObjects),
						string.Format("{0},{1},{2},{3},", new object[] { frameInfo.enemyCount, frameInfo.entityCount, frameInfo.entityInstanceCount, frameInfo.itemCount }),
						string.Format("{0:F4}", frameInfo.timeSinceLevelLoadMin)
					}));
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[PerformanceProfiler] Failed to save raw data: " + ex.Message);
		}
	}

	// Token: 0x0600AAFE RID: 43774 RVA: 0x003FF79C File Offset: 0x003FD99C
	[PublicizedFrom(EAccessModifier.Private)]
	public static void SaveSpikeEvents(string filepath, List<PerformanceProfiler.SpikeEvent> spikes)
	{
		try
		{
			using (StreamWriter streamWriter = new StreamWriter(filepath))
			{
				streamWriter.WriteLine("SpikeIndex,StartFrame,DurationFrames,TotalDurationMs,PeakFrameTimeMs,BaselineFrameTimeMs,PeakMultiple,IsGcAttributed,GcHeapDropMB");
				for (int i = 0; i < spikes.Count; i++)
				{
					PerformanceProfiler.SpikeEvent spikeEvent = spikes[i];
					streamWriter.WriteLine(string.Format("{0},{1},{2},{3:F3},", new object[]
					{
						i + 1,
						spikeEvent.startFrame,
						spikeEvent.durationFrames,
						spikeEvent.totalDurationMs
					}) + string.Format("{0:F3},{1:F3},{2:F2},", spikeEvent.peakFrameTimeMs, spikeEvent.baselineFrameTimeMs, spikeEvent.peakMultiple) + string.Format("{0},{1:F3}", spikeEvent.isGcAttributed, spikeEvent.gcHeapDropMB));
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[PerformanceProfiler] Failed to save spike data: " + ex.Message);
		}
	}

	// Token: 0x0600AAFF RID: 43775 RVA: 0x003FF8B8 File Offset: 0x003FDAB8
	[PublicizedFrom(EAccessModifier.Private)]
	public static void SaveMemorySnapshot(string filepath)
	{
		if (PerformanceProfiler.memoryProfiler == null)
		{
			return;
		}
		try
		{
			string lastValueCsv = PerformanceProfiler.memoryProfiler.GetLastValueCsv();
			using (StreamWriter streamWriter = new StreamWriter(filepath))
			{
				streamWriter.WriteLine("Snapshot," + PerformanceProfiler.memoryProfiler.GetCsvHeader());
				if (PerformanceProfiler.memorySnapshotStart != null)
				{
					streamWriter.WriteLine("Before," + PerformanceProfiler.memorySnapshotStart);
				}
				streamWriter.WriteLine("After," + lastValueCsv);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[PerformanceProfiler] Failed to save memory snapshot: " + ex.Message);
		}
	}

	// Token: 0x0600AB00 RID: 43776 RVA: 0x003FF96C File Offset: 0x003FDB6C
	[PublicizedFrom(EAccessModifier.Private)]
	public static void SaveAnalysis(string filepath, PerformanceProfiler.PerformanceMetrics m)
	{
		try
		{
			using (StreamWriter streamWriter = new StreamWriter(filepath))
			{
				streamWriter.WriteLine("Metric,Value");
				streamWriter.WriteLine(string.Format("AverageFrameTime(ms),{0:F3}", m.averageFrameTime));
				streamWriter.WriteLine(string.Format("AverageFPS,{0:F2}", m.averageFPS));
				streamWriter.WriteLine(string.Format("MinFrameTime(ms),{0:F3}", m.minFrameTime));
				streamWriter.WriteLine(string.Format("MaxFrameTime(ms),{0:F3}", m.maxFrameTime));
				streamWriter.WriteLine(string.Format("5%Low(ms),{0:F3}", m.fivePercentLow));
				streamWriter.WriteLine(string.Format("1%Low(ms),{0:F3}", m.onePercentLow));
				streamWriter.WriteLine(string.Format("0.1%Low(ms),{0:F3}", m.pointOnePercentLow));
				streamWriter.WriteLine(string.Format("StandardDeviation(ms),{0:F3}", m.standardDeviation));
				streamWriter.WriteLine(string.Format("CoefficientOfVariation,{0:F4}", m.coefficientOfVariation));
				streamWriter.WriteLine(string.Format("FramePacingViolations(>20%),{0}", m.framePacingViolations20));
				streamWriter.WriteLine(string.Format("FramePacingViolations(>50%),{0}", m.framePacingViolations50));
				streamWriter.WriteLine(string.Format("FramePacingViolationPercent(>20%),{0:F2}", m.framePacingViolationPercent20));
				streamWriter.WriteLine(string.Format("FramePacingViolationPercent(>50%),{0:F2}", m.framePacingViolationPercent50));
				streamWriter.WriteLine(string.Format("MaxConsecutiveBadFrames,{0}", m.maxConsecutiveBadFrames));
				streamWriter.WriteLine(string.Format("SpikeEventCount,{0}", m.spikeEventCount));
				streamWriter.WriteLine(string.Format("GcAttributedSpikeCount,{0}", m.gcAttributedSpikeCount));
				streamWriter.WriteLine(string.Format("NonGcAttributedSpikeCount,{0}", m.nonGcAttributedSpikeCount));
				streamWriter.WriteLine(string.Format("GcAttributedSpikePercent,{0:F1}", m.gcAttributedSpikePercent));
				streamWriter.WriteLine(string.Format("MeanSpikeDurationMs,{0:F3}", m.meanSpikeDurationMs));
				streamWriter.WriteLine(string.Format("MaxSpikeDurationMs,{0:F3}", m.maxSpikeDurationMs));
				streamWriter.WriteLine(string.Format("MeanTimeBetweenSpikesSec,{0:F2}", m.meanTimeBetweenSpikesSec));
				streamWriter.WriteLine(string.Format("MeanGcSpikeMs,{0:F3}", m.meanGcSpikeMs));
				streamWriter.WriteLine(string.Format("MeanNonGcSpikeMs,{0:F3}", m.meanNonGcSpikeMs));
				streamWriter.WriteLine(string.Format("EstimatedGcCollectionCount,{0}", m.estimatedGcCollectionCount));
				streamWriter.WriteLine(string.Format("MeanGcIntervalSec,{0:F2}", m.meanGcIntervalSec));
				streamWriter.WriteLine(string.Format("TargetFramerate,{0}", PerformanceProfiler.targetFramerate));
				streamWriter.WriteLine(string.Format("TotalFramesCaptured,{0}", m.totalFramesCaptured));
				streamWriter.WriteLine(string.Format("CaptureDuration(s),{0:F2}", m.captureDurationSeconds));
				streamWriter.WriteLine(string.Format("[Config]SpikeBaselineHalfWindow,{0}", 30));
				streamWriter.WriteLine(string.Format("[Config]SpikeThresholdMultiplier,{0}", 2f));
				streamWriter.WriteLine(string.Format("[Config]SpikeMergeGapFrames,{0}", 3));
				streamWriter.WriteLine(string.Format("[Config]GcAttributionHeapDropMB,{0}", 0.5f));
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[PerformanceProfiler] Failed to save analysis: " + ex.Message);
		}
	}

	// Token: 0x0600AB01 RID: 43777 RVA: 0x003FFD3C File Offset: 0x003FDF3C
	[PublicizedFrom(EAccessModifier.Private)]
	public static void SaveAggregateAnalysis(string filepath, PerformanceProfiler.AggregateMetrics agg)
	{
		try
		{
			using (StreamWriter streamWriter = new StreamWriter(filepath))
			{
				streamWriter.WriteLine("Metric,Value");
				streamWriter.WriteLine(string.Format("RunCount,{0}", agg.runCount));
				streamWriter.WriteLine(string.Format("MeanAverageFrameTime(ms),{0:F3}", agg.meanAverageFrameTime));
				streamWriter.WriteLine(string.Format("MeanAverageFPS,{0:F2}", agg.meanAverageFPS));
				streamWriter.WriteLine(string.Format("StdDevAverageFPS,{0:F3}", agg.stdDevAverageFPS));
				streamWriter.WriteLine(string.Format("MeanFivePercentLow(ms),{0:F3}", agg.meanFivePercentLow));
				streamWriter.WriteLine(string.Format("MeanOnePercentLow(ms),{0:F3}", agg.meanOnePercentLow));
				streamWriter.WriteLine(string.Format("StdDevOnePercentLow(ms),{0:F3}", agg.stdDevOnePercentLow));
				streamWriter.WriteLine(string.Format("MeanPointOnePercentLow(ms),{0:F3}", agg.meanPointOnePercentLow));
				streamWriter.WriteLine(string.Format("BestRunAverageFPS,{0:F2}", agg.bestRunAverageFPS));
				streamWriter.WriteLine(string.Format("WorstRunAverageFPS,{0:F2}", agg.worstRunAverageFPS));
				streamWriter.WriteLine(string.Format("MeanFramePacingViolationPercent(>20%),{0:F2}", agg.meanFramePacingViolationPercent20));
				streamWriter.WriteLine(string.Format("MeanFramePacingViolationPercent(>50%),{0:F2}", agg.meanFramePacingViolationPercent50));
				streamWriter.WriteLine(string.Format("MeanMaxConsecutiveBadFrames,{0:F1}", agg.meanMaxConsecutiveBadFrames));
				streamWriter.WriteLine(string.Format("MeanSpikeEventCount,{0:F1}", agg.meanSpikeEventCount));
				streamWriter.WriteLine(string.Format("MeanGcAttributedSpikePercent,{0:F1}", agg.meanGcAttributedSpikePercent));
				streamWriter.WriteLine(string.Format("MeanTimeBetweenSpikesSec,{0:F2}", agg.meanTimeBetweenSpikesSec));
				streamWriter.WriteLine(string.Format("MeanEstimatedGcCollectionCount,{0:F1}", agg.meanEstimatedGcCollectionCount));
				streamWriter.WriteLine(string.Format("MeanGcIntervalSec,{0:F2}", agg.meanGcIntervalSec));
				streamWriter.WriteLine(string.Format("TotalFramesCaptured,{0}", agg.totalFramesCaptured));
				streamWriter.WriteLine(string.Format("TotalCaptureDuration(s),{0:F2}", agg.totalCaptureDurationSeconds));
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[PerformanceProfiler] Failed to save aggregate: " + ex.Message);
		}
	}

	// Token: 0x0600AB02 RID: 43778 RVA: 0x003FFFD4 File Offset: 0x003FE1D4
	[PublicizedFrom(EAccessModifier.Private)]
	public static void LogSummary(PerformanceProfiler.PerformanceMetrics m)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("=== Performance Run Summary ===");
		stringBuilder.AppendLine(string.Format("  Average    : {0:F2}ms  ({1:F1} FPS)", m.averageFrameTime, m.averageFPS));
		stringBuilder.AppendLine(string.Format("  5% Low     : {0:F2}ms  ({1:F1} FPS)", m.fivePercentLow, 1000f / m.fivePercentLow));
		stringBuilder.AppendLine(string.Format("  1% Low     : {0:F2}ms  ({1:F1} FPS)", m.onePercentLow, 1000f / m.onePercentLow));
		stringBuilder.AppendLine(string.Format("  0.1% Low   : {0:F2}ms  ({1:F1} FPS)", m.pointOnePercentLow, 1000f / m.pointOnePercentLow));
		stringBuilder.AppendLine(string.Format("  Range      : {0:F2}ms – {1:F2}ms", m.minFrameTime, m.maxFrameTime));
		stringBuilder.AppendLine(string.Format("  Std Dev    : {0:F2}ms  (CV: {1:F3})", m.standardDeviation, m.coefficientOfVariation));
		stringBuilder.AppendLine(string.Format("  Pacing     : {0:F1}% frames >20% over target, max {1} consecutive", m.framePacingViolationPercent20, m.maxConsecutiveBadFrames));
		stringBuilder.AppendLine(string.Format("  Spikes     : {0} events  |  GC-attributed: {1} ({2:F0}%)  |  other: {3}", new object[] { m.spikeEventCount, m.gcAttributedSpikeCount, m.gcAttributedSpikePercent, m.nonGcAttributedSpikeCount }));
		if (m.spikeEventCount > 0)
		{
			stringBuilder.AppendLine(string.Format("  Spike dur  : mean {0:F1}ms  max {1:F1}ms", m.meanSpikeDurationMs, m.maxSpikeDurationMs) + ((m.spikeEventCount >= 2) ? string.Format("  every {0:F1}s", m.meanTimeBetweenSpikesSec) : ""));
			if (m.gcAttributedSpikeCount > 0)
			{
				stringBuilder.AppendLine(string.Format("  GC spikes  : mean {0:F1}ms  interval {1:F1}s  ({2} est. collections)", m.meanGcSpikeMs, m.meanGcIntervalSec, m.estimatedGcCollectionCount));
			}
			if (m.nonGcAttributedSpikeCount > 0)
			{
				stringBuilder.AppendLine(string.Format("  Other spike: mean {0:F1}ms", m.meanNonGcSpikeMs));
			}
		}
		Debug.Log(stringBuilder.ToString());
	}

	// Token: 0x0600AB03 RID: 43779 RVA: 0x00400230 File Offset: 0x003FE430
	[PublicizedFrom(EAccessModifier.Private)]
	public static void LogAggregateSummary(PerformanceProfiler.AggregateMetrics agg)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format("=== Session Aggregate Summary ({0} runs) ===", agg.runCount));
		stringBuilder.AppendLine(string.Format("  Mean FPS          : {0:F1}  (±{1:F2})", agg.meanAverageFPS, agg.stdDevAverageFPS));
		stringBuilder.AppendLine(string.Format("  Mean 1% Low       : {0:F2}ms  (±{1:F2})", agg.meanOnePercentLow, agg.stdDevOnePercentLow));
		stringBuilder.AppendLine(string.Format("  Best / Worst      : {0:F1} FPS / {1:F1} FPS", agg.bestRunAverageFPS, agg.worstRunAverageFPS));
		stringBuilder.AppendLine(string.Format("  Mean spikes/run   : {0:F1}  |  GC-attributed: {1:F0}%", agg.meanSpikeEventCount, agg.meanGcAttributedSpikePercent));
		stringBuilder.AppendLine(string.Format("  Mean spike freq   : every {0:F1}s", agg.meanTimeBetweenSpikesSec));
		stringBuilder.AppendLine(string.Format("  Mean GC interval  : {0:F1}s  ({1:F1} collections/run)", agg.meanGcIntervalSec, agg.meanEstimatedGcCollectionCount));
		stringBuilder.AppendLine(string.Format("  Mean pacing       : {0:F1}% frames >20% over target", agg.meanFramePacingViolationPercent20));
		stringBuilder.AppendLine(string.Format("  Total frames      : {0}  over {1:F1}s", agg.totalFramesCaptured, agg.totalCaptureDurationSeconds));
		Debug.Log(stringBuilder.ToString());
	}

	// Token: 0x04007E94 RID: 32404
	[PublicizedFrom(EAccessModifier.Private)]
	public const int SpikeBaselineHalfWindow = 30;

	// Token: 0x04007E95 RID: 32405
	[PublicizedFrom(EAccessModifier.Private)]
	public const float SpikeThresholdMultiplier = 2f;

	// Token: 0x04007E96 RID: 32406
	[PublicizedFrom(EAccessModifier.Private)]
	public const int SpikeMergeGapFrames = 3;

	// Token: 0x04007E97 RID: 32407
	[PublicizedFrom(EAccessModifier.Private)]
	public const float GcAttributionHeapDropMB = 0.5f;

	// Token: 0x04007E98 RID: 32408
	[PublicizedFrom(EAccessModifier.Private)]
	public const int GcAttributionWindowFrames = 1;

	// Token: 0x04007E9B RID: 32411
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool isCapturing = false;

	// Token: 0x04007E9C RID: 32412
	[PublicizedFrom(EAccessModifier.Private)]
	public static string profilePrefix = null;

	// Token: 0x04007E9D RID: 32413
	[PublicizedFrom(EAccessModifier.Private)]
	public static List<float> frameTimeData = new List<float>();

	// Token: 0x04007E9E RID: 32414
	[PublicizedFrom(EAccessModifier.Private)]
	public static List<PerformanceProfiler.FrameInfo> frameExtraData = new List<PerformanceProfiler.FrameInfo>();

	// Token: 0x04007E9F RID: 32415
	[PublicizedFrom(EAccessModifier.Private)]
	public static ProfilerRecorder frameTimeRecorder;

	// Token: 0x04007EA0 RID: 32416
	[PublicizedFrom(EAccessModifier.Private)]
	public static DateTime captureStartTime;

	// Token: 0x04007EA1 RID: 32417
	[PublicizedFrom(EAccessModifier.Private)]
	public static int targetFramerate = 30;

	// Token: 0x04007EA2 RID: 32418
	[PublicizedFrom(EAccessModifier.Private)]
	public static float lastFrameTime = 0f;

	// Token: 0x04007EA3 RID: 32419
	[PublicizedFrom(EAccessModifier.Private)]
	public static PerformanceProfiler.FrameTimeCapture captureComponent;

	// Token: 0x04007EA4 RID: 32420
	[PublicizedFrom(EAccessModifier.Private)]
	public static string captureDirectory;

	// Token: 0x04007EA5 RID: 32421
	[PublicizedFrom(EAccessModifier.Private)]
	public static ProfilingMetricCapture memoryProfiler;

	// Token: 0x04007EA6 RID: 32422
	[PublicizedFrom(EAccessModifier.Private)]
	public static string memorySnapshotStart;

	// Token: 0x04007EA7 RID: 32423
	[PublicizedFrom(EAccessModifier.Private)]
	public static List<PerformanceProfiler.SpikeEvent> lastRunSpikeEvents = new List<PerformanceProfiler.SpikeEvent>();

	// Token: 0x04007EA8 RID: 32424
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool isInSession = false;

	// Token: 0x04007EA9 RID: 32425
	[PublicizedFrom(EAccessModifier.Private)]
	public static int sessionRunTarget = 0;

	// Token: 0x04007EAA RID: 32426
	[PublicizedFrom(EAccessModifier.Private)]
	public static int sessionRunsCompleted = 0;

	// Token: 0x04007EAB RID: 32427
	[PublicizedFrom(EAccessModifier.Private)]
	public static List<PerformanceProfiler.PerformanceMetrics> sessionRunMetrics = new List<PerformanceProfiler.PerformanceMetrics>();

	// Token: 0x04007EAC RID: 32428
	[PublicizedFrom(EAccessModifier.Private)]
	public static string sessionDirectory = null;

	// Token: 0x04007EAD RID: 32429
	[PublicizedFrom(EAccessModifier.Private)]
	public static string sessionPrefix = null;

	// Token: 0x04007EAE RID: 32430
	[PublicizedFrom(EAccessModifier.Private)]
	public static long lastSystemTextureMemory = 0L;

	// Token: 0x0200154B RID: 5451
	public struct FrameInfo
	{
		// Token: 0x04007EAF RID: 32431
		public long systemTextureMemory;

		// Token: 0x04007EB0 RID: 32432
		public long systemTextureMemoryDelta;

		// Token: 0x04007EB1 RID: 32433
		public float texStreamCurrentMB;

		// Token: 0x04007EB2 RID: 32434
		public float texStreamTargetMB;

		// Token: 0x04007EB3 RID: 32435
		public float texStreamDesiredMB;

		// Token: 0x04007EB4 RID: 32436
		public float texStreamBudgetMB;

		// Token: 0x04007EB5 RID: 32437
		public float gcHeapMemoryMB;

		// Token: 0x04007EB6 RID: 32438
		public float rssMemoryMB;

		// Token: 0x04007EB7 RID: 32439
		public int chunkCount;

		// Token: 0x04007EB8 RID: 32440
		public int displayedChunkObjects;

		// Token: 0x04007EB9 RID: 32441
		public int enemyCount;

		// Token: 0x04007EBA RID: 32442
		public int entityCount;

		// Token: 0x04007EBB RID: 32443
		public int entityInstanceCount;

		// Token: 0x04007EBC RID: 32444
		public int itemCount;

		// Token: 0x04007EBD RID: 32445
		public float timeSinceLevelLoadMin;
	}

	// Token: 0x0200154C RID: 5452
	public struct SpikeEvent
	{
		// Token: 0x04007EBE RID: 32446
		public int startFrame;

		// Token: 0x04007EBF RID: 32447
		public int durationFrames;

		// Token: 0x04007EC0 RID: 32448
		public float totalDurationMs;

		// Token: 0x04007EC1 RID: 32449
		public float peakFrameTimeMs;

		// Token: 0x04007EC2 RID: 32450
		public float baselineFrameTimeMs;

		// Token: 0x04007EC3 RID: 32451
		public float peakMultiple;

		// Token: 0x04007EC4 RID: 32452
		public bool isGcAttributed;

		// Token: 0x04007EC5 RID: 32453
		public float gcHeapDropMB;
	}

	// Token: 0x0200154D RID: 5453
	public struct PerformanceMetrics
	{
		// Token: 0x04007EC6 RID: 32454
		public float averageFrameTime;

		// Token: 0x04007EC7 RID: 32455
		public float averageFPS;

		// Token: 0x04007EC8 RID: 32456
		public float onePercentLow;

		// Token: 0x04007EC9 RID: 32457
		public float pointOnePercentLow;

		// Token: 0x04007ECA RID: 32458
		public float fivePercentLow;

		// Token: 0x04007ECB RID: 32459
		public float maxFrameTime;

		// Token: 0x04007ECC RID: 32460
		public float minFrameTime;

		// Token: 0x04007ECD RID: 32461
		public float standardDeviation;

		// Token: 0x04007ECE RID: 32462
		public float coefficientOfVariation;

		// Token: 0x04007ECF RID: 32463
		public int framePacingViolations20;

		// Token: 0x04007ED0 RID: 32464
		public int framePacingViolations50;

		// Token: 0x04007ED1 RID: 32465
		public float framePacingViolationPercent20;

		// Token: 0x04007ED2 RID: 32466
		public float framePacingViolationPercent50;

		// Token: 0x04007ED3 RID: 32467
		public int maxConsecutiveBadFrames;

		// Token: 0x04007ED4 RID: 32468
		public int spikeEventCount;

		// Token: 0x04007ED5 RID: 32469
		public int gcAttributedSpikeCount;

		// Token: 0x04007ED6 RID: 32470
		public int nonGcAttributedSpikeCount;

		// Token: 0x04007ED7 RID: 32471
		public float gcAttributedSpikePercent;

		// Token: 0x04007ED8 RID: 32472
		public float meanSpikeDurationMs;

		// Token: 0x04007ED9 RID: 32473
		public float maxSpikeDurationMs;

		// Token: 0x04007EDA RID: 32474
		public float meanTimeBetweenSpikesSec;

		// Token: 0x04007EDB RID: 32475
		public float meanGcSpikeMs;

		// Token: 0x04007EDC RID: 32476
		public float meanNonGcSpikeMs;

		// Token: 0x04007EDD RID: 32477
		public int estimatedGcCollectionCount;

		// Token: 0x04007EDE RID: 32478
		public float meanGcIntervalSec;

		// Token: 0x04007EDF RID: 32479
		public int totalFramesCaptured;

		// Token: 0x04007EE0 RID: 32480
		public float captureDurationSeconds;
	}

	// Token: 0x0200154E RID: 5454
	public struct AggregateMetrics
	{
		// Token: 0x04007EE1 RID: 32481
		public int runCount;

		// Token: 0x04007EE2 RID: 32482
		public float meanAverageFrameTime;

		// Token: 0x04007EE3 RID: 32483
		public float meanAverageFPS;

		// Token: 0x04007EE4 RID: 32484
		public float stdDevAverageFPS;

		// Token: 0x04007EE5 RID: 32485
		public float meanOnePercentLow;

		// Token: 0x04007EE6 RID: 32486
		public float stdDevOnePercentLow;

		// Token: 0x04007EE7 RID: 32487
		public float meanPointOnePercentLow;

		// Token: 0x04007EE8 RID: 32488
		public float meanFivePercentLow;

		// Token: 0x04007EE9 RID: 32489
		public float meanFramePacingViolationPercent20;

		// Token: 0x04007EEA RID: 32490
		public float meanFramePacingViolationPercent50;

		// Token: 0x04007EEB RID: 32491
		public float meanMaxConsecutiveBadFrames;

		// Token: 0x04007EEC RID: 32492
		public float meanSpikeEventCount;

		// Token: 0x04007EED RID: 32493
		public float meanGcAttributedSpikePercent;

		// Token: 0x04007EEE RID: 32494
		public float meanTimeBetweenSpikesSec;

		// Token: 0x04007EEF RID: 32495
		public float meanEstimatedGcCollectionCount;

		// Token: 0x04007EF0 RID: 32496
		public float meanGcIntervalSec;

		// Token: 0x04007EF1 RID: 32497
		public float bestRunAverageFPS;

		// Token: 0x04007EF2 RID: 32498
		public float worstRunAverageFPS;

		// Token: 0x04007EF3 RID: 32499
		public int totalFramesCaptured;

		// Token: 0x04007EF4 RID: 32500
		public float totalCaptureDurationSeconds;
	}

	// Token: 0x0200154F RID: 5455
	[PublicizedFrom(EAccessModifier.Private)]
	public class FrameTimeCapture : MonoBehaviour
	{
		// Token: 0x0600AB05 RID: 43781 RVA: 0x00400404 File Offset: 0x003FE604
		[PublicizedFrom(EAccessModifier.Private)]
		public void LateUpdate()
		{
			if (!PerformanceProfiler.isCapturing)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			if (PerformanceProfiler.memorySnapshotStart == null)
			{
				this.lateUpdatesSeen++;
				if (this.lateUpdatesSeen == 2 && PerformanceProfiler.memoryProfiler != null)
				{
					PerformanceProfiler.memorySnapshotStart = PerformanceProfiler.memoryProfiler.GetLastValueCsv();
				}
			}
			PerformanceProfiler.CaptureFrameTime();
		}

		// Token: 0x04007EF5 RID: 32501
		[PublicizedFrom(EAccessModifier.Private)]
		[NonSerialized]
		public int lateUpdatesSeen;
	}
}
