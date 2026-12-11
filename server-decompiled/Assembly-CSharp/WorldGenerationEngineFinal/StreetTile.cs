using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using PrefabVolumes;
using UniLinq;
using UnityEngine;

namespace WorldGenerationEngineFinal
{
	// Token: 0x0200179D RID: 6045
	public class StreetTile
	{
		// Token: 0x0600BB61 RID: 47969 RVA: 0x00453163 File Offset: 0x00451363
		public void SetTownship(Township _township)
		{
			this.Township = _township;
			this.GetData().IsCity = _township != null && !_township.IsWilderness();
		}

		// Token: 0x1700176C RID: 5996
		// (get) Token: 0x0600BB62 RID: 47970 RVA: 0x00453186 File Offset: 0x00451386
		public int GroupID
		{
			get
			{
				if (this.Township == null)
				{
					return -1;
				}
				return this.Township.ID;
			}
		}

		// Token: 0x1700176D RID: 5997
		// (get) Token: 0x0600BB63 RID: 47971 RVA: 0x0045319D File Offset: 0x0045139D
		public bool IsValidForStreetTile
		{
			get
			{
				return !this.GetData().OverlapsWater && (!this.OverlapsBiomes && !this.OverlapsRadiation && !this.HasSteepSlope) && this.TerrainType != TerrainType.mountains;
			}
		}

		// Token: 0x1700176E RID: 5998
		// (get) Token: 0x0600BB64 RID: 47972 RVA: 0x004531D4 File Offset: 0x004513D4
		public bool IsValidForGateway
		{
			get
			{
				return !this.GetData().OverlapsWater && (!this.OverlapsBiomes && !this.OverlapsRadiation && !this.HasSteepSlope && this.TerrainType != TerrainType.mountains) && !this.HasPrefabs;
			}
		}

		// Token: 0x1700176F RID: 5999
		// (get) Token: 0x0600BB65 RID: 47973 RVA: 0x00453211 File Offset: 0x00451411
		public bool HasPrefabs
		{
			get
			{
				return this.StreetTilePrefabDatas != null && this.StreetTilePrefabDatas.Count > 0;
			}
		}

		// Token: 0x17001770 RID: 6000
		// (get) Token: 0x0600BB66 RID: 47974 RVA: 0x0045322B File Offset: 0x0045142B
		public bool HasStreetTilePrefab
		{
			get
			{
				return this.Township != null && this.District != null && this.HasPrefabs;
			}
		}

