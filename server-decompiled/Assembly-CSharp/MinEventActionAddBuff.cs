using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Services.Analytics;
using Services.Analytics.Events;
using UnityEngine.Scripting;

// Token: 0x020006D9 RID: 1753
[Preserve]
public class MinEventActionAddBuff : MinEventActionBuffModifierBase
{
	// Token: 0x06003688 RID: 13960 RVA: 0x001675F0 File Offset: 0x001657F0
	public override void Execute(MinEventParams _params)
	{
		bool flag = !_params.Self.isEntityRemote | _params.IsLocal;
		int num = -1;
		if (_params.Buff != null)
		{
			num = _params.Buff.InstigatorId;
		}
		if (num == -1)
		{
			num = _params.Self.entityId;
		}
		ItemValue itemValue = _params.ItemValue;
		for (int i = 0; i < this.targets.Count; i++)
		{
			string[] array = this.buffNames;
			if (this.buffOneOnly && this.buffWeights != null)
			{
				float randomFloat = this.targets[i].rand.RandomFloat;
				float num2 = 0f;
				for (int j = 0; j < this.buffWeights.Length; j++)
				{
					num2 += this.buffWeights[j];
					if (num2 >= randomFloat)
					{
						array = new string[] { this.buffNames[j] };
						break;
					}
				}
			}
			else if (this.buffWeights != null)
			{
				List<string> list = new List<string>();
				for (int k = 0; k < this.buffWeights.Length; k++)
				{
					float randomFloat2 = this.targets[i].rand.RandomFloat;
					if (this.buffWeights[k] >= randomFloat2)
					{
						list.Add(this.buffNames[k]);
					}
				}
				array = list.ToArray();
			}
			foreach (string text in array)
			{
				BuffClass buff3 = BuffManager.GetBuff(text);
				if (buff3 != null)
				{
					if (this.durationAltered && this.cvarRef)
					{
						if (this.targets[i].Buffs.HasCustomVar(this.refCvarName))
						{
							this.duration = this.targets[i].Buffs.GetCustomVar(this.refCvarName);
						}
						else
						{
							this.duration = buff3.InitialDurationMax;
						}
					}
					if (this.durationAltered)
					{
						EntityBuffs buffs = this.targets[i].Buffs;
						string text2 = text;
						int num3 = num;
						bool flag2 = flag;
						bool flag3 = false;
						float num4 = this.duration;
						string text3;
						if (itemValue == null)
						{
							text3 = null;
						}
						else
						{
							ItemClass itemClass = itemValue.ItemClass;
							text3 = ((itemClass != null) ? itemClass.Name : null);
						}
						buffs.AddBuff(text2, num3, flag2, flag3, num4, text3);
					}
					else
					{
						EntityBuffs buffs2 = this.targets[i].Buffs;
						string text4 = text;
						int num5 = num;
						bool flag4 = flag;
						bool flag5 = false;
						float num6 = -1f;
						string text5;
						if (itemValue == null)
						{
							text5 = null;
						}
						else
						{
							ItemClass itemClass2 = itemValue.ItemClass;
							text5 = ((itemClass2 != null) ? itemClass2.Name : null);
						}
						buffs2.AddBuff(text4, num5, flag4, flag5, num6, text5);
						EntityPlayerLocal entityPlayerLocal = _params.Self as EntityPlayerLocal;
						BuffValue buff2 = _params.Buff;
						if (entityPlayerLocal != null && buff2 != null && !Helper.IsEditingOrPlaytesting())
						{
							if (!Helper.IsBuffEventValidOrNew(buff2))
							{
								return;
							}
							BuffClass buffClass = buff2.BuffClass;
							IEnumerable<PlayerStateEventData.ActiveConditionData> enumerable = entityPlayerLocal.Buffs.ActiveBuffs.Select<BuffValue, PlayerStateEventData.ActiveConditionData>((BuffValue buff) => new PlayerStateEventData.ActiveConditionData
							{
								ConditionName = buff.BuffName
							});
							PlayerStateEventData playerStateEventData = new PlayerStateEventData();
							playerStateEventData.ServerId = Helper.GetServerId();
							playerStateEventData.SaveId = Helper.GetSaveID();
							playerStateEventData.StateTimestamp = DateTime.UtcNow.ToString("O");
							playerStateEventData.ElapsedTime = (int)(entityPlayerLocal.totalTimePlayed * 60f);
							playerStateEventData.TriggerReason = PlayerStateEventData.triggerReasons.ConditionReset.ToString();
							playerStateEventData.TriggerSource = buffClass.DamageType.ToString();
							playerStateEventData.ConditionsAdded = null;
							playerStateEventData.ConditionsRemoved = null;
							playerStateEventData.ActiveConditions = enumerable;
							Helper.SetUseDateTimeForBuff(buff2, DateTime.UtcNow);
						}
					}
				}
			}
		}
	}

	// Token: 0x06003689 RID: 13961 RVA: 0x0016795C File Offset: 0x00165B5C
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "duration")
		{
			if (_attribute.Value.StartsWith("@"))
			{
				this.cvarRef = true;
				this.refCvarName = _attribute.Value.Substring(1);
			}
			else
			{
				this.duration = StringParsers.ParseFloat(_attribute.Value, 0, -1, NumberStyles.Any);
			}
			this.durationAltered = true;
			return true;
		}
		return flag;
	}

	// Token: 0x04002BCF RID: 11215
	[PublicizedFrom(EAccessModifier.Private)]
	public float duration;

	// Token: 0x04002BD0 RID: 11216
	[PublicizedFrom(EAccessModifier.Private)]
	public bool durationAltered;

	// Token: 0x04002BD1 RID: 11217
	[PublicizedFrom(EAccessModifier.Private)]
	public bool cvarRef;

	// Token: 0x04002BD2 RID: 11218
	[PublicizedFrom(EAccessModifier.Private)]
	public string refCvarName = string.Empty;
}
