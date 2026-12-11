using System;
using System.Collections.Generic;
using System.IO;

namespace SDF
{
	// Token: 0x020016EC RID: 5868
	public class SdfFile
	{
		// Token: 0x0600B7E3 RID: 47075 RVA: 0x004422B6 File Offset: 0x004404B6
		public SdfFile(string path)
		{
			this.data = new SdfData();
			this.filePath = path;
		}

		// Token: 0x0600B7E4 RID: 47076 RVA: 0x004422D0 File Offset: 0x004404D0
		public void Load()
		{
			try
			{
				this.valuesChanged = false;
				if (SdFile.Exists(this.filePath))
				{
					using (Stream stream = SdFile.Open(this.filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
					{
						this.data.Nodes = SdfReader.Read(stream);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error("Error opening SDF file: " + ex.Message);
			}
		}

		// Token: 0x0600B7E5 RID: 47077 RVA: 0x00442358 File Offset: 0x00440558
		public void Save()
		{
			try
			{
				if (this.valuesChanged)
				{
					if (!SdDirectory.Exists(Path.GetDirectoryName(this.filePath)))
					{
						SdDirectory.CreateDirectory(Path.GetDirectoryName(this.filePath));
					}
					using (Stream stream = SdFile.Open(this.filePath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read))
					{
						SdfWriter.Write(stream, this.data.Nodes);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex, "Error opening SDF file:", "SDF", new SdtdErrorCodes?(SdtdErrorCodes.FileWriteError));
			}
		}

		// Token: 0x0600B7E6 RID: 47078 RVA: 0x004423F8 File Offset: 0x004405F8
		public void Set(string name, int val)
		{
			this.data.Add(new SdfInt(name, val));
			this.valuesChanged = true;
		}

		// Token: 0x0600B7E7 RID: 47079 RVA: 0x00442414 File Offset: 0x00440614
		public void Set(string name, float val)
		{
			this.data.Add(new SdfFloat(name, val));
			this.valuesChanged = true;
		}

		// Token: 0x0600B7E8 RID: 47080 RVA: 0x00442430 File Offset: 0x00440630
		public void Set(string name, string val)
		{
			this.Set(name, val, false);
		}

		// Token: 0x0600B7E9 RID: 47081 RVA: 0x0044243B File Offset: 0x0044063B
		public void Set(string name, string val, bool isBinary)
		{
			if (!isBinary)
			{
				this.data.Add(new SdfString(name, val));
			}
			else
			{
				this.data.Add(new SdfBinary(name, val));
			}
			this.valuesChanged = true;
		}

		// Token: 0x0600B7EA RID: 47082 RVA: 0x0044246F File Offset: 0x0044066F
		public void Set(string name, byte[] byteArray)
		{
			this.data.Add(new SdfByteArray(name, byteArray));
		}

		// Token: 0x0600B7EB RID: 47083 RVA: 0x00442484 File Offset: 0x00440684
		public void Set(string name, bool val)
		{
			this.data.Add(new SdfBool(name, val));
			this.valuesChanged = true;
		}

		// Token: 0x0600B7EC RID: 47084 RVA: 0x004424A0 File Offset: 0x004406A0
		public float? GetFloat(string name)
		{
			return this.data.GetFloat(name);
		}

		// Token: 0x0600B7ED RID: 47085 RVA: 0x004424AE File Offset: 0x004406AE
		public int? GetInt(string name)
		{
			return this.data.GetInt(name);
		}

		// Token: 0x0600B7EE RID: 47086 RVA: 0x004424BC File Offset: 0x004406BC
		public string GetString(string name)
		{
			return this.GetString(name, false);
		}

		// Token: 0x0600B7EF RID: 47087 RVA: 0x004424C6 File Offset: 0x004406C6
		public string GetString(string name, bool isBinary)
		{
			if (!isBinary)
			{
				return this.data.GetString(name);
			}
			return Utils.FromBase64(this.data.GetString(name));
		}

		// Token: 0x0600B7F0 RID: 47088 RVA: 0x004424E9 File Offset: 0x004406E9
		public byte[] GetByteArray(string name)
		{
			return this.data.GetByteArray(name);
		}

		// Token: 0x0600B7F1 RID: 47089 RVA: 0x004424F7 File Offset: 0x004406F7
		public bool? GetBool(string name)
		{
			return this.data.GetBool(name);
		}

		// Token: 0x0600B7F2 RID: 47090 RVA: 0x00442505 File Offset: 0x00440705
		public void Remove(string name)
		{
			this.data.Remove(name);
			this.valuesChanged = true;
		}

		// Token: 0x0600B7F3 RID: 47091 RVA: 0x0044251C File Offset: 0x0044071C
		public string[] GetKeys()
		{
			string[] array = new string[this.data.Nodes.Count];
			this.data.Nodes.CopyKeysTo<string, SdfTag>(array);
			return array;
		}

		// Token: 0x0600B7F4 RID: 47092 RVA: 0x00442554 File Offset: 0x00440754
		public string[] GetStoredGamePrefs()
		{
			string[] array = new string[this.data.Nodes.Count];
			this.data.Nodes.CopyKeysTo<string, SdfTag>(array);
			return array;
		}

		// Token: 0x0600B7F5 RID: 47093 RVA: 0x0044258C File Offset: 0x0044078C
		public void CopyFrom(SdfFile other)
		{
			foreach (KeyValuePair<string, SdfTag> keyValuePair in other.data.Nodes)
			{
				string text;
				SdfTag sdfTag;
				keyValuePair.Deconstruct(out text, out sdfTag);
				string text2 = text;
				SdfTag sdfTag2 = sdfTag;
				this.data.Nodes[text2] = sdfTag2;
			}
			this.valuesChanged = true;
		}

		// Token: 0x04008993 RID: 35219
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly SdfData data;

		// Token: 0x04008994 RID: 35220
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly string filePath;

		// Token: 0x04008995 RID: 35221
		[PublicizedFrom(EAccessModifier.Private)]
		public bool valuesChanged;
	}
}