		// Token: 0x17001771 RID: 6001
		// (get) Token: 0x0600BB67 RID: 47975 RVA: 0x00453245 File Offset: 0x00451445
		public Vector2i WorldPositionMax
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.WorldPosition + new Vector2i(150, 150);
			}
		}

		// Token: 0x17001772 RID: 6002
		// (get) Token: 0x0600BB68 RID: 47976 RVA: 0x00453261 File Offset: 0x00451461
		public BiomeType BiomeType
		{
			get
			{
				return this.worldBuilder.GetBiome(this.WorldPositionCenter);
			}
		}

		// Token: 0x17001773 RID: 6003
		// (get) Token: 0x0600BB69 RID: 47977 RVA: 0x00453274 File Offset: 0x00451474
		public float PositionHeight
		{
			get
			{
				return this.worldBuilder.GetHeight(this.WorldPositionCenter);
			}
		}

		// Token: 0x17001774 RID: 6004
		// (get) Token: 0x0600BB6A RID: 47978 RVA: 0x00453287 File Offset: 0x00451487
		public TerrainType TerrainType
		{
			get
			{
				return this.worldBuilder.GetTerrainType(this.WorldPositionCenter);
			}
		}

		// Token: 0x17001775 RID: 6005
		// (get) Token: 0x0600BB6B RID: 47979 RVA: 0x0045329A File Offset: 0x0045149A
		public int RoadExitCount
		{
			get
			{
				if (this.RoadShape < 0)
				{
					return 0;
				}
				return this.worldBuilder.StreetTileShared.RoadShapeExitCounts[this.RoadShape];
			}
		}

		// Token: 0x0600BB6C RID: 47980 RVA: 0x004532C2 File Offset: 0x004514C2
		public bool HasRoadExit(int _dir)
		{
			return this.RoadShape >= 0 && (this.worldBuilder.StreetTileShared.RoadShapeExitsPerRotation[this.RoadShape][this.Rotations] & (1 << _dir)) > 0;
		}

		// Token: 0x0600BB6D RID: 47981 RVA: 0x004532FB File Offset: 0x004514FB
		[PublicizedFrom(EAccessModifier.Private)]
		public int GetRoadExits(int _shape, int _rotations)
		{
			return this.worldBuilder.StreetTileShared.RoadShapeExitsPerRotation[_shape][_rotations];
		}

		// Token: 0x17001776 RID: 6006
		// (get) Token: 0x0600BB6E RID: 47982 RVA: 0x00453315 File Offset: 0x00451515
		public string PrefabName
		{
			get
			{
				if (this.RoadShape < 0)
				{
					return "none";
				}
				return this.worldBuilder.StreetTileShared.RoadShapesDistrict[this.RoadShape];
			}
		}

		// Token: 0x17001777 RID: 6007
		// (get) Token: 0x0600BB6F RID: 47983 RVA: 0x0045333D File Offset: 0x0045153D
		// (set) Token: 0x0600BB70 RID: 47984 RVA: 0x00453345 File Offset: 0x00451545
		public int Rotations
		{
			[PublicizedFrom(EAccessModifier.Private)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.rotations;
			}
			[PublicizedFrom(EAccessModifier.Private)]
			set
			{
				if (value != this.rotations)
				{
					this.rotations = value;
				}
			}
		}

		// Token: 0x0600BB71 RID: 47985 RVA: 0x00453358 File Offset: 0x00451558
		public StreetTile(WorldBuilder _worldBuilder, Vector2i gridPosition)
		{
			this.worldBuilder = _worldBuilder;
			this.GridPosition = gridPosition;
			this.WorldPosition = this.GridPosition * 150;
			this.WorldPositionCenter = this.WorldPosition + new Vector2i(75, 75);
			this.Area = new Rect(this.WorldPosition.AsVector2(), Vector2.one * 150f);
			this.RoadShape = -1;
			this.Rotations = 0;
			if (this.GridPosition.x < 1 || this.GridPosition.x >= this.worldBuilder.StreetTileMapWidth - 1)
			{
				this.OverlapsRadiation = true;
			}
			if (this.GridPosition.y < 1 || this.GridPosition.y >= this.worldBuilder.StreetTileMapWidth - 1)
			{
				this.OverlapsRadiation = true;
			}
			this.HighwayExitInit();
			this.UpdateValidity();
		}

		// Token: 0x0600BB72 RID: 47986 RVA: 0x00453474 File Offset: 0x00451674
		public void UpdateValidity()
		{
			float positionHeight = this.PositionHeight;
			Vector2i worldPositionCenter = this.WorldPositionCenter;
			foreach (Vector2i vector2i in this.worldBuilder.StreetTileShared.dir9way)
			{
				Vector2i vector2i2 = worldPositionCenter + vector2i * 75;
				if (this.worldBuilder.GetRad(vector2i2.x, vector2i2.y) > 0)
				{
					this.OverlapsRadiation = true;
				}
				if (Utils.FastAbs(this.worldBuilder.GetHeight(vector2i2.x, vector2i2.y) - positionHeight) > 20f)
				{
					this.HasSteepSlope = true;
				}
			}
			ref StreetTileData data = ref this.GetData();
			BiomeType biomeType = this.BiomeType;
			int num = 0;
			int num2 = 0;
			Vector2i worldPositionMax = this.WorldPositionMax;
			for (int j = this.WorldPosition.y; j < worldPositionMax.y; j += 3)
			{
				for (int k = this.WorldPosition.x; k < worldPositionMax.x; k += 3)
				{
					num++;
					if (biomeType != this.worldBuilder.GetBiome(k, j))
					{
						this.OverlapsBiomes = true;
					}
					if (this.worldBuilder.data.GetWater(k, j) > 0)
					{
						num2++;
						data.OverlapsWater = true;
					}
				}
			}
			if ((float)num2 / (float)num > 0.9f)
			{
				this.AllIsWater = true;
			}
		}

		// Token: 0x0600BB73 RID: 47987 RVA: 0x004535D4 File Offset: 0x004517D4
		[PublicizedFrom(EAccessModifier.Private)]
		public ref StreetTileData GetData()
		{
			return this.worldBuilder.data.GetStreetTileDataWorld(this.WorldPosition.x, this.WorldPosition.y);
		}

		// Token: 0x0600BB74 RID: 47988 RVA: 0x004535FC File Offset: 0x004517FC
		public Stamp GetStamp()
		{
			Color32 color = ((this.District.type == District.Type.Gateway) ? new Color32(byte.MaxValue, 0, 204, byte.MaxValue) : new Color32(byte.MaxValue, 0, 0, byte.MaxValue));
			int num = this.RoadShape;
			if (num < 0)
			{
				num = 2;
				color = Color.black;
			}
			TranslationData translationData = new TranslationData(this.WorldPositionCenter.x, this.WorldPositionCenter.y, 1f, this.rotations * -90);
			return new Stamp(this.worldBuilder, this.worldBuilder.StampManager.GetStamp(this.worldBuilder.StreetTileShared.RoadShapes[num], null), translationData, color, 0.1f, false, "");
		}

		// Token: 0x0600BB75 RID: 47989 RVA: 0x004536C0 File Offset: 0x004518C0
		public StreetTile[] GetNeighbors()
		{
			if (this.neighbors4Way == null)
			{
				this.neighbors4Way = new StreetTile[4];
				for (int i = 0; i < 4; i++)
				{
					this.neighbors4Way[i] = this.GetNeighbor(this.worldBuilder.StreetTileShared.dir4way[i]);
				}
			}
			return this.neighbors4Way;
		}

		// Token: 0x0600BB76 RID: 47990 RVA: 0x00453718 File Offset: 0x00451918
		public int GetNeighborCount()
		{
			if (this.neighbors4Way == null)
			{
				this.GetNeighbors();
			}
			int num = 0;
			for (int i = 0; i < 4; i++)
			{
				if (this.neighbors4Way[i] != null)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x0600BB77 RID: 47991 RVA: 0x00453754 File Offset: 0x00451954
		public StreetTile[] GetNeighborsDiagonal()
		{
			if (this.neighborsDiagonal == null)
			{
				this.neighborsDiagonal = new StreetTile[4];
				for (int i = 0; i < 4; i++)
				{
					this.neighborsDiagonal[i] = this.GetNeighbor(this.worldBuilder.StreetTileShared.dirDiagonal[i]);
				}
			}
			return this.neighborsDiagonal;
		}

		// Token: 0x0600BB78 RID: 47992 RVA: 0x004537AC File Offset: 0x004519AC
		public StreetTile[] GetNeighbors8Way()
		{
			if (this.neighbors8Way == null)
			{
				this.neighbors8Way = new StreetTile[8];
				for (int i = 0; i < 8; i++)
				{
					this.neighbors8Way[i] = this.GetNeighbor(this.worldBuilder.StreetTileShared.dir8way[i]);
				}
			}
			return this.neighbors8Way;
		}

		// Token: 0x0600BB79 RID: 47993 RVA: 0x00453803 File Offset: 0x00451A03
		public StreetTile GetNeighbor(Vector2i direction)
		{
			return this.worldBuilder.GetStreetTileGrid(this.GridPosition + direction);
		}

		// Token: 0x0600BB7A RID: 47994 RVA: 0x0045381C File Offset: 0x00451A1C
		public bool HasNeighbor(StreetTile otherTile)
		{
			StreetTile[] neighbors = this.GetNeighbors();
			for (int i = 0; i < neighbors.Length; i++)
			{
				if (neighbors[i] == otherTile)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600BB7B RID: 47995 RVA: 0x00453847 File Offset: 0x00451A47
		public StreetTile GetNeighbor(int _dir)
		{
			if (this.neighbors4Way == null)
			{
				this.GetNeighbors();
			}
			return this.neighbors4Way[_dir];
		}

		// Token: 0x0600BB7C RID: 47996 RVA: 0x00453860 File Offset: 0x00451A60
		public int GetNeighborDir(StreetTile otherTile)
		{
			if (this.neighbors4Way == null)
			{
				this.GetNeighbors();
			}
			for (int i = 0; i < 4; i++)
			{
				if (this.neighbors4Way[i] == otherTile)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600BB7D RID: 47997 RVA: 0x00453898 File Offset: 0x00451A98
		public bool HasExitTo(StreetTile otherTile)
		{
			if (this.Township == null && this.District == null)
			{
				return false;
			}
			if (otherTile.Township == null && otherTile.District == null)
			{
				return false;
			}
			int neighborDir = this.GetNeighborDir(otherTile);
			return neighborDir >= 0 && this.HasRoadExit(neighborDir);
		}

		// Token: 0x0600BB7E RID: 47998 RVA: 0x004538E0 File Offset: 0x00451AE0
		public void SetPathingConstraintsForTile(bool allBlocked = false)
		{
			if (this.Township != null && this.District != null)
			{
				this.worldBuilder.PathingUtils.AddFullyBlockedArea(this.Area);
				this.isFullyBlocked = true;
				return;
			}
			if (allBlocked && !this.isFullyBlocked && !this.isPartBlocked)
			{
				this.worldBuilder.PathingUtils.AddFullyBlockedArea(this.Area);
				this.isFullyBlocked = true;
				return;
			}
			if (!allBlocked)
			{
				if (this.isFullyBlocked)
				{
					this.worldBuilder.PathingUtils.RemoveFullyBlockedArea(this.Area);
				}
				this.worldBuilder.PathingUtils.AddMoveLimitArea(this.Area);
				this.isPartBlocked = true;
			}
		}

		// Token: 0x0600BB7F RID: 47999 RVA: 0x0045398C File Offset: 0x00451B8C
		[PublicizedFrom(EAccessModifier.Private)]
		public void HighwayExitInit()
		{
			this.highwayExitPositions = new Vector2i[4];
			for (int i = 0; i < 4; i++)
			{
				this.highwayExitPositions[i] = this.HighwayExitFromDir(i);
			}
		}

		// Token: 0x0600BB80 RID: 48000 RVA: 0x004539C4 File Offset: 0x00451BC4
		[PublicizedFrom(EAccessModifier.Private)]
		public Vector2i HighwayExitFromDir(int _dir)
		{
			Vector2i vector2i;
			if (_dir == 0)
			{
				vector2i.x = this.WorldPositionCenter.x;
				vector2i.y = this.WorldPositionMax.y - 1;
				return vector2i;
			}
			if (_dir == 1)
			{
				vector2i.x = this.WorldPositionMax.x - 1;
				vector2i.y = this.WorldPositionCenter.y;
				return vector2i;
			}
			if (_dir == 2)
			{
				vector2i.x = this.WorldPositionCenter.x;
				vector2i.y = this.WorldPosition.y;
				return vector2i;
			}
			vector2i.x = this.WorldPosition.x;
			vector2i.y = this.WorldPositionCenter.y;
			return vector2i;
		}

		// Token: 0x0600BB81 RID: 48001 RVA: 0x00453A78 File Offset: 0x00451C78
		public int GetHighwayExitDir(Vector2i _worldPos)
		{
			for (int i = 0; i < 4; i++)
			{
				if (this.GetHighwayExitPos(i) == _worldPos)
				{
					return i;
				}
			}
			return 0;
		}

		// Token: 0x0600BB82 RID: 48002 RVA: 0x00453AA3 File Offset: 0x00451CA3
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Vector2i GetHighwayExitPos(int _dir)
		{
			return this.highwayExitPositions[_dir];
		}

		// Token: 0x0600BB83 RID: 48003 RVA: 0x00453AB4 File Offset: 0x00451CB4
		public List<Vector2i> GetHighwayExits(bool _isGateway = false)
		{
			List<Vector2i> list = new List<Vector2i>();
			if (this.UsedExitList.Count == 1)
			{
				int num = -1;
				for (int i = 0; i < 4; i++)
				{
					if ((this.ConnectedExits & (1 << i)) > 0)
					{
						num = (i + 2) & 3;
						break;
					}
				}
				if (num != -1)
				{
					list.Add(this.GetHighwayExitPos(num));
				}
				else
				{
					Log.Error("Could not find opposite highway exit!");
				}
			}
			else
			{
				for (int j = 0; j < 4; j++)
				{
					if ((this.ConnectedExits & (1 << j)) <= 0)
					{
						list.Add(this.GetHighwayExitPos(j));
					}
				}
			}
			return list;
		}

		// Token: 0x0600BB84 RID: 48004 RVA: 0x00453B48 File Offset: 0x00451D48
		[PublicizedFrom(EAccessModifier.Private)]
		public void SetRoadShape(int _exits)
		{
			int count = this.worldBuilder.StreetTileShared.RoadShapeExitCounts.Count;
			for (int i = 0; i < count; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					if (_exits == this.GetRoadExits(i, j))
					{
						this.RoadShape = i;
						this.Rotations = j;
						return;
					}
				}
			}
			this.RoadShape = -1;
			this.Rotations = 0;
		}

		// Token: 0x0600BB85 RID: 48005 RVA: 0x00453BAC File Offset: 0x00451DAC
		public int CountAllDistrictExits()
		{
			int num = 0;
			this.CalcConnectedDistrictTiles(StreetTile.tempTiles);
			for (int i = 0; i < StreetTile.tempTiles.Count; i++)
			{
				num += StreetTile.tempTiles[i].CountDistrictExits();
			}
			StreetTile.tempTiles.Clear();
			return num;
		}

		// Token: 0x0600BB86 RID: 48006 RVA: 0x00453BFC File Offset: 0x00451DFC
		public int CountDistrictExitsBetween(StreetTile _neighbor)
		{
			int num = 0;
			this.CalcConnectedDistrictTiles(StreetTile.tempTiles);
			_neighbor.CalcConnectedDistrictTiles(StreetTile.tempTiles2);
			for (int i = 0; i < StreetTile.tempTiles.Count; i++)
			{
				StreetTile streetTile = StreetTile.tempTiles[i];
				for (int j = 0; j < StreetTile.tempTiles2.Count; j++)
				{
					StreetTile streetTile2 = StreetTile.tempTiles2[j];
					int neighborDir = streetTile.GetNeighborDir(streetTile2);
					if (neighborDir >= 0 && (streetTile.ConnectedExits & (1 << neighborDir)) > 0)
					{
						num++;
					}
				}
			}
			StreetTile.tempTiles.Clear();
			StreetTile.tempTiles2.Clear();
			return num;
		}

		// Token: 0x0600BB87 RID: 48007 RVA: 0x00453C9D File Offset: 0x00451E9D
		public void CalcConnectedDistrictTiles(List<StreetTile> _tiles)
		{
			_tiles.Add(this);
			this.CalcConnectedDistrictNeighbors(_tiles);
		}

		// Token: 0x0600BB88 RID: 48008 RVA: 0x00453CAD File Offset: 0x00451EAD
		public int CalcConnectedDistrictTilesCount(List<StreetTile> _tiles)
		{
			this.CalcConnectedDistrictNeighbors(_tiles);
			int num = 1 + _tiles.Count;
			_tiles.Clear();
			return num;
		}

		// Token: 0x0600BB89 RID: 48009 RVA: 0x00453CC4 File Offset: 0x00451EC4
		[PublicizedFrom(EAccessModifier.Private)]
		public void CalcConnectedDistrictNeighbors(List<StreetTile> _tiles)
		{
			for (int i = 0; i < 4; i++)
			{
				if ((this.ConnectedExits & (1 << i)) > 0)
				{
					StreetTile neighbor = this.GetNeighbor(i);
					if (neighbor != null && neighbor.District == this.District && neighbor.Township == this.Township && !_tiles.Contains(neighbor))
					{
						_tiles.Add(neighbor);
						neighbor.CalcConnectedDistrictNeighbors(_tiles);
					}
				}
			}
		}

		// Token: 0x0600BB8A RID: 48010 RVA: 0x00453D2C File Offset: 0x00451F2C
		public int CountDistrictExits()
		{
			int num = 0;
			for (int i = 0; i < 4; i++)
			{
				if ((this.ConnectedExits & (1 << i)) > 0)
				{
					StreetTile neighbor = this.GetNeighbor(i);
					if (neighbor != null && neighbor.District != this.District && neighbor.Township == this.Township)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x0600BB8B RID: 48011 RVA: 0x00453D84 File Offset: 0x00451F84
		public bool ChangeLConnectionToCap(GameRandom _rand)
		{
			if (this.ConnectedExits != 3 && this.ConnectedExits != 6 && this.ConnectedExits != 12 && this.ConnectedExits != 9)
			{
				return false;
			}
			int num = this.CalcConnectedDistrictTilesCount(StreetTile.tempTiles);
			for (int i = 0; i < 4; i++)
			{
				if ((this.ConnectedExits & (1 << i)) > 0)
				{
					StreetTile neighbor = this.GetNeighbor(i);
					if (neighbor != null && neighbor.District == this.District && neighbor.Township == this.Township)
					{
						StreetTile.tempTiles.Add(neighbor);
					}
				}
			}
			bool flag = false;
			if (StreetTile.tempTiles.Count == 2)
			{
				int num2 = _rand.RandomRange(0, StreetTile.tempTiles.Count);
				int neighborDir = this.GetNeighborDir(StreetTile.tempTiles[num2]);
				this.ConnectedExits &= ~(1 << neighborDir);
				int num3 = this.CalcConnectedDistrictTilesCount(StreetTile.tempTiles2);
				if (num == num3)
				{
					this.SetExitUnUsedAndFromNeighbor(neighborDir);
					flag = true;
				}
				else
				{
					this.ConnectedExits |= 1 << neighborDir;
				}
			}
			StreetTile.tempTiles.Clear();
			return flag;
		}

		// Token: 0x0600BB8C RID: 48012 RVA: 0x00453E9C File Offset: 0x0045209C
		public void SetExitsToMyTownship()
		{
			int num = 0;
			for (int i = 0; i < 4; i++)
			{
				StreetTile neighbor = this.GetNeighbor(i);
				if (neighbor != null && neighbor.Township == this.Township)
				{
					num |= 1 << i;
				}
			}
			this.SetExits(num);
		}

		// Token: 0x0600BB8D RID: 48013 RVA: 0x00453EE0 File Offset: 0x004520E0
		public int GetExitUsedCount()
		{
			return this.UsedExitList.Count<Vector2i>();
		}

		// Token: 0x0600BB8E RID: 48014 RVA: 0x00453EF0 File Offset: 0x004520F0
		public void SetExits(int _exits)
		{
			this.ConnectedExits = _exits;
			this.SetRoadShape(_exits);
			this.UsedExitList.Clear();
			for (int i = 0; i < 4; i++)
			{
				if ((_exits & (1 << i)) > 0)
				{
					Vector2i highwayExitPos = this.GetHighwayExitPos(i);
					this.UsedExitList.Add(highwayExitPos);
				}
			}
		}

		// Token: 0x0600BB8F RID: 48015 RVA: 0x00453F41 File Offset: 0x00452141
		public void SetExitUsed(int _dir)
		{
			this.ConnectedExits |= 1 << _dir;
			this.SetExits(this.ConnectedExits);
		}

		// Token: 0x0600BB90 RID: 48016 RVA: 0x00453F64 File Offset: 0x00452164
		public bool SetExitUsed(Vector2i exit)
		{
			for (int i = 0; i < 4; i++)
			{
				if (this.GetHighwayExitPos(i) == exit)
				{
					this.SetExitUsed(i);
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600BB91 RID: 48017 RVA: 0x00453F96 File Offset: 0x00452196
		public void SetExitUnUsed(int _dir)
		{
			this.ConnectedExits &= ~(1 << _dir);
			this.SetExits(this.ConnectedExits);
		}

		// Token: 0x0600BB92 RID: 48018 RVA: 0x00453FB8 File Offset: 0x004521B8
		public void SetExitUnUsed(Vector2i _exit)
		{
			for (int i = 0; i < 4; i++)
			{
				if (this.GetHighwayExitPos(i) == _exit)
				{
					this.SetExitUnUsed(i);
					return;
				}
			}
		}

		// Token: 0x0600BB93 RID: 48019 RVA: 0x00453FE8 File Offset: 0x004521E8
		public void SetExitUnUsedAndFromNeighbor(int _dir)
		{
			this.SetExitUnUsed(_dir);
			StreetTile neighbor = this.GetNeighbor(_dir);
			if (neighbor == null)
			{
				return;
			}
			neighbor.SetExitUnUsed((_dir + 2) & 3);
		}

		// Token: 0x17001778 RID: 6008
		// (get) Token: 0x0600BB94 RID: 48020 RVA: 0x00454007 File Offset: 0x00452207
		public bool ContainsHighway
		{
			get
			{
				return this.ConnectedHighways.Count > 0;
			}
		}

		// Token: 0x0600BB95 RID: 48021 RVA: 0x00454017 File Offset: 0x00452217
		public void AddHighway(Path _path)
		{
			if (!this.ConnectedHighways.Contains(_path))
			{
				this.ConnectedHighways.Add(_path);
				this.GetData().ConnectedHighwayCount = this.ConnectedHighways.Count;
			}
		}

		// Token: 0x0600BB96 RID: 48022 RVA: 0x00454049 File Offset: 0x00452249
		public void RemoveHighway(Path _path)
		{
			if (this.ConnectedHighways.Remove(_path))
			{
				this.GetData().ConnectedHighwayCount = this.ConnectedHighways.Count;
			}
		}

		// Token: 0x0600BB97 RID: 48023 RVA: 0x00454070 File Offset: 0x00452270
		public bool SpawnPrefabs()
		{
			if (this.District == null || this.District.name == "wilderness")
			{
				if (!this.ContainsHighway)
				{
					this.District = DistrictPlannerStatic.Districts["wilderness"];
					if (this.spawnWildernessPrefab())
					{
						return true;
					}
				}
				this.District = null;
				return false;
			}
			string text = string.Format(this.PrefabName, this.District.prefabName);
			this.spawnStreetTile(this.WorldPosition, text, this.Rotations);
			return true;
		}

		// Token: 0x0600BB98 RID: 48024 RVA: 0x004540F8 File Offset: 0x004522F8
		[PublicizedFrom(EAccessModifier.Private)]
		public bool spawnStreetTile(Vector2i tileMinPositionWorld, string streetPrefabName, int baseRotations)
		{
			bool flag = false;
			PrefabData prefabData = this.worldBuilder.PrefabManager.GetStreetTile(streetPrefabName, this.WorldPositionCenter, flag);
			if (prefabData == null && string.Format(this.PrefabName, "") != streetPrefabName)
			{
				prefabData = this.worldBuilder.PrefabManager.GetStreetTile(string.Format(this.PrefabName, ""), this.WorldPositionCenter, flag);
			}
			if (prefabData == null)
			{
				return false;
			}
			int num = this.Township.Height + prefabData.yOffset;
			if (num < 3)
			{
				return false;
			}
			int num2 = (baseRotations + (int)prefabData.rotationToFaceNorth) & 3;
			if (num2 == 1)
			{
				num2 = 3;
			}
			else if (num2 == 3)
			{
				num2 = 1;
			}
			Vector3i vector3i = new Vector3i(tileMinPositionWorld.x, num, tileMinPositionWorld.y) + this.worldBuilder.PrefabWorldOffset;
			int num3;
			if (this.worldBuilder.PrefabManager.StreetTilesUsed.TryGetValue(prefabData.Name, out num3))
			{
				this.worldBuilder.PrefabManager.StreetTilesUsed[prefabData.Name] = num3 + 1;
			}
			else
			{
				this.worldBuilder.PrefabManager.StreetTilesUsed.Add(prefabData.Name, 1);
			}
			float num4 = 62f;
			float num5;
			if (PrefabManagerStatic.TileMaxDensityScore.TryGetValue(prefabData.Name, out num5))
			{
				num4 = num5;
			}
			PrefabManager prefabManager = this.worldBuilder.PrefabManager;
			int prefabInstanceId = prefabManager.PrefabInstanceId;
			prefabManager.PrefabInstanceId = prefabInstanceId + 1;
			this.AddPrefab(new PrefabDataInstance(prefabInstanceId, vector3i, (byte)num2, prefabData));
			this.SpawnMarkerPartsAndPrefabs(prefabData, new Vector3i(this.WorldPosition.x, num, this.WorldPosition.y), num2, 0, num4);
			return true;
		}

		// Token: 0x0600BB99 RID: 48025 RVA: 0x0045428F File Offset: 0x0045248F
		public void SmoothWildernessTerrain()
		{
			this.SmoothTerrainRect(this.WildernessPOIPos, this.WildernessPOISize.x, this.WildernessPOISize.y, this.WildernessPOIHeight, 18);
		}

		// Token: 0x0600BB9A RID: 48026 RVA: 0x004542BC File Offset: 0x004524BC
		public void SmoothTownshipTerrain()
		{
			if (this.Township != null && this.District != null)
			{
				this.Township.CalcCenterStreetTile();
				int num = ((this.Township.Streets.Count <= 2) ? 50 : 110);
				this.SmoothTerrainRect(this.WorldPosition, 150, 150, this.Township.Height, num);
			}
		}

		// Token: 0x0600BB9B RID: 48027 RVA: 0x00454324 File Offset: 0x00452524
		[PublicizedFrom(EAccessModifier.Private)]
		public void SmoothTerrainRect(Vector2i _startPos, int _sizeX, int _sizeY, int _height, int _fadeRange)
		{
			int num = _fadeRange + 1;
			float num2 = (float)_fadeRange;
			int x = _startPos.x;
			int num3 = _startPos.x + _sizeX;
			int y = _startPos.y;
			int num4 = _startPos.y + _sizeY;
			int num5 = Utils.FastMax(x - num, 1);
			int num6 = Utils.FastMax(y - num, 1);
			int num7 = Utils.FastMin(num3 + num, this.worldBuilder.WorldSize);
			int num8 = Utils.FastMin(num4 + num, this.worldBuilder.WorldSize);
			for (int i = num6; i < num8; i++)
			{
				bool flag = i >= y && i <= num4;
				int num9 = (flag ? i : ((i < _startPos.y) ? y : num4));
				for (int j = num5; j < num7; j++)
				{
					bool flag2 = j >= x && j <= num3;
					if (flag2 && flag)
					{
						this.worldBuilder.SetHeightTrusted(j, i, (float)_height);
					}
					else
					{
						int num10 = (flag2 ? j : ((j < _startPos.x) ? x : num3));
						float num11 = Mathf.Sqrt((float)this.distanceSqr(j, i, num10, num9)) / num2;
						if (num11 < 1f)
						{
							float height = this.worldBuilder.GetHeight(j, i);
							this.worldBuilder.SetHeightTrusted(j, i, StreetTile.SmoothStep((float)_height, height, (double)num11));
						}
					}
				}
			}
		}

		// Token: 0x0600BB9C RID: 48028 RVA: 0x0045448C File Offset: 0x0045268C
		[PublicizedFrom(EAccessModifier.Private)]
		public void SmoothTerrainCircle(Vector2i _centerPos, int _size, int _height)
		{
			int num = _size / 2;
			float num2 = (float)num * 1.8f;
			int num3 = Mathf.CeilToInt(num2 * num2);
			int num4 = (int)((float)num * 3.2f);
			float num5 = (float)num4 - num2;
			int num6 = Utils.FastMax(_centerPos.x - num4, 1);
			int num7 = Utils.FastMax(_centerPos.y - num4, 1);
			int num8 = Utils.FastMin(_centerPos.x + num4, this.worldBuilder.WorldSize);
			int num9 = Utils.FastMin(_centerPos.y + num4, this.worldBuilder.WorldSize);
			for (int i = num7; i < num9; i++)
			{
				for (int j = num6; j < num8; j++)
				{
					int num10 = this.distanceSqr(j, i, _centerPos.x, _centerPos.y);
					if (num10 <= num3)
					{
						this.worldBuilder.SetHeightTrusted(j, i, (float)_height);
					}
					else
					{
						float num11 = (Mathf.Sqrt((float)num10) - num2) / num5;
						if (num11 < 1f)
						{
							float height = this.worldBuilder.GetHeight(j, i);
							this.worldBuilder.SetHeightTrusted(j, i, StreetTile.SmoothStep((float)_height, height, (double)num11));
						}
					}
				}
			}
		}

		// Token: 0x0600BB9D RID: 48029 RVA: 0x004545A9 File Offset: 0x004527A9
		[PublicizedFrom(EAccessModifier.Private)]
		public static float SmoothStep(float from, float to, double t)
		{
			t = -2.0 * t * t * t + 3.0 * t * t;
			return (float)((double)to * t + (double)from * (1.0 - t));
		}

		// Token: 0x0600BB9E RID: 48030 RVA: 0x004545E0 File Offset: 0x004527E0
		[PublicizedFrom(EAccessModifier.Private)]
		public bool spawnWildernessPrefab()
		{
			GameRandom gameRandom = GameRandomManager.Instance.CreateGameRandom(this.worldBuilder.Seed + 4096953 + this.GridPosition.x + this.GridPosition.y * 200);
			FastTags<TagGroup.Poi> fastTags = ((this.worldBuilder.Towns == WorldBuilder.GenerationSelections.None) ? FastTags<TagGroup.Poi>.none : this.worldBuilder.StreetTileShared.traderTag);
			PrefabManager prefabManager = this.worldBuilder.PrefabManager;
			FastTags<TagGroup.Poi> fastTags2 = fastTags;
			FastTags<TagGroup.Poi> none = FastTags<TagGroup.Poi>.none;
			Vector2i worldPositionCenter = this.WorldPositionCenter;
			PrefabData wildernessPrefab = prefabManager.GetWildernessPrefab(fastTags2, none, default(Vector2i), default(Vector2i), worldPositionCenter, false);
			for (int i = 0; i < 6; i++)
			{
				if (this.spawnWildernessPrefab(wildernessPrefab, gameRandom))
				{
					GameRandomManager.Instance.FreeGameRandom(gameRandom);
					return true;
				}
			}
			GameRandomManager.Instance.FreeGameRandom(gameRandom);
			return false;
		}

		// Token: 0x0600BB9F RID: 48031 RVA: 0x004546B4 File Offset: 0x004528B4
		[PublicizedFrom(EAccessModifier.Private)]
		public bool spawnWildernessPrefab(PrefabData prefab, GameRandom rndm)
		{
			int num = ((int)prefab.rotationToFaceNorth + rndm.RandomRange(0, 4)) & 3;
			int num2 = prefab.size.x;
			int num3 = prefab.size.z;
			if (num == 1 || num == 3)
			{
				num2 = prefab.size.z;
				num3 = prefab.size.x;
			}
			Vector2i vector2i;
			if (num2 >= 110 || num3 >= 110)
			{
				vector2i = this.WorldPositionCenter - new Vector2i(num2 / 2, num3 / 2);
				if (num2 > 150 || num3 > 150)
				{
					Log.Warning("RWG spawnWildernessPrefab {0}, overflows TileSize {1}", new object[] { prefab.Name, 150 });
				}
			}
			else
			{
				vector2i.x = this.WorldPosition.x + 20 + rndm.RandomRange(110 - num2);
				vector2i.y = this.WorldPosition.y + 20 + rndm.RandomRange(110 - num3);
			}
			if (vector2i.x < 0 || vector2i.x + num2 > this.worldBuilder.WorldSize)
			{
				return false;
			}
			if (vector2i.y < 0 || vector2i.y + num3 > this.worldBuilder.WorldSize)
			{
				return false;
			}
			Vector2i vector2i2;
			vector2i2.x = vector2i.x + num2 / 2;
			vector2i2.y = vector2i.y + num3 / 2;
			Vector2i vector2i3;
			vector2i3.x = vector2i.x + num2 - 1;
			vector2i3.y = vector2i.y + num3 - 1;
			BiomeType biome = this.worldBuilder.GetBiome(vector2i2.x, vector2i2.y);
			int num4 = Mathf.CeilToInt(this.worldBuilder.GetHeight(vector2i2.x, vector2i2.y));
			List<int> list = new List<int>();
			for (int i = vector2i.y; i < vector2i.y + num3; i++)
			{
				for (int j = vector2i.x; j < vector2i.x + num2; j++)
				{
					if (this.worldBuilder.data.GetWater(j, i) > 0)
					{
						return false;
					}
					if (biome != this.worldBuilder.GetBiome(j, i))
					{
						return false;
					}
					int num5 = Mathf.CeilToInt(this.worldBuilder.GetHeight(j, i));
					if (Utils.FastAbsInt(num5 - num4) > 11)
					{
						return false;
					}
					list.Add(num5);
				}
			}
			num4 = this.getMedianHeight(list);
			if (num4 + prefab.yOffset < 2)
			{
				return false;
			}
			int heightCeil = this.getHeightCeil(vector2i2.x, vector2i2.y);
			Vector3i vector3i = new Vector3i(this.subHalfWorld(vector2i.x), heightCeil, this.subHalfWorld(vector2i.y));
			PrefabManager prefabManager = this.worldBuilder.PrefabManager;
			int prefabInstanceId = prefabManager.PrefabInstanceId;
			prefabManager.PrefabInstanceId = prefabInstanceId + 1;
			int num6 = prefabInstanceId;
			rndm.SetSeed(vector2i.x + vector2i.x * vector2i.y + vector2i.y);
			if (prefab.POIMarkers != null)
			{
				List<Marker> list2 = prefab.RotatePOIMarkers(true, num);
				for (int k = list2.Count - 1; k >= 0; k--)
				{
					if (list2[k].MarkerType != Marker.MarkerTypes.RoadExit)
					{
						list2.RemoveAt(k);
					}
				}
				if (list2.Count > 0)
				{
					int num7 = rndm.RandomRange(0, list2.Count);
					float num8 = (float)Utils.FastMax(list2[num7].size.x, list2[num7].size.z) * 0.5f;
					Vector3i startPos = list2[num7].startPos;
					Vector2 vector = new Vector2((float)startPos.x + (float)list2[num7].size.x / 2f, (float)startPos.z + (float)list2[num7].size.z / 2f);
					Vector2 vector2 = new Vector2((float)vector2i.x + vector.x, (float)vector2i.y + vector.y);
					this.worldBuilder.WildernessPlanner.AddPathInfo(new Vector2i(vector2), num8);
				}
			}
			int num9 = num4 + prefab.yOffset;
			this.SpawnMarkerPartsAndPrefabsWilderness(prefab, new Vector3i(vector2i.x, num9, vector2i.y), (int)((byte)num));
			PrefabDataInstance prefabDataInstance = new PrefabDataInstance(num6, new Vector3i(vector3i.x, num9, vector3i.z), (byte)num, prefab);
			this.AddPrefab(prefabDataInstance);
			this.worldBuilder.WildernessPrefabCount++;
			this.WildernessPOIPos = vector2i;
			this.WildernessPOICenter = vector2i2;
			this.WildernessPOISize.x = num2;
			this.WildernessPOISize.y = num3;
			this.WildernessPOIHeight = num4;
			int num10 = vector2i.x / 10;
			int num11 = vector2i3.x / 10;
			int num12 = vector2i.y / 10;
			int num13 = vector2i3.y / 10;
			int num14 = num10 - 2;
			int num15 = num11 + 2;
			int num16 = num12 - 2;
			int num17 = num13 + 2;
			for (int l = num16; l <= num17; l++)
			{
				if (l >= 0 && l < this.worldBuilder.data.PathTileGridWidth)
				{
					for (int m = num14; m <= num15; m++)
					{
						if (m >= 0 && m < this.worldBuilder.data.PathTileGridWidth)
						{
							if (m >= num10 && m <= num11 && l >= num12 && l <= num13)
							{
								this.worldBuilder.PathingUtils.SetPathBlocked(m, l, true);
							}
							else if (m == num14 || m == num15 || l == num16 || l == num17)
							{
								this.worldBuilder.PathingUtils.SetPathBlocked(m, l, 2);
							}
							else
							{
								this.worldBuilder.PathingUtils.SetPathBlocked(m, l, 5);
							}
						}
					}
				}
			}
			num14 = vector2i.x;
			num15 = vector2i3.x;
			num16 = vector2i.y;
			num17 = vector2i3.y;
			for (int n = num16; n <= num17; n += 150)
			{
				for (int num18 = num14; num18 <= num15; num18 += 150)
				{
					StreetTile streetTileWorld = this.worldBuilder.GetStreetTileWorld(num18, n);
					if (streetTileWorld != null)
					{
						streetTileWorld.Used = true;
					}
				}
			}
			return true;
		}

		// Token: 0x0600BBA0 RID: 48032 RVA: 0x00454CE7 File Offset: 0x00452EE7
		[PublicizedFrom(EAccessModifier.Private)]
		public void AddPrefab(PrefabDataInstance pdi)
		{
			this.StreetTilePrefabDatas.Add(pdi);
			if (this.Township != null)
			{
				this.Township.AddPrefab(pdi);
				return;
			}
			this.worldBuilder.PrefabManager.AddUsedPrefabWorld(-1, pdi);
		}

		// Token: 0x17001779 RID: 6009
		// (get) Token: 0x0600BBA1 RID: 48033 RVA: 0x00454D1C File Offset: 0x00452F1C
		public bool NeedsWildernessSmoothing
		{
			get
			{
				return this.WildernessPOISize.x > 0;
			}
		}

		// Token: 0x0600BBA2 RID: 48034 RVA: 0x00454D2C File Offset: 0x00452F2C
		[PublicizedFrom(EAccessModifier.Private)]
		public int getMedianHeight(List<int> heights)
		{
			heights.Sort();
			int count = heights.Count;
			int num = count / 2;
			if (count % 2 == 0)
			{
				return (heights[num] + heights[num - 1]) / 2;
			}
			return heights[num];
		}

		// Token: 0x0600BBA3 RID: 48035 RVA: 0x00454D68 File Offset: 0x00452F68
		[PublicizedFrom(EAccessModifier.Private)]
		public int getAverageHeight(List<int> heights)
		{
			int num = 0;
			foreach (int num2 in heights)
			{
				num += num2;
			}
			return num / heights.Count;
		}

		// Token: 0x0600BBA4 RID: 48036 RVA: 0x00454DC0 File Offset: 0x00452FC0
		[PublicizedFrom(EAccessModifier.Private)]
		public int getHeightCeil(int x, int y)
		{
			return Mathf.CeilToInt(this.worldBuilder.GetHeight(x, y));
		}

		// Token: 0x0600BBA5 RID: 48037 RVA: 0x00454DD4 File Offset: 0x00452FD4
		[PublicizedFrom(EAccessModifier.Private)]
		public int subHalfWorld(int pos)
		{
			return pos - this.worldBuilder.WorldSize / 2;
		}

		// Token: 0x0600BBA6 RID: 48038 RVA: 0x00454DE8 File Offset: 0x00452FE8
		[PublicizedFrom(EAccessModifier.Private)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int distanceSqr(Vector2i v1, Vector2i v2)
		{
			int num = v1.x - v2.x;
			int num2 = v1.y - v2.y;
			return num * num + num2 * num2;
		}

		// Token: 0x0600BBA7 RID: 48039 RVA: 0x00454E18 File Offset: 0x00453018
		[PublicizedFrom(EAccessModifier.Private)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int distanceSqr(int x1, int y1, int x2, int y2)
		{
			int num = x1 - x2;
			int num2 = y1 - y2;
			return num * num + num2 * num2;
		}

		// Token: 0x0600BBA8 RID: 48040 RVA: 0x00454E34 File Offset: 0x00453034
		[PublicizedFrom(EAccessModifier.Private)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public float distSqr(Vector2 v1, Vector2 v2)
		{
			float num = v1.x - v2.x;
			float num2 = v1.y - v2.y;
			return num * num + num2 * num2;
		}

		// Token: 0x0600BBA9 RID: 48041 RVA: 0x00454E64 File Offset: 0x00453064
		[PublicizedFrom(EAccessModifier.Private)]
		public void SpawnMarkerPartsAndPrefabs(PrefabData _parentPrefab, Vector3i _parentPosition, int _parentRotations, int _depth, float totalDensityLeft)
		{
			List<Marker> list = _parentPrefab.RotatePOIMarkers(true, _parentRotations);
			if (list.Count == 0)
			{
				return;
			}
			FastTags<TagGroup.Poi> fastTags = FastTags<TagGroup.Poi>.Parse(this.District.name);
			this.worldBuilder.PathingUtils.AddFullyBlockedArea(this.Area);
			Vector3i size = _parentPrefab.size;
			if (_parentRotations % 2 == 1)
			{
				ref int ptr = ref size.z;
				int x = size.x;
				int num = size.z;
				ptr = x;
				size.x = num;
			}
			List<Marker> list2 = list.FindAll((Marker m) => m.MarkerType == Marker.MarkerTypes.POISpawn);
			if (_depth < 5 && list2.Count > 0)
			{
				list2.Sort((Marker m1, Marker m2) => (m2.size.x + m2.size.y + m2.size.z).CompareTo(m1.size.x + m1.size.y + m1.size.z));
				List<string> list3 = new List<string>();
				for (int i = 0; i < list2.Count; i++)
				{
					if (!list3.Contains(list2[i].GroupName))
					{
						list3.Add(list2[i].GroupName);
					}
				}
				this.Township.rand.SetSeed(this.Township.ID + (_parentPosition.x * _parentPosition.x + _parentPosition.y * _parentPosition.y));
				using (List<string>.Enumerator enumerator = list3.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string groupName2 = enumerator.Current;
						List<Marker> list4 = (from m in list2
							where m.GroupName == groupName2
							orderby this.Township.rand.RandomFloat descending
							select m).ToList<Marker>();
						int j = 0;
						while (j < list4.Count)
						{
							Marker marker = list4[j];
							Vector2i vector2i = new Vector2i(marker.size.x, marker.size.z);
							Vector2i vector2i2 = new Vector2i(marker.startPos.x, marker.startPos.z);
							vector2i2 + vector2i;
							Vector2i vector2i3 = vector2i2 + vector2i / 2;
							Vector2i vector2i4 = vector2i;
							if (this.District.spawnCustomSizePrefabs)
							{
								int num2;
								if (this.District.name != "gateway" && (num2 = Marker.MarkerSizes.IndexOf(new Vector3i(vector2i.x, 0, vector2i.y))) >= 0)
								{
									if (num2 > 0)
									{
										vector2i4 = new Vector2i(Marker.MarkerSizes[num2 - 1].x + 1, Marker.MarkerSizes[num2 - 1].z + 1);
									}
								}
								else
								{
									vector2i4 = vector2i / 2;
								}
							}
							Vector2i vector2i5 = new Vector2i(_parentPosition.x + vector2i3.x, _parentPosition.z + vector2i3.y);
							if (_depth == 0)
							{
								int halfWorldSize = this.worldBuilder.HalfWorldSize;
								Vector2 vector = new Vector2((float)(vector2i5.x - halfWorldSize), (float)(vector2i5.y - halfWorldSize));
								float num3 = 0f;
								List<PrefabDataInstance> prefabs = this.Township.Prefabs;
								for (int k = 0; k < prefabs.Count; k++)
								{
									PrefabDataInstance prefabDataInstance = prefabs[k];
									float densityScore = prefabDataInstance.prefab.DensityScore;
									if (densityScore > 6f)
									{
										Vector2 centerXZV = prefabDataInstance.CenterXZV2;
										if (Vector2.Distance(vector, centerXZV) < 190f)
										{
											if (densityScore >= 20f)
											{
												num3 += densityScore * 1.3f;
											}
											else
											{
												num3 += densityScore - 6f;
											}
										}
									}
								}
								if (num3 > 0f)
								{
									totalDensityLeft = Utils.FastMax(6f, totalDensityLeft - num3);
								}
							}
							PrefabData prefabData = this.worldBuilder.PrefabManager.GetPrefabWithDistrict(this.District, marker.Tags, vector2i4, vector2i, vector2i5, totalDensityLeft, 1f);
							if (prefabData != null)
							{
								goto IL_04D8;
							}
							prefabData = this.worldBuilder.PrefabManager.GetPrefabWithDistrict(this.District, marker.Tags, vector2i4, vector2i, vector2i5, totalDensityLeft + 8f, 0.3f);
							if (prefabData != null)
							{
								goto IL_04D8;
							}
							prefabData = this.worldBuilder.PrefabManager.GetPrefabWithDistrict(this.District, marker.Tags, vector2i4, vector2i, vector2i5, 18f, 0f);
							if (prefabData != null)
							{
								Log.Warning("SpawnMarkerPartsAndPrefabs retry2 {0}, tags {1}, size {2} {3}, totalDensityLeft {4}, picked {5}, density {6}", new object[]
								{
									this.District.name,
									marker.Tags,
									vector2i4,
									vector2i,
									totalDensityLeft,
									prefabData.Name,
									prefabData.DensityScore
								});
								goto IL_04D8;
							}
							Log.Warning("SpawnMarkerPartsAndPrefabs failed {0}, tags {1}, size {2} {3}, totalDensityLeft {4}", new object[]
							{
								this.District.name,
								marker.Tags,
								vector2i4,
								vector2i,
								totalDensityLeft
							});
							IL_0897:
							j++;
							continue;
							IL_04D8:
							int num4 = _parentPosition.x + marker.startPos.x;
							int num5 = _parentPosition.z + marker.startPos.z;
							if (_parentPosition.y + marker.startPos.y + prefabData.yOffset < 3)
							{
								Log.Error(string.Format("SpawnMarkerPartsAndPrefabs y low! {0}, pos {1} {2}", prefabData.Name, num4, num5));
								goto IL_0897;
							}
							totalDensityLeft -= prefabData.DensityScore;
							if (prefabData.Tags.Test_AnySet(this.worldBuilder.StreetTileShared.traderTag) || prefabData.Name.Contains("trader"))
							{
								Vector2i vector2i6;
								vector2i6.x = num4 + marker.size.x / 2;
								vector2i6.y = num5 + marker.size.z / 2;
								this.worldBuilder.TraderCenterPositions.Add(vector2i6);
								if (this.BiomeType == BiomeType.forest)
								{
									this.worldBuilder.TraderForestCenterPositions.Add(vector2i6);
								}
								this.HasTrader = true;
								Log.Out("Trader {0}, {1}, {2}, at {3}", new object[]
								{
									prefabData.Name,
									this.BiomeType,
									this.District.name,
									vector2i6
								});
							}
							int num6 = (int)marker.Rotations;
							byte b = (byte)((_parentRotations + (int)prefabData.rotationToFaceNorth + num6) & 3);
							int num7 = prefabData.size.x;
							int num8 = prefabData.size.z;
							int num;
							if (b == 1 || b == 3)
							{
								int num9 = num7;
								num = num8;
								num8 = num9;
								num7 = num;
							}
							if (num6 == 2)
							{
								num4 += vector2i.x / 2 - num7 / 2;
							}
							else if (num6 == 3)
							{
								num5 += vector2i.y / 2 - num8 / 2;
								num4 += vector2i.x;
								num4 -= num7;
							}
							else if (num6 == 0)
							{
								num4 += vector2i.x / 2 - num7 / 2;
								num5 += vector2i.y;
								num5 -= num8;
							}
							else if (num6 == 1)
							{
								num5 += vector2i.y / 2 - num8 / 2;
							}
							Vector3i vector3i = new Vector3i(num4, _parentPosition.y + marker.startPos.y + prefabData.yOffset, num5) + this.worldBuilder.PrefabWorldOffset;
							PrefabManager prefabManager = this.worldBuilder.PrefabManager;
							num = prefabManager.PrefabInstanceId;
							prefabManager.PrefabInstanceId = num + 1;
							PrefabDataInstance prefabDataInstance2 = new PrefabDataInstance(num, vector3i, b, prefabData);
							Color preview_color = this.District.preview_color;
							if (prefabDataInstance2.prefab.Name.StartsWith("remnant_") || prefabDataInstance2.prefab.Name.StartsWith("abandoned_"))
							{
								preview_color.r *= 0.75f;
								preview_color.g *= 0.75f;
								preview_color.b *= 0.75f;
							}
							else if (prefabDataInstance2.prefab.DensityScore < 1f)
							{
								preview_color.r *= 0.4f;
								preview_color.g *= 0.4f;
								preview_color.b *= 0.4f;
							}
							else if (prefabDataInstance2.prefab.Name.StartsWith("trader_"))
							{
								preview_color = new Color(0.6f, 0.3f, 0.3f);
							}
							prefabDataInstance2.previewColor = preview_color;
							this.Township.AddPrefab(prefabDataInstance2);
							this.SpawnMarkerPartsAndPrefabs(prefabData, new Vector3i(num4, _parentPosition.y + marker.startPos.y + prefabData.yOffset, num5), (int)b, _depth + 1, totalDensityLeft);
							break;
						}
					}
				}
			}
			List<Marker> list5 = list.FindAll((Marker m) => m.MarkerType == Marker.MarkerTypes.PartSpawn);
			if (_depth < 20 && list5.Count > 0)
			{
				List<string> list6 = new List<string>();
				for (int l = 0; l < list5.Count; l++)
				{
					if (!list6.Contains(list5[l].GroupName))
					{
						list6.Add(list5[l].GroupName);
					}
				}
				this.Township.rand.SetSeed(this.Township.ID + (_parentPosition.x * _parentPosition.x + _parentPosition.y * _parentPosition.y) + 1);
				using (List<string>.Enumerator enumerator = list6.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string groupName = enumerator.Current;
						List<Marker> list7 = (from m in list5
							where m.GroupName == groupName
							orderby this.Township.rand.RandomFloat descending
							select m).ToList<Marker>();
						float num10 = 1f;
						if (list7.Count > 1)
						{
							num10 = 0f;
							foreach (Marker marker2 in list7)
							{
								num10 += marker2.PartChanceToSpawn;
							}
						}
						float num11 = 0f;
						using (List<Marker>.Enumerator enumerator2 = list7.GetEnumerator())
						{
							IL_0CAB:
							while (enumerator2.MoveNext())
							{
								Marker marker3 = enumerator2.Current;
								num11 += marker3.PartChanceToSpawn / num10;
								if (this.Township.rand.RandomRange(0f, 1f) <= num11)
								{
									if (!marker3.Tags.IsEmpty)
									{
										if (_depth == 0)
										{
											if (!this.District.tag.Test_AnySet(marker3.Tags))
											{
												continue;
											}
										}
										else if (!marker3.Tags.IsEmpty && !fastTags.Test_AnySet(marker3.Tags))
										{
											continue;
										}
									}
									PrefabData prefabByName = this.worldBuilder.PrefabManager.GetPrefabByName(marker3.PartToSpawn);
									if (prefabByName == null)
									{
										Log.Error("Part to spawn " + marker3.PartToSpawn + " not found!");
									}
									else
									{
										Vector3i vector3i2 = new Vector3i(_parentPosition.x + marker3.startPos.x - this.worldBuilder.WorldSize / 2, _parentPosition.y + marker3.startPos.y, _parentPosition.z + marker3.startPos.z - this.worldBuilder.WorldSize / 2);
										if (vector3i2.y > 0)
										{
											byte b2 = marker3.Rotations;
											if (b2 == 1)
											{
												b2 = 3;
											}
											else if (b2 == 3)
											{
												b2 = 1;
											}
											byte b3 = (byte)((_parentRotations + (int)prefabByName.rotationToFaceNorth + (int)b2) % 4);
											Vector3i size2 = prefabByName.size;
											if (b3 == 1 || b3 == 3)
											{
												size2 = new Vector3i(size2.z, size2.y, size2.x);
											}
											Bounds bounds = new Bounds(vector3i2 + size2 * 0.5f, size2 - Vector3.one);
											foreach (Bounds bounds2 in this.partBounds)
											{
												if (bounds2.Intersects(bounds))
												{
													goto IL_0CAB;
												}
											}
											Township township = this.Township;
											PrefabManager prefabManager2 = this.worldBuilder.PrefabManager;
											int num = prefabManager2.PrefabInstanceId;
											prefabManager2.PrefabInstanceId = num + 1;
											township.AddPrefab(new PrefabDataInstance(num, vector3i2, b3, prefabByName));
											totalDensityLeft -= prefabByName.DensityScore;
											this.partBounds.Add(bounds);
											this.SpawnMarkerPartsAndPrefabs(prefabByName, _parentPosition + marker3.startPos, (int)b3, _depth + 1, totalDensityLeft);
											break;
										}
									}
								}
							}
						}
					}
				}
			}
			if (this.District != null && this.District.name == "gateway")
			{
				list5 = list.FindAll((Marker m) => m.PartToSpawn.Contains("highway_transition"));
				if (list5.Count > 0)
				{
					foreach (Marker marker4 in list5)
					{
						Vector2 vector2 = new Vector2((float)marker4.startPos.x, (float)marker4.startPos.z) - new Vector2((float)(size.x / 2), (float)(size.z / 2));
						if (Mathf.Abs(vector2.x) > Mathf.Abs(vector2.y))
						{
							if (vector2.x > 0f)
							{
								if (!this.HasExitTo(this.GetNeighbor(Vector2i.right)))
								{
									continue;
								}
								if (this.GetNeighbor(Vector2i.right).Township != this.Township)
								{
									continue;
								}
							}
							else
							{
								if (!this.HasExitTo(this.GetNeighbor(Vector2i.left)))
								{
									continue;
								}
								if (this.GetNeighbor(Vector2i.left).Township != this.Township)
								{
									continue;
								}
							}
						}
						else if (vector2.y > 0f)
						{
							if (!this.HasExitTo(this.GetNeighbor(Vector2i.up)))
							{
								continue;
							}
							if (this.GetNeighbor(Vector2i.up).Township != this.Township)
							{
								continue;
							}
						}
						else if (!this.HasExitTo(this.GetNeighbor(Vector2i.down)) || this.GetNeighbor(Vector2i.down).Township != this.Township)
						{
							continue;
						}
						PrefabData prefabByName2 = this.worldBuilder.PrefabManager.GetPrefabByName(marker4.PartToSpawn);
						if (prefabByName2 != null)
						{
							Vector3i vector3i3 = new Vector3i(_parentPosition.x + marker4.startPos.x - this.worldBuilder.WorldSize / 2, _parentPosition.y + marker4.startPos.y, _parentPosition.z + marker4.startPos.z - this.worldBuilder.WorldSize / 2);
							if (vector3i3.y > 0)
							{
								byte b4 = marker4.Rotations;
								if (b4 == 1)
								{
									b4 = 3;
								}
								else if (b4 == 3)
								{
									b4 = 1;
								}
								byte b5 = (byte)((_parentRotations + (int)prefabByName2.rotationToFaceNorth + (int)b4) % 4);
								Vector3i size3 = prefabByName2.size;
								if (b5 == 1 || b5 == 3)
								{
									size3 = new Vector3i(size3.z, size3.y, size3.x);
								}
								Township township2 = this.Township;
								PrefabManager prefabManager3 = this.worldBuilder.PrefabManager;
								int num = prefabManager3.PrefabInstanceId;
								prefabManager3.PrefabInstanceId = num + 1;
								township2.AddPrefab(new PrefabDataInstance(num, vector3i3, b5, prefabByName2));
							}
						}
					}
				}
			}
		}

		// Token: 0x0600BBAA RID: 48042 RVA: 0x00455ECC File Offset: 0x004540CC
		[PublicizedFrom(EAccessModifier.Private)]
		public void SpawnMarkerPartsAndPrefabsWilderness(PrefabData _parentPrefab, Vector3i _parentPosition, int _parentRotations)
		{
			GameRandom gameRandom = GameRandomManager.Instance.CreateGameRandom(_parentPosition.ToString().GetHashCode());
			List<Marker> list = _parentPrefab.RotatePOIMarkers(true, _parentRotations);
			List<Marker> list2 = list.FindAll((Marker m) => m.MarkerType == Marker.MarkerTypes.POISpawn);
			if (list2.Count > 0)
			{
				for (int i = 0; i < list2.Count; i++)
				{
					Marker marker = list2[i];
					Vector2i vector2i = new Vector2i(marker.size.x, marker.size.z);
					Vector2i vector2i2 = new Vector2i(marker.startPos.x, marker.startPos.z) + vector2i / 2;
					Vector2i vector2i3 = vector2i;
					PrefabData wildernessPrefab = this.worldBuilder.PrefabManager.GetWildernessPrefab(this.worldBuilder.StreetTileShared.traderTag, marker.Tags, vector2i3, vector2i, new Vector2i(_parentPosition.x + vector2i2.x, _parentPosition.z + vector2i2.y), false);
					if (wildernessPrefab != null)
					{
						int num = _parentPosition.x + marker.startPos.x;
						int num2 = _parentPosition.z + marker.startPos.z;
						int num3 = (int)marker.Rotations;
						byte b = (byte)((_parentRotations + (int)wildernessPrefab.rotationToFaceNorth + num3) & 3);
						int num4 = wildernessPrefab.size.x;
						int num5 = wildernessPrefab.size.z;
						if (b == 1 || b == 3)
						{
							int num6 = num4;
							num4 = num5;
							num5 = num6;
						}
						if (num3 == 2)
						{
							num += vector2i.x / 2 - num4 / 2;
						}
						else if (num3 == 3)
						{
							num2 += vector2i.y / 2 - num5 / 2;
							num += vector2i.x;
							num -= num4;
						}
						else if (num3 == 0)
						{
							num += vector2i.x / 2 - num4 / 2;
							num2 += vector2i.y;
							num2 -= num5;
						}
						else if (num3 == 1)
						{
							num2 += vector2i.y / 2 - num5 / 2;
						}
						Vector3i vector3i = new Vector3i(num - this.worldBuilder.WorldSize / 2, _parentPosition.y + marker.startPos.y + wildernessPrefab.yOffset, num2 - this.worldBuilder.WorldSize / 2);
						PrefabManager prefabManager = this.worldBuilder.PrefabManager;
						int num7 = prefabManager.PrefabInstanceId;
						prefabManager.PrefabInstanceId = num7 + 1;
						PrefabDataInstance prefabDataInstance = new PrefabDataInstance(num7, vector3i, b, wildernessPrefab);
						this.AddPrefab(prefabDataInstance);
						this.worldBuilder.WildernessPrefabCount++;
						wildernessPrefab.RotatePOIMarkers(true, (int)b);
						this.SpawnMarkerPartsAndPrefabsWilderness(wildernessPrefab, new Vector3i(num, _parentPosition.y + marker.startPos.y + wildernessPrefab.yOffset, num2), (int)b);
					}
				}
			}
			List<Marker> list3 = list.FindAll((Marker m) => m.MarkerType == Marker.MarkerTypes.PartSpawn);
			if (list3.Count > 0)
			{
				List<string> list4 = new List<string>();
				for (int j = 0; j < list3.Count; j++)
				{
					if (!list4.Contains(list3[j].GroupName))
					{
						list4.Add(list3[j].GroupName);
					}
				}
				using (List<string>.Enumerator enumerator = list4.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string groupName = enumerator.Current;
						List<Marker> list5 = list3.FindAll((Marker m) => m.GroupName == groupName);
						float num8 = 1f;
						if (list5.Count > 1)
						{
							num8 = 0f;
							foreach (Marker marker2 in list5)
							{
								num8 += marker2.PartChanceToSpawn;
							}
						}
						float num9 = 0f;
						foreach (Marker marker3 in list5)
						{
							num9 += marker3.PartChanceToSpawn / num8;
							if (gameRandom.RandomRange(0f, 1f) <= num9 && (marker3.Tags.IsEmpty || this.worldBuilder.StreetTileShared.wildernessTag.Test_AnySet(marker3.Tags)))
							{
								PrefabData prefabByName = this.worldBuilder.PrefabManager.GetPrefabByName(marker3.PartToSpawn);
								if (prefabByName != null)
								{
									Vector3i vector3i2 = new Vector3i(_parentPosition.x + marker3.startPos.x - this.worldBuilder.WorldSize / 2, _parentPosition.y + marker3.startPos.y, _parentPosition.z + marker3.startPos.z - this.worldBuilder.WorldSize / 2);
									byte b2 = marker3.Rotations;
									if (b2 == 1)
									{
										b2 = 3;
									}
									else if (b2 == 3)
									{
										b2 = 1;
									}
									byte b3 = (byte)((_parentRotations + (int)prefabByName.rotationToFaceNorth + (int)b2) % 4);
									PrefabManager prefabManager2 = this.worldBuilder.PrefabManager;
									int num7 = prefabManager2.PrefabInstanceId;
									prefabManager2.PrefabInstanceId = num7 + 1;
									PrefabDataInstance prefabDataInstance2 = new PrefabDataInstance(num7, vector3i2, b3, prefabByName);
									this.AddPrefab(prefabDataInstance2);
									this.worldBuilder.WildernessPrefabCount++;
									this.SpawnMarkerPartsAndPrefabsWilderness(prefabByName, _parentPosition + marker3.startPos, (int)b3);
									break;
								}
								Log.Error("Part to spawn " + marker3.PartToSpawn + " not found!");
							}
						}
					}
				}
			}
			GameRandomManager.Instance.FreeGameRandom(gameRandom);
		}

		// Token: 0x0600BBAB RID: 48043 RVA: 0x004564E4 File Offset: 0x004546E4
		public int GetNumTownshipNeighbors()
		{
			int num = 0;
			StreetTile[] neighbors = this.GetNeighbors();
			for (int i = 0; i < neighbors.Length; i++)
			{
				if (neighbors[i].Township == this.Township)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x04008BFD RID: 35837
		public const int TileSize = 150;

		// Token: 0x04008BFE RID: 35838
		[PublicizedFrom(EAccessModifier.Private)]
		public const int TileSizeHalf = 75;

		// Token: 0x04008BFF RID: 35839
		[PublicizedFrom(EAccessModifier.Private)]
		public const float cDensityRadius = 190f;

		// Token: 0x04008C00 RID: 35840
		[PublicizedFrom(EAccessModifier.Private)]
		public const float cDensityBase = 6f;

		// Token: 0x04008C01 RID: 35841
		[PublicizedFrom(EAccessModifier.Private)]
		public const float cDensityMid = 20f;

		// Token: 0x04008C02 RID: 35842
		[PublicizedFrom(EAccessModifier.Private)]
		public const float cDensityMidScale = 1.3f;

		// Token: 0x04008C03 RID: 35843
		[PublicizedFrom(EAccessModifier.Private)]
		public const float cDensityBudget = 62f;

		// Token: 0x04008C04 RID: 35844
		[PublicizedFrom(EAccessModifier.Private)]
		public const float cDensityRetry = 18f;

		// Token: 0x04008C05 RID: 35845
		[PublicizedFrom(EAccessModifier.Private)]
		public const int cRadiationEdgeSize = 1;

		// Token: 0x04008C06 RID: 35846
		[PublicizedFrom(EAccessModifier.Private)]
		public const float cHeightDiffMax = 20f;

		// Token: 0x04008C07 RID: 35847
		[PublicizedFrom(EAccessModifier.Private)]
		public const int partDepthLimit = 20;

		// Token: 0x04008C08 RID: 35848
		[PublicizedFrom(EAccessModifier.Private)]
		public const int poiDepthLimit = 5;

		// Token: 0x04008C09 RID: 35849
		[PublicizedFrom(EAccessModifier.Private)]
		public const int cTilePadInside = 20;

		// Token: 0x04008C0A RID: 35850
		[PublicizedFrom(EAccessModifier.Private)]
		public const int cTileSizeInside = 110;

		// Token: 0x04008C0B RID: 35851
		[PublicizedFrom(EAccessModifier.Private)]
		public const float cSmoothFullRadius = 1.8f;

		// Token: 0x04008C0C RID: 35852
		[PublicizedFrom(EAccessModifier.Private)]
		public const float cSmoothFadeRadius = 3.2f;

		// Token: 0x04008C0D RID: 35853
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly WorldBuilder worldBuilder;

		// Token: 0x04008C0E RID: 35854
		public Township Township;

		// Token: 0x04008C0F RID: 35855
		public District District;

		// Token: 0x04008C10 RID: 35856
		public readonly List<PrefabDataInstance> StreetTilePrefabDatas = new List<PrefabDataInstance>();

		// Token: 0x04008C11 RID: 35857
		public readonly Vector2i GridPosition;

		// Token: 0x04008C12 RID: 35858
		public readonly Vector2i WorldPosition;

		// Token: 0x04008C13 RID: 35859
		public readonly Vector2i WorldPositionCenter;

		// Token: 0x04008C14 RID: 35860
		public readonly Rect Area;

		// Token: 0x04008C15 RID: 35861
		public bool OverlapsRadiation;

		// Token: 0x04008C16 RID: 35862
		public bool OverlapsBiomes;

		// Token: 0x04008C17 RID: 35863
		public bool HasSteepSlope;

		// Token: 0x04008C18 RID: 35864
		public bool AllIsWater;

		// Token: 0x04008C19 RID: 35865
		public bool HasTrader;

		// Token: 0x04008C1A RID: 35866
		public bool HasFeature;

		// Token: 0x04008C1B RID: 35867
		public Vector2i WildernessPOIPos;

		// Token: 0x04008C1C RID: 35868
		public Vector2i WildernessPOICenter;

		// Token: 0x04008C1D RID: 35869
		public Vector2i WildernessPOISize;

		// Token: 0x04008C1E RID: 35870
		public int WildernessPOIHeight;

		// Token: 0x04008C1F RID: 35871
		[PublicizedFrom(EAccessModifier.Private)]
		public Vector2i[] highwayExitPositions;

		// Token: 0x04008C20 RID: 35872
		[PublicizedFrom(EAccessModifier.Private)]
		public int RoadShape;

		// Token: 0x04008C21 RID: 35873
		public int ConnectedExits;

		// Token: 0x04008C22 RID: 35874
		public readonly List<Vector2i> UsedExitList = new List<Vector2i>();

		// Token: 0x04008C23 RID: 35875
		public readonly List<Path> ConnectedHighways = new List<Path>();

		// Token: 0x04008C24 RID: 35876
		[PublicizedFrom(EAccessModifier.Private)]
		public List<Bounds> partBounds = new List<Bounds>();

		// Token: 0x04008C25 RID: 35877
		[PublicizedFrom(EAccessModifier.Private)]
		public int rotations;

		// Token: 0x04008C26 RID: 35878
		[PublicizedFrom(EAccessModifier.Private)]
		public StreetTile[] neighbors4Way;

		// Token: 0x04008C27 RID: 35879
		[PublicizedFrom(EAccessModifier.Private)]
		public StreetTile[] neighborsDiagonal;

		// Token: 0x04008C28 RID: 35880
		[PublicizedFrom(EAccessModifier.Private)]
		public StreetTile[] neighbors8Way;

		// Token: 0x04008C29 RID: 35881
		public bool Used;

		// Token: 0x04008C2A RID: 35882
		[PublicizedFrom(EAccessModifier.Private)]
		public bool isFullyBlocked;

		// Token: 0x04008C2B RID: 35883
		[PublicizedFrom(EAccessModifier.Private)]
		public bool isPartBlocked;

		// Token: 0x04008C2C RID: 35884
		[PublicizedFrom(EAccessModifier.Private)]
		public static List<StreetTile> tempTiles = new List<StreetTile>();

		// Token: 0x04008C2D RID: 35885
		[PublicizedFrom(EAccessModifier.Private)]
		public static List<StreetTile> tempTiles2 = new List<StreetTile>();

		// Token: 0x0200179E RID: 6046
		[PublicizedFrom(EAccessModifier.Private)]
		public enum RoadShapeTypes
		{
			// Token: 0x04008C2F RID: 35887
			straight,
			// Token: 0x04008C30 RID: 35888
			t,
			// Token: 0x04008C31 RID: 35889
			intersection,
			// Token: 0x04008C32 RID: 35890
			cap,
			// Token: 0x04008C33 RID: 35891
			corner
		}
	}
}
