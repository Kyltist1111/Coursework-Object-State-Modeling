using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ValueInDEC : MonoBehaviour
{
	private readonly int RoundM = 4;

	private readonly int Rounda = 7;

	private DataTable dTablePlus;

	private DataTable dTableMin;

	private DataTable dTableReal;

	public GameObject EmptyText;

	public GameObject EmptyCol;

	private VisualTableCode visualTableCode;

	private ButtonInLoad buttonInLoad;

	public List<float> delta;

	private void Start()
	{
		visualTableCode = ((Component)this).GetComponent<VisualTableCode>();
		buttonInLoad = ((Component)this).GetComponent<ButtonInLoad>();
	}

	public void TypeTable()
	{
		DataTable dTable = visualTableCode.dTable;
		dTableReal = dTable.Clone();
		dTablePlus = dTable.Clone();
		dTableMin = dTable.Clone();
		foreach (DataRow row in dTable.Rows)
		{
			dTableReal.ImportRow(row);
			dTablePlus.ImportRow(row);
			dTableMin.ImportRow(row);
		}
		foreach (DataRow row2 in dTablePlus.Rows)
		{
			for (int i = 1; i < dTablePlus.Columns.Count; i++)
			{
				row2[i] = (float)row2[i] + buttonInLoad.E;
			}
		}
		foreach (DataRow row3 in dTableMin.Rows)
		{
			for (int j = 1; j < dTableMin.Columns.Count; j++)
			{
				row3[j] = (float)row3[j] - buttonInLoad.E;
			}
		}
		Debug.Log((object)"Полная таблица собрана");
	}

	public void PartTypeTable(List<int> points)
	{
		DataTable dTable = visualTableCode.dTable;
		dTableReal = new DataTable();
		dTableMin = new DataTable();
		dTablePlus = new DataTable();
		dTableReal.Columns.Add(dTable.Columns[0].ColumnName, dTable.Columns[0].DataType);
		dTableMin.Columns.Add(dTable.Columns[0].ColumnName, dTable.Columns[0].DataType);
		dTablePlus.Columns.Add(dTable.Columns[0].ColumnName, dTable.Columns[0].DataType);
		for (int i = 0; i < points.Count; i++)
		{
			dTableReal.Columns.Add(dTable.Columns[points[i]].ColumnName, dTable.Columns[points[i]].DataType);
			dTableMin.Columns.Add(dTable.Columns[points[i]].ColumnName, dTable.Columns[points[i]].DataType);
			dTablePlus.Columns.Add(dTable.Columns[points[i]].ColumnName, dTable.Columns[points[i]].DataType);
		}
		foreach (DataRow row in dTable.Rows)
		{
			DataRow dataRow2 = dTableReal.NewRow();
			dataRow2[0] = row[0];
			for (int j = 0; j < points.Count; j++)
			{
				dataRow2[j + 1] = row[points[j]];
			}
			dTableReal.Rows.Add(dataRow2);
		}
		foreach (DataRow row2 in dTable.Rows)
		{
			DataRow dataRow4 = dTablePlus.NewRow();
			dataRow4[0] = row2[0];
			for (int k = 0; k < points.Count; k++)
			{
				dataRow4[k + 1] = (float)row2[points[k]] + buttonInLoad.E;
			}
			dTablePlus.Rows.Add(dataRow4);
		}
		foreach (DataRow row3 in dTable.Rows)
		{
			DataRow dataRow6 = dTableMin.NewRow();
			dataRow6[0] = row3[0];
			for (int l = 0; l < points.Count; l++)
			{
				dataRow6[l + 1] = (float)row3[points[l]] - buttonInLoad.E;
			}
			dTableMin.Rows.Add(dataRow6);
		}
		Debug.Log((object)"Блок таблицы собран");
	}

	public void ZTable(int point_number)
	{
		DataTable dTable = visualTableCode.dTable;
		dTableReal = new DataTable();
		dTableReal.Columns.Add(dTable.Columns[0].ColumnName, dTable.Columns[0].DataType);
		dTableReal.Columns.Add(dTable.Columns[point_number].ColumnName, dTable.Columns[point_number].DataType);
		foreach (DataRow row in dTable.Rows)
		{
			DataRow dataRow2 = dTableReal.NewRow();
			dataRow2[0] = row[0];
			dataRow2[1] = row[point_number];
			dTableReal.Rows.Add(dataRow2);
		}
		Debug.Log((object)"Точка таблицы собрана");
	}

	public void FullValueInTable(DataTable importTable, string type, string sign, float A)
	{
		DataTable dataTable;
		if (sign == "+")
		{
			dataTable = dTablePlus;
		}
		else
		{
			dataTable = ((!(sign == "-")) ? dTableReal : dTableMin);
		}
		switch (type)
		{
		case "M":
		{
			List<double> list11 = ValueM(dataTable);
			importTable.Columns.Add("M" + sign, typeof(string));
			while (importTable.Rows.Count < list11.Count)
			{
				importTable.Rows.Add();
			}
			for (int num6 = 0; num6 < list11.Count; num6++)
			{
				importTable.Rows[num6]["M" + sign] = Math.Round(list11[num6], RoundM);
			}
			break;
		}
		case "a":
		{
			List<double> list10 = Valuea(dataTable);
			importTable.Columns.Add("a" + sign, typeof(string));
			while (importTable.Rows.Count < list10.Count)
			{
				importTable.Rows.Add();
			}
			for (int num5 = 0; num5 < list10.Count; num5++)
			{
				importTable.Rows[num5]["a" + sign] = list10[num5];
			}
			break;
		}
		case "smoothM":
		{
			List<double> list7 = Smooth(ValueM(dataTable), A);
			string arg;
			switch (sign)
			{
			case "+":
			case "-":
			case "":
				arg = "M";
				break;
			default:
				arg = "";
				break;
			}
			importTable.Columns.Add($"Smooth {arg}{sign} при А = {A}", typeof(string));
			while (importTable.Rows.Count < list7.Count)
			{
				importTable.Rows.Add();
			}
			for (int m = 0; m < list7.Count; m++)
			{
				importTable.Rows[m][$"Smooth {arg}{sign} при А = {A}"] = Math.Round(list7[m], RoundM);
			}
			break;
		}
		case "smootha":
		{
			List<double> list5 = Valuea(dataTable);
			list5.RemoveAt(0);
			List<double> list6 = Smooth(list5, A);
			importTable.Columns.Add($"Smooth a{sign} при А = {A}", typeof(string));
			while (importTable.Rows.Count < list6.Count)
			{
				importTable.Rows.Add();
			}
			for (int l = 0; l < list6.Count; l++)
			{
				importTable.Rows[l][$"Smooth a{sign} при А = {A}"] = Math.Round(list6[l], Rounda);
			}
			break;
		}
		case "tableZ":
		{
			for (int num3 = 0; num3 < dataTable.Columns.Count; num3++)
			{
				importTable.Columns.Add(dataTable.Columns[num3].ColumnName, typeof(string));
			}
			foreach (DataRow row in dataTable.Rows)
			{
				DataRow dataRow4 = importTable.NewRow();
				for (int num4 = 0; num4 < dataTable.Columns.Count; num4++)
				{
					dataRow4[num4] = row[num4]?.ToString();
				}
				importTable.Rows.Add(dataRow4);
			}
			if (sign == "+")
			{
				importTable.Columns[0].ColumnName += "+";
			}
			else if (sign == "-")
			{
				importTable.Columns[0].ColumnName += "-";
			}
			break;
		}
		case "onlyM":
		{
			List<double> list4 = Smooth(ValueM(dataTable), A);
			importTable.Rows.Add();
			if (sign == "z")
			{
				DataRowCollection rows2 = importTable.Rows;
				rows2[rows2.Count - 1][1] = Math.Round(list4[list4.Count - 1], RoundM);
			}
			else
			{
				DataRowCollection rows3 = importTable.Rows;
				rows3[rows3.Count - 1]["M" + sign] = Math.Round(list4[list4.Count - 1], RoundM);
			}
			break;
		}
		case "onlya":
		{
			List<double> list = Valuea(dataTable);
			list.RemoveAt(0);
			List<double> list2 = Smooth(list, A);
			DataRowCollection rows = importTable.Rows;
			rows[rows.Count - 1]["a" + sign] = Math.Round(list2[list2.Count - 1], Rounda);
			break;
		}
		case "Эпохаcol":
		{
			if (sign == "M")
			{
				importTable.Columns.Add(dataTable.Columns[0].ColumnName, typeof(string));
				{
					foreach (DataRow row2 in dataTable.Rows)
					{
						DataRow dataRow2 = importTable.NewRow();
						dataRow2[0] = row2[0]?.ToString();
						importTable.Rows.Add(dataRow2);
					}
					break;
				}
			}
			importTable.Columns.Add(dataTable.Columns[0].ColumnName, typeof(string));
			for (int num2 = 1; num2 < dataTable.Rows.Count; num2++)
			{
				importTable.Rows.Add(dataTable.Rows[num2][0].ToString());
			}
			break;
		}
		case "r":
		{
			List<double> list3 = Valuer(A);
			importTable.Columns.Add("r", typeof(string));
			while (importTable.Rows.Count < list3.Count)
			{
				importTable.Rows.Add();
			}
			for (int k = 0; k < list3.Count; k++)
			{
				importTable.Rows[k]["r"] = Math.Round(list3[k], 6);
			}
			break;
		}
		case "L":
		{
			List<double> list8 = ValueL(A);
			List<double> list9 = Valuer(A);
			importTable.Columns.Add("L", typeof(string));
			while (importTable.Rows.Count < list8.Count)
			{
				importTable.Rows.Add();
			}
			for (int n = 0; n < list8.Count; n++)
			{
				importTable.Rows[n]["L"] = Math.Round(list8[n], 6);
			}
			importTable.Columns.Add("Состояние", typeof(string));
			for (int num = 0; num < list8.Count; num++)
			{
				if (Math.Round(list8[num], 6) < Math.Round(list9[num], 6))
				{
					importTable.Rows[num]["Состояние"] = "Стабильное";
				}
				else if (Math.Round(list8[num], 6) == Math.Round(list9[num], 6))
				{
					importTable.Rows[num]["Состояние"] = "ПредАВАРИЙНОЕ";
				}
				else
				{
					importTable.Rows[num]["Состояние"] = "АВАРИЙНОЕ";
				}
			}
			break;
		}
		case "delta4":
		{
			delta = ValueDelta(dataTable);
			importTable.Columns.Add("delta", typeof(string));
			while (importTable.Rows.Count < delta.Count)
			{
				importTable.Rows.Add();
			}
			for (int i = 0; i < delta.Count; i++)
			{
				importTable.Rows[i]["delta"] = delta[i];
			}
			importTable.Columns.Add("Состояние", typeof(string));
			for (int j = 0; j < delta.Count; j++)
			{
				if (Math.Round(delta[j], 4) < Math.Round(buttonInLoad.E + 0.002f, 4))
				{
					importTable.Rows[j]["Состояние"] = "Стабильное";
				}
				else if (Math.Round(delta[j], 4) == Math.Round(buttonInLoad.E + 0.002f, 4))
				{
					importTable.Rows[j]["Состояние"] = "ПредАВАРИЙНОЕ";
				}
				else
				{
					importTable.Rows[j]["Состояние"] = "АВАРИЙНОЕ";
				}
			}
			break;
		}
		default:
			Debug.Log((object)"Неккоректный ввод данных");
			break;
		}
	}

	private List<double> ValueM(DataTable inputTable)
	{
		List<double> list = new List<double>();
		foreach (DataRow row in inputTable.Rows)
		{
			List<double> list2 = new List<double>();
			for (int i = 1; i < inputTable.Columns.Count; i++)
			{
				list2.Add(double.Parse(row[i].ToString()));
			}
			list.Add(CalculateSumOfSquares(list2));
		}
		return list;
	}

	private double CalculateSumOfSquares(List<double> numbers)
	{
		return Math.Pow(numbers.Select((double x) => x * x).Sum(), 0.5);
	}

	private List<double> Valuea(DataTable inputTable)
	{
		List<double> list = ValueM(inputTable);
		List<double> list2 = new List<double>();
		list2.Add(0.0);
		List<decimal> list3 = new List<decimal>();
		for (int i = 1; i < inputTable.Columns.Count; i++)
		{
			list3.Add(decimal.Parse(inputTable.Rows[0][i].ToString()));
		}
		decimal num = (decimal)list[0];
		for (int j = 1; j < inputTable.Rows.Count; j++)
		{
			List<decimal> list4 = new List<decimal>();
			for (int k = 1; k < inputTable.Columns.Count; k++)
			{
				list4.Add(decimal.Parse(inputTable.Rows[j][k].ToString()));
			}
			decimal num2 = CalculateSumOfProduct(list3, list4);
			decimal num3 = (decimal)list[j];
			decimal num4 = Math.Round(num * num3, 9);
			double item = Math.Floor(Math.Acos((double)(num2 / num4)) * Math.Pow(10.0, Rounda)) / Math.Pow(10.0, Rounda);
			list2.Add(item);
		}
		return list2;
	}

	private decimal CalculateSumOfProduct(List<decimal> list1, List<decimal> list2)
	{
		if (list1.Count != list2.Count)
		{
			Debug.Log((object)"Списки имеют разную длину");
			Debug.Log((object)("Длина 1 списка" + list1.Count));
			Debug.Log((object)("Длина 2 списка" + list2.Count));
			return 0m;
		}
		return list1.Zip(list2, (decimal x, decimal y) => x * y).Sum();
	}

	private List<double> Smooth(List<double> ListValue, float A)
	{
		List<double> list = new List<double>();
		double num = ListValue.Average();
		double item = (double)A * ListValue[0] + (double)(1f - A) * num;
		list.Add(item);
		for (int i = 1; i < ListValue.Count; i++)
		{
			double item2 = (double)A * ListValue[i] + (double)(1f - A) * list[i - 1];
			list.Add(item2);
		}
		double num2 = list.Average();
		double item3 = (double)A * num2 + (double)(1f - A) * list[list.Count - 1];
		list.Add(item3);
		return list;
	}

	private List<double> Valuer(float A)
	{
		List<double> list = Smooth(ValueM(dTablePlus), A);
		List<double> list2 = Smooth(ValueM(dTableMin), A);
		if (list.Count != list2.Count)
		{
			Debug.Log((object)"Списки не равны");
		}
		List<double> list3 = new List<double>();
		for (int i = 0; i < list2.Count; i++)
		{
			list3.Add(Math.Abs((list[i] - list2[i]) / 2.0));
		}
		return list3;
	}

	private List<double> ValueL(float A)
	{
		List<double> list = Smooth(ValueM(dTableReal), A);
		double num = list[0];
		List<double> list2 = new List<double>();
		for (int i = 0; i < list.Count; i++)
		{
			list2.Add(Math.Abs(list[i] - num));
		}
		return list2;
	}

	private List<float> ValueDelta(DataTable inputTable)
	{
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		FullValueInTable(inputTable, "onlyM", "z", buttonInLoad.A);
		foreach (DataRow row in inputTable.Rows)
		{
			list.Add((float)row[1]);
		}
		float num = list[0];
		for (int i = 0; i < list.Count; i++)
		{
			float item = (float)Math.Round(Math.Abs(list[i] - num), 4);
			list2.Add(item);
		}
		return list2;
	}

	public void PrintVisualTableText(DataTable dataTable, RectTransform content)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		if (((Component)content).transform.childCount > 0)
		{
			for (int i = 0; i < ((Component)content).transform.childCount; i++)
			{
				Object.Destroy((Object)(object)((Component)((Component)content).transform.GetChild(i)).gameObject);
			}
		}
		for (int j = 0; j < dataTable.Columns.Count; j++)
		{
			GameObject val = Object.Instantiate<GameObject>(EmptyCol);
			val.transform.SetParent((Transform)(object)content, false);
			((Object)val).name = "Столбец " + j;
			for (int k = -1; k < dataTable.Rows.Count; k++)
			{
				GameObject val2 = Object.Instantiate<GameObject>(EmptyText);
				val2.transform.SetParent(val.transform);
				val2.transform.localScale = Vector3.one;
				Text componentInChildren = val2.GetComponentInChildren<Text>();
				if (k == -1)
				{
					((Object)val2).name = "Header";
					componentInChildren.text = dataTable.Columns[j].ToString();
				}
				else
				{
					((Object)val2).name = "Строчка " + k;
					componentInChildren.text = dataTable.Rows[k][j].ToString();
				}
				Vector3 localScale = val2.transform.localScale;
				localScale.z = 0f;
				val2.transform.localPosition = localScale;
			}
		}
	}
}
