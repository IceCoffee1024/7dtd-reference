using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace WorldGenerationEngineFinal
{
	// Token: 0x020017A8 RID: 6056
	public class Township
	{
		// Token: 0x0600BBCE RID: 48078 RVA: 0x00457A44 File Offset: 0x00455C44
		public Township(WorldBuilder _worldBuilder, TownshipData _townshipData)
		{
			this.worldBuilder = _worldBuilder;
			this.townshipData = _townshipData;
		}

		// Token: 0x0600BBCF RID: 48079 RVA: 0x00457A9C File Offset: 0x00455C9C
		public void Cleanup()
		{
			GameRandomManager.Instance.FreeGameRandom(this.rand);
		}

		// Token: 0x1700177A RID: 6010
		// (get) Token: 0x0600BBD0 RID: 48080 RVA: 0x00457AAE File Offset: 0x00455CAE
		public TownshipData Data
		{
			get
			{
				return this.townshipData;
			}
		}

		// Token: 0x0600BBD1 RID: 48081 RVA: 0x00457AB6 File Offset: 0x00455CB6
		public string GetTypeName()
		{
			return this.townshipData.Name;
		}

		// Token: 0x0600BBD2 RID: 48082 RVA: 0x00457AC3 File Offset: 0x00455CC3
		public bool IsBig()
		{
			return this.townshipData.Name == "citybig";
		}

		// Token: 0x0600BBD3 RID: 48083 RVA: 0x00457ADA File Offset: 0x00455CDA
		public bool IsRoadside()
		{
			return this.townshipData.Category == TownshipData.eCategory.Roadside;
		}

		// Token: 0x0600BBD4 RID: 48084 RVA: 0x00457AEA File Offset: 0x00455CEA
		public bool IsRural()
		{
			return this.townshipData.Category == TownshipData.eCategory.Rural;
		}

		// Token: 0x0600BBD5 RID: 48085 RVA: 0x00457AFA File Offset: 0x00455CFA
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool IsWilderness()
		{
			return this.townshipData.Category == TownshipData.eCategory.Wilderness;
		}

		// Token: 0x0600BBD6 RID: 48086 RVA: 0x00457B0A File Offset: 0x00455D0A
		public void SortGatewaysClockwise()
		{
			this.Gateways.Sort(delegate(StreetTile _t1, StreetTile _t2)
			{
				float num = Mathf.Atan2((float)(_t1.GridPosition.y - this.GridCenter.y), (float)(_t1.GridPosition.x - this.GridCenter.x));
				float num2 = Mathf.Atan2((float)(_t2.GridPosition.y - this.GridCenter.y), (float)(_t2.GridPosition.x - this.GridCenter.x));
				return num.CompareTo(num2);
			});
		}

		// Token: 0x0600BBD7 RID: 48087 RVA: 0x00457B24 File Offset: 0x00455D24
		public void CleanupStreets()
		{
			if (this.Streets == null || this.Streets.Count == 0)
			{
				Log.Error("CleanupStreets none!");
				return;
			}
			this.rand = GameRandomManager.Instance.CreateGameRandom(this.worldBuilder.Seed + this.ID + this.Streets.Count);
			int num = int.MaxValue;
			int num2 = int.MaxValue;
			int num3 = int.MinValue;
			int num4 = int.MinValue;
			foreach (StreetTile streetTile in this.Streets.Values)
			{
				num = Utils.FastMin(num, streetTile.WorldPosition.x);
				num2 = Utils.FastMin(num2, streetTile.WorldPosition.y);
				num3 = Utils.FastMax(num3, streetTile.WorldPositionMax.x);
				num4 = Utils.FastMax(num4, streetTile.WorldPositionMax.y);
			}
			this.Area = new Rect((float)num, (float)num2, (float)(num3 - num), (float)(num4 - num2));
			this.BufferArea = new Rect(this.Area.xMin - 150f, this.Area.yMin - 150f, this.Area.width + 300f, this.Area.height + 300f);
		}

		// Token: 0x0600BBD8 RID: 48088 RVA: 0x00457C90 File Offset: 0x00455E90
		public void SpawnPrefabs()
		{
			foreach (StreetTile streetTile in this.Streets.Values)
			{
				if (streetTile == null)
				{
					Log.Error("WorldTileData is null, this shouldn't happen!");
				}
				else
				{
					streetTile.SpawnPrefabs();
				}
			}
			this.Prefabs.Clear();
		}

		// Token: 0x0600BBD9 RID: 48089 RVA: 0x00457D04 File Offset: 0x00455F04
		public StreetTile CalcCenterStreetTile()
		{
			if (this.centerMostTile != null)
			{
				return this.centerMostTile;
			}
			Vector2i vector2i = Vector2i.zero;
			foreach (StreetTile streetTile in this.Streets.Values)
			{
				vector2i += streetTile.GridPosition;
			}
			vector2i /= this.Streets.Count;
			int num = int.MaxValue;
			StreetTile streetTile2 = null;
			foreach (StreetTile streetTile3 in this.Streets.Values)
			{
				int num2 = Vector2i.DistanceSqrInt(vector2i, streetTile3.GridPosition);
				if (num2 < num)
				{
					num = num2;
					streetTile2 = streetTile3;
				}
			}
			this.centerMostTile = streetTile2;
			float num3 = 0f;
			Vector2i worldPositionCenter = this.centerMostTile.WorldPositionCenter;
			for (int i = -50; i <= 50; i += 50)
			{
				Vector2i vector2i2;
				vector2i2.y = worldPositionCenter.y + i;
				for (int j = -50; j <= 50; j += 50)
				{
					vector2i2.x = worldPositionCenter.x + j;
					num3 += this.worldBuilder.GetHeight(vector2i2);
				}
			}
			this.Height = Mathf.CeilToInt(num3 / 9f);
			this.Height += 3;
			if (this.Streets.Count > 2 && this.Height < 130)
			{
				if (this.BiomeType == BiomeType.snow)
				{
					this.Height += 25;
				}
				else if (this.BiomeType == BiomeType.wasteland)
				{
					this.Height += 12;
				}
			}
			return streetTile2;
		}

		// Token: 0x0600BBDA RID: 48090 RVA: 0x00457ED0 File Offset: 0x004560D0
		public void AddToUsedPOIList(string name)
		{
			this.worldBuilder.PrefabManager.AddUsedPrefab(name);
		}

		// Token: 0x0600BBDB RID: 48091 RVA: 0x00457EE4 File Offset: 0x004560E4
		public List<Vector2i> GetUnusedTownExits(int _gatewayUnusedMax = 4)
		{
			this.list.Clear();
			if (this.townshipData.SpawnGateway)
			{
				using (List<StreetTile>.Enumerator enumerator = this.Gateways.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						StreetTile streetTile = enumerator.Current;
						if (streetTile.UsedExitList.Count <= _gatewayUnusedMax)
						{
							foreach (Vector2i vector2i in streetTile.GetHighwayExits(true))
							{
								this.list.Add(vector2i);
							}
						}
					}
					goto IL_0102;
				}
			}
			foreach (StreetTile streetTile2 in this.Streets.Values)
			{
				foreach (Vector2i vector2i2 in streetTile2.GetHighwayExits(false))
				{
					this.list.Add(vector2i2);
				}
			}
			IL_0102:
			return this.list;
		}

		// Token: 0x0600BBDC RID: 48092 RVA: 0x00458030 File Offset: 0x00456230
		public void AddPrefab(PrefabDataInstance pdi)
		{
			this.Prefabs.Add(pdi);
			this.worldBuilder.PrefabManager.AddUsedPrefabWorld(this.ID, pdi);
		}

		// Token: 0x0600BBDD RID: 48093 RVA: 0x00458058 File Offset: 0x00456258
		[PublicizedFrom(EAccessModifier.Private)]
		public bool[] GetNeighborExits(StreetTile current)
		{
			bool[] array = new bool[4];
			int num = -1;
			foreach (StreetTile streetTile in current.GetNeighbors())
			{
				num++;
				if (streetTile != null && streetTile.District != null && streetTile.Township != null)
				{
					bool flag = current.District.name == "highway";
					bool flag2 = current.District.name == "gateway";
					bool flag3 = streetTile.District.name == "highway";
					bool flag4 = streetTile.District.name == "gateway";
					if ((streetTile.Township == current.Township || ((flag || flag4 || flag2 || flag3) && (!flag2 || flag3) && (!flag || flag4))) && (streetTile.HasExitTo(current) || (flag && flag3)))
					{
						array[num] = true;
					}
				}
			}
			return array;
		}

		// Token: 0x0600BBDE RID: 48094 RVA: 0x00458154 File Offset: 0x00456354
		[PublicizedFrom(EAccessModifier.Private)]
		public int GetNeighborCount(Vector2i current)
		{
			int num = 0;
			for (int i = 0; i < this.worldBuilder.TownshipShared.dir4way.Length; i++)
			{
				Vector2i vector2i = current + this.worldBuilder.TownshipShared.dir4way[i];
				if (this.Streets.ContainsKey(vector2i))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x0600BBDF RID: 48095 RVA: 0x004581B0 File Offset: 0x004563B0
		public override string ToString()
		{
			return string.Format("Township {0}, {1}, {2}", this.townshipData.Name, this.townshipData.Category, this.ID);
		}

		// Token: 0x04008C4E RID: 35918
		[PublicizedFrom(EAccessModifier.Private)]
		public const int BUFFER_DISTANCE = 300;

		// Token: 0x04008C4F RID: 35919
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly WorldBuilder worldBuilder;

		// Token: 0x04008C50 RID: 35920
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly TownshipData townshipData;

		// Token: 0x04008C51 RID: 35921
		public int ID;

		// Token: 0x04008C52 RID: 35922
		public BiomeType BiomeType;

		// Token: 0x04008C53 RID: 35923
		public Rect Area;

		// Token: 0x04008C54 RID: 35924
		public Rect BufferArea;

		// Token: 0x04008C55 RID: 35925
		[PublicizedFrom(EAccessModifier.Private)]
		public StreetTile commercialCap;

		// Token: 0x04008C56 RID: 35926
		[PublicizedFrom(EAccessModifier.Private)]
		public StreetTile ruralCap;

		// Token: 0x04008C57 RID: 35927
		public Vector2i GridCenter;

		// Token: 0x04008C58 RID: 35928
		public int Height;

		// Token: 0x04008C59 RID: 35929
		[PublicizedFrom(EAccessModifier.Private)]
		public StreetTile centerMostTile;

		// Token: 0x04008C5A RID: 35930
		public Dictionary<Vector2i, StreetTile> Streets = new Dictionary<Vector2i, StreetTile>();

		// Token: 0x04008C5B RID: 35931
		public List<PrefabDataInstance> Prefabs = new List<PrefabDataInstance>();

		// Token: 0x04008C5C RID: 35932
		public List<StreetTile> Gateways = new List<StreetTile>();

		// Token: 0x04008C5D RID: 35933
		public Dictionary<Township, int> TownshipConnectionCounts = new Dictionary<Township, int>();

		// Token: 0x04008C5E RID: 35934
		public GameRandom rand;

		// Token: 0x04008C5F RID: 35935
		[PublicizedFrom(EAccessModifier.Private)]
		public List<Vector2i> list = new List<Vector2i>();
	}
}
