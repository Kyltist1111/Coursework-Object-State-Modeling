using System.Collections.Generic;
using System.Data;
using UnityEngine;
using UnityEngine.UI;

public class Lvl2 : MonoBehaviour
{
	public GameObject PrefabPanelPoint;

	public GameObject PrefabPanelBlock;

	public int[] countPointInBlock;

	public Dropdown Blocks1DD;

	public Dropdown TypeZMA2LVL;

	public RectTransform ContentTableAndGraphs1_2LVL;

	public GameObject GrapthZMA2LVL;

	public GameObject CloseTable1;

	public Dropdown Blocks2DD;

	public GameObject CloseTable2;

	public Dropdown M_Or_A_DD2LVL;

	public Dropdown SignM_Or_A_dd2LVL;

	public RectTransform ContentTableAndGraphs2_2LVL;

	public GameObject GrapthПрогноз2LVL;

	public Dropdown Blocks3DD;

	public RectTransform ContentTableAndGraphs3_2LVL;

	public GameObject CloseTable3;

	private ButtonInLoad buttonInLoad;

	private ValueInDEC valueInDEC;

	private HorizontalScrollView horizontalScrollView;

	private Lvl1 lvl1;

	private Graphs graphs;

	private Dropdown BlockDD;

	private void Start()
	{
		buttonInLoad = ((Component)this).GetComponent<ButtonInLoad>();
		valueInDEC = ((Component)this).GetComponent<ValueInDEC>();
		horizontalScrollView = ((Component)this).GetComponent<HorizontalScrollView>();
		lvl1 = ((Component)this).GetComponent<Lvl1>();
		graphs = ((Component)this).GetComponent<Graphs>();
	}

