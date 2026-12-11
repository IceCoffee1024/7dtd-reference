using System;
using System.Collections.Generic;
using PrefabVolumes;

// Token: 0x02000939 RID: 2361
public class PrefabData
{
	// Token: 0x060043F6 RID: 17398 RVA: 0x001AA718 File Offset: 0x001A8918
	public PrefabData(PathAbstractions.AbstractedLocation _location)
	{
		this.POIMarkers = new PrefabMarkerVolumeList(null);
		this.location = _location;
		this.Name = _location.Name.ToLower();
	}

	// Token: 0x060043F7 RID: 17399 RVA: 0x001AA768 File Offset: 0x001A8968
	public bool Init(DynamicProperties properties)
	{
		this.size = new Vector3i(-1, -1, -1);
		properties.ParseVec("PrefabSize", ref this.size);
		if (this.size.x < 0 || this.size.y < 0 || this.size.z < 0)
		{
			Log.Error("PrefabData " + this.Name + " PrefabSize error");
			return false;
		}
		this.POIMarkers.ReadFromProperties(properties);
		this.rotationToFaceNorth = (byte)properties.GetInt("RotationToFaceNorth");
		if (properties.Values.ContainsKey("Tags"))
		{
			this.Tags = FastTags<TagGroup.Poi>.Parse(properties.Values["Tags"].Replace(" ", ""));
		}
		if (properties.Values.ContainsKey("ThemeTags"))
		{
			this.ThemeTags = FastTags<TagGroup.Poi>.Parse(properties.Values["ThemeTags"].Replace(" ", ""));
		}
		properties.ParseInt("ThemeRepeatDistance", ref this.ThemeRepeatDistance);
		properties.ParseInt("DuplicateRepeatDistance", ref this.DuplicateRepeatDistance);
		if (properties.Classes.ContainsKey("Stats"))
		{
			WorldStats worldStats = WorldStats.FromProperties(properties.Classes["Stats"]);
			if (worldStats != null)
			{
				this.DensityScore = (float)((worldStats.TotalVertices + 50000) / 100000);
			}
		}
		this.yOffset = properties.GetInt("YOffset");
		properties.ParseInt("DifficultyTier", ref this.DifficultyTier);
		return true;
	}

	// Token: 0x060043F8 RID: 17400 RVA: 0x001AA8FC File Offset: 0x001A8AFC
	public List<Marker> RotatePOIMarkers(bool _bLeft, int _rotCount)
	{
		Vector3i vector3i = this.size;
		List<Marker> list = new List<Marker>(this.POIMarkers.Count);
		for (int i = 0; i < this.POIMarkers.Count; i++)
		{
			list.Add(this.POIMarkers[i].CloneGeneric());
		}
		for (int j = 0; j < _rotCount; j++)
		{
			for (int k = 0; k < list.Count; k++)
			{
				list[k].RotateY(_bLeft, vector3i);
			}
			MathUtils.Swap(ref vector3i.x, ref vector3i.z);
		}
		return list;
	}

	// Token: 0x060043F9 RID: 17401 RVA: 0x001AA994 File Offset: 0x001A8B94
	public static PrefabData LoadPrefabData(PathAbstractions.AbstractedLocation _location)
	{
		if (!SdFile.Exists(_location.FullPathNoExtension + ".xml"))
		{
			return null;
		}
		DynamicProperties dynamicProperties = new DynamicProperties();
		if (!dynamicProperties.Load(_location.Folder, _location.Name))
		{
			return null;
		}
		PrefabData prefabData = new PrefabData(_location);
		if (!prefabData.Init(dynamicProperties))
		{
			return null;
		}
		return prefabData;
	}

	// Token: 0x04003712 RID: 14098
	public const int ThemeRepeatDistanceDefault = 300;

	// Token: 0x04003713 RID: 14099
	public const int DuplicateRepeatDistanceDefault = 1000;

	// Token: 0x04003714 RID: 14100
	public Vector3i size;

	// Token: 0x04003715 RID: 14101
	public readonly string Name;

	// Token: 0x04003716 RID: 14102
	public FastTags<TagGroup.Poi> Tags;

	// Token: 0x04003717 RID: 14103
	public FastTags<TagGroup.Poi> ThemeTags;

	// Token: 0x04003718 RID: 14104
	public int ThemeRepeatDistance = 300;

	// Token: 0x04003719 RID: 14105
	public int DuplicateRepeatDistance = 1000;

	// Token: 0x0400371A RID: 14106
	public byte rotationToFaceNorth;

	// Token: 0x0400371B RID: 14107
	public float DensityScore;

	// Token: 0x0400371C RID: 14108
	public int DifficultyTier;

	// Token: 0x0400371D RID: 14109
	public int yOffset;

	// Token: 0x0400371E RID: 14110
	public PathAbstractions.AbstractedLocation location;

	// Token: 0x0400371F RID: 14111
	public readonly PrefabMarkerVolumeList POIMarkers;
}