	public void FullPanelBlock()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		CloseAllTableLVL2();
		if (GameObject.Find("ContentBlocks").transform.childCount != 0)
		{
			foreach (Transform item in GameObject.Find("ContentBlocks").transform)
			{
				Object.Destroy((Object)(object)((Component)item).gameObject);
			}
		}
		for (int i = 1; i <= buttonInLoad.CountBlocks; i++)
		{
			GameObject val = Object.Instantiate<GameObject>(PrefabPanelBlock);
			string text = i switch
			{
				1 => "А", 
				2 => "Б", 
				3 => "В", 
				4 => "Г", 
				5 => "Д", 
				_ => "N", 
			};
			((Component)val.transform.Find("Text nameBlock")).GetComponent<Text>().text = text + " = (0)";
			val.transform.SetParent(GameObject.Find("ContentBlocks").transform, false);
			((Object)val).name = text;
		}
	}

	public void AllPointsInSpisok()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		CloseAllTableLVL2();
		if (GameObject.Find("ContentPoints").transform.childCount != 0)
		{
			foreach (Transform item in GameObject.Find("ContentPoints").transform)
			{
				Object.Destroy((Object)(object)((Component)item).gameObject);
			}
		}
		for (int i = 1; i <= buttonInLoad.CountDetectors; i++)
		{
			GameObject val = Object.Instantiate<GameObject>(PrefabPanelPoint);
			((Object)val).name = i.ToString();
			((Component)val.transform.Find("TextPoint")).GetComponent<Text>().text = i.ToString();
			val.transform.SetParent(GameObject.Find("ContentPoints").transform, false);
		}
	}

	public void FullBlocksDropDowns()
	{
		Blocks1DD.ClearOptions();
		Blocks2DD.ClearOptions();
		Blocks3DD.ClearOptions();
		switch (buttonInLoad.CountBlocks)
		{
		case 1:
		{
			List<string> list6 = new List<string> { "Block А" };
			Blocks1DD.AddOptions(list6);
			Blocks2DD.AddOptions(list6);
			Blocks3DD.AddOptions(list6);
			break;
		}
		case 2:
		{
			List<string> list5 = new List<string> { "Block А", "Block Б" };
			Blocks1DD.AddOptions(list5);
			Blocks2DD.AddOptions(list5);
			Blocks3DD.AddOptions(list5);
			break;
		}
		case 3:
		{
			List<string> list4 = new List<string> { "Block А", "Block Б", "Block В" };
			Blocks1DD.AddOptions(list4);
			Blocks2DD.AddOptions(list4);
			Blocks3DD.AddOptions(list4);
			break;
		}
		case 4:
		{
			List<string> list3 = new List<string> { "Block А", "Block Б", "Block В", "Block Г" };
			Blocks1DD.AddOptions(list3);
			Blocks2DD.AddOptions(list3);
			Blocks3DD.AddOptions(list3);
			break;
		}
		case 5:
		{
			List<string> list2 = new List<string> { "Block А", "Block Б", "Block В", "Block Г", "Block Д" };
			Blocks1DD.AddOptions(list2);
			Blocks2DD.AddOptions(list2);
			Blocks3DD.AddOptions(list2);
			break;
		}
		default:
		{
			List<string> list = new List<string> { "Block А", "Block Б", "Block В", "Block Г", "Block Д", "Block N" };
			Blocks1DD.AddOptions(list);
			Blocks2DD.AddOptions(list);
			Blocks3DD.AddOptions(list);
			break;
		}
		}
	}

	public void SeparateBlock()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected Obj, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected Obj, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected Obj, but got Unknown
		List<int> list = new List<int>();
		switch (BlockDD.value)
		{
		case 0:
			foreach (Transform item in GameObject.Find("А/Scroll View PointsSpisok/Viewport/ContentBlockPoints").transform)
			{
				Transform val6 = item;
				list.Add(int.Parse(((Object)val6).name));
			}
			break;
		case 1:
			foreach (Transform item2 in GameObject.Find("Б/Scroll View PointsSpisok/Viewport/ContentBlockPoints").transform)
			{
				Transform val5 = item2;
				list.Add(int.Parse(((Object)val5).name));
			}
			break;
		case 2:
			foreach (Transform item3 in GameObject.Find("В/Scroll View PointsSpisok/Viewport/ContentBlockPoints").transform)
			{
				Transform val4 = item3;
				list.Add(int.Parse(((Object)val4).name));
			}
			break;
		case 3:
			foreach (Transform item4 in GameObject.Find("Г/Scroll View PointsSpisok/Viewport/ContentBlockPoints").transform)
			{
				Transform val3 = item4;
				list.Add(int.Parse(((Object)val3).name));
			}
			break;
		case 4:
			foreach (Transform item5 in GameObject.Find("Д/Scroll View PointsSpisok/Viewport/ContentBlockPoints").transform)
			{
				Transform val2 = item5;
				list.Add(int.Parse(((Object)val2).name));
			}
			break;
		default:
			foreach (Transform item6 in GameObject.Find("N/Scroll View PointsSpisok/Viewport/ContentBlockPoints").transform)
			{
				Transform val = item6;
				list.Add(int.Parse(((Object)val).name));
			}
			break;
		}
		valueInDEC.PartTypeTable(list);
	}

	public void ShowTableZMA2()
	{
		CloseTableZ2LVL();
		CloseTable1.SetActive(true);
		BlockDD = Blocks1DD;
		SeparateBlock();
		DataTable dataTable = new DataTable();
		string text = TypeZMA2LVL.options[TypeZMA2LVL.value].text;
		switch (text)
		{
		case "z, M, a":
			text = "";
			break;
		case "z+, M+, a+":
			text = "+";
			break;
		case "z-, M-, a-":
			text = "-";
			break;
		}
		valueInDEC.FullValueInTable(dataTable, "tableZ", text, 1f);
		valueInDEC.FullValueInTable(dataTable, "M", text, 1f);
		valueInDEC.FullValueInTable(dataTable, "a", text, 1f);
		valueInDEC.FullValueInTable(dataTable, "onlyM", text, buttonInLoad.A);
		valueInDEC.FullValueInTable(dataTable, "onlya", text, buttonInLoad.A);
		DataRowCollection rows = dataTable.Rows;
		rows[rows.Count - 1][0] = "Прогноз" + text;
		valueInDEC.PrintVisualTableText(dataTable, ContentTableAndGraphs1_2LVL);
	}

	public void CloseTableZ2LVL()
	{
		lvl1.CloseTableOrGraph(ContentTableAndGraphs1_2LVL, GrapthZMA2LVL, null, CloseTable1);
	}

	public void CloseTableПрогноз2LVL()
	{
		lvl1.CloseTableOrGraph(ContentTableAndGraphs2_2LVL, GrapthПрогноз2LVL, null, CloseTable2);
	}

	public void CloseTable2DEC()
	{
		lvl1.CloseTableOrGraph(ContentTableAndGraphs3_2LVL, null, horizontalScrollView._contentDescription2lvl, CloseTable3);
	}

	public void CloseAllTableLVL2()
	{
		CloseTableZ2LVL();
		CloseTableПрогноз2LVL();
		CloseTable2DEC();
	}

	public void AutoSeparatePoint()
	{
		int num = buttonInLoad.CountDetectors / buttonInLoad.CountBlocks;
		for (int i = 1; i <= num * buttonInLoad.CountBlocks; i++)
		{
			GameObject val = GameObject.Find("ContentBlocks/А/Scroll View PointsSpisok/Viewport/ContentBlockPoints");
			Transform val2 = ((val != null) ? val.transform : null);
			GameObject val3 = GameObject.Find("ContentBlocks/Б/Scroll View PointsSpisok/Viewport/ContentBlockPoints");
			Transform val4 = ((val3 != null) ? val3.transform : null);
			GameObject val5 = GameObject.Find("ContentBlocks/В/Scroll View PointsSpisok/Viewport/ContentBlockPoints");
			Transform val6 = ((val5 != null) ? val5.transform : null);
			GameObject val7 = GameObject.Find("ContentBlocks/Г/Scroll View PointsSpisok/Viewport/ContentBlockPoints");
			Transform val8 = ((val7 != null) ? val7.transform : null);
			GameObject val9 = GameObject.Find("ContentBlocks/Д/Scroll View PointsSpisok/Viewport/ContentBlockPoints");
			Transform val10 = ((val9 != null) ? val9.transform : null);
			GameObject val11 = GameObject.Find("ContentBlocks/N/Scroll View PointsSpisok/Viewport/ContentBlockPoints");
			Transform val12 = ((val11 != null) ? val11.transform : null);
			Transform component = GameObject.Find(i.ToString()).GetComponent<Transform>();
			if (val2.childCount < num && (Object)(object)val2 != (Object)null)
			{
				component.SetParent(val2, false);
				horizontalScrollView.AddPrefabInContentStatus("Датчик №" + ((Object)component).name + " был перенесен в блок А.");
			}
			else if (val4.childCount < num && (Object)(object)val4 != (Object)null)
			{
				component.SetParent(val4, false);
				horizontalScrollView.AddPrefabInContentStatus("Датчик №" + ((Object)component).name + " был перенесен в блок Б.");
			}
			else if (val6.childCount < num && (Object)(object)val6 != (Object)null)
			{
				component.SetParent(val6, false);
				horizontalScrollView.AddPrefabInContentStatus("Датчик №" + ((Object)component).name + " был перенесен в блок В.");
			}
			else if (val8.childCount < num && (Object)(object)val8 != (Object)null)
			{
				component.SetParent(val8, false);
				horizontalScrollView.AddPrefabInContentStatus("Датчик №" + ((Object)component).name + " был перенесен в блок Г.");
			}
			else if (val10.childCount < num && (Object)(object)val10 != (Object)null)
			{
				component.SetParent(val10, false);
				horizontalScrollView.AddPrefabInContentStatus("Датчик №" + ((Object)component).name + " был перенесен в блок Д.");
			}
			else if (val12.childCount < num && (Object)(object)val12 != (Object)null)
			{
				component.SetParent(val12, false);
				horizontalScrollView.AddPrefabInContentStatus("Датчик №" + ((Object)component).name + " был перенесен в блок N.");
			}
		}
	}

	public void ShowGraphZMA2LVL()
	{
		CloseTableZ2LVL();
		GrapthZMA2LVL.SetActive(true);
		BlockDD = Blocks1DD;
		SeparateBlock();
		CloseTable1.SetActive(true);
		graphs.ChooseGraph("Bubble", 2);
	}

	public void ShowTableSmoothMA2LVL()
	{
		CloseTable2.SetActive(true);
		GrapthПрогноз2LVL.SetActive(false);
		BlockDD = Blocks2DD;
		SeparateBlock();
		DataTable dataTable = new DataTable();
		string text = M_Or_A_DD2LVL.options[M_Or_A_DD2LVL.value].text;
		string text2 = SignM_Or_A_dd2LVL.options[SignM_Or_A_dd2LVL.value].text;
		if (text2 == "real")
		{
			text2 = "";
		}
		valueInDEC.FullValueInTable(dataTable, "Эпохаcol", text, 0f);
		valueInDEC.FullValueInTable(dataTable, "smooth" + text, text2, 1f);
		valueInDEC.FullValueInTable(dataTable, "smooth" + text, text2, 0.1f);
		valueInDEC.FullValueInTable(dataTable, "smooth" + text, text2, 0.4f);
		valueInDEC.FullValueInTable(dataTable, "smooth" + text, text2, 0.7f);
		valueInDEC.FullValueInTable(dataTable, "smooth" + text, text2, 0.9f);
		dataTable.Columns[0].ColumnName += text2;
		DataRowCollection rows = dataTable.Rows;
		rows[rows.Count - 1][0] = "Прогноз" + text2;
		valueInDEC.PrintVisualTableText(dataTable, ContentTableAndGraphs2_2LVL);
	}

	public void ShowGraphПрогноз2LVL()
	{
		BlockDD = Blocks2DD;
		SeparateBlock();
		CloseTableПрогноз2LVL();
		GrapthПрогноз2LVL.SetActive(true);
		CloseTable2.SetActive(true);
		graphs.ChooseGraph("Прогноз", 2);
	}

	public void ShowTable2DEC()
	{
		CloseTable3.SetActive(true);
		BlockDD = Blocks3DD;
		SeparateBlock();
		DataTable dataTable = new DataTable();
		valueInDEC.FullValueInTable(dataTable, "Эпохаcol", "M", 0f);
		valueInDEC.FullValueInTable(dataTable, "smoothM", "+", buttonInLoad.A);
		valueInDEC.FullValueInTable(dataTable, "smoothM", "", buttonInLoad.A);
		valueInDEC.FullValueInTable(dataTable, "smoothM", "-", buttonInLoad.A);
		valueInDEC.FullValueInTable(dataTable, "r", "NULL", buttonInLoad.A);
		valueInDEC.FullValueInTable(dataTable, "L", "NULL", buttonInLoad.A);
		DataRowCollection rows = dataTable.Rows;
		rows[rows.Count - 1][0] = "Прогноз";
		valueInDEC.PrintVisualTableText(dataTable, ContentTableAndGraphs3_2LVL);
		lvl1.CheckSituation(dataTable);
	}
}
