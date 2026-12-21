using System.Collections.Generic;
using System.Data;
using UnityEngine;
using XCharts.Runtime;

public class Graphs : MonoBehaviour
{
	public ScatterChart graphBabl1LVL;

	public ScatterChart graphLine1lvl;

	public ScatterChart graphBabl2LVL;

	public ScatterChart graphLine2lvl;

	public LineChart graphПрогноз1LVL;

	public LineChart graphПрогноз2LVL;

	public LineChart graphПрогноз4LVL;

	public LineChart graphZ4LVL;

	private int indexSeria;

	[SerializeField]
	private List<string> namePointGrapth = new List<string>();

	[SerializeField]
	private List<double> X;

	[SerializeField]
	private List<double> Y;

	private Lvl1 lvl1;

	private Lvl2 lvl2;

	private Lvl4 lvl4;

	private ValueInDEC valueInDEC;

	private VisualTableCode visualTableCode;

	private ButtonInLoad buttonInLoad;

	private string type = "";

	private string sign = "";

	private float A;

	private string nameBlock;

	private void Start()
	{
		valueInDEC = ((Component)this).GetComponent<ValueInDEC>();
		lvl2 = ((Component)this).GetComponent<Lvl2>();
		lvl1 = ((Component)this).GetComponent<Lvl1>();
		visualTableCode = ((Component)this).GetComponent<VisualTableCode>();
		lvl4 = ((Component)this).GetComponent<Lvl4>();
		buttonInLoad = ((Component)this).GetComponent<ButtonInLoad>();
	}

	private void FixedUpdate()
	{
		if (((Component)graphBabl1LVL).gameObject.activeSelf && ((Component)graphLine1lvl).gameObject.activeSelf && ((BaseChart)graphBabl1LVL).series.Count > 0)
		{
			((BaseChart)graphLine1lvl).series[0].show = ((BaseChart)graphBabl1LVL).series[0].show;
			((BaseChart)graphLine1lvl).series[1].show = ((BaseChart)graphBabl1LVL).series[1].show;
			((BaseChart)graphLine1lvl).series[2].show = ((BaseChart)graphBabl1LVL).series[2].show;
		}
		if (((Component)graphBabl2LVL).gameObject.activeSelf && ((Component)graphLine2lvl).gameObject.activeSelf && ((BaseChart)graphBabl2LVL).series.Count > 0)
		{
			((BaseChart)graphLine2lvl).series[0].show = ((BaseChart)graphBabl2LVL).series[0].show;
			((BaseChart)graphLine2lvl).series[1].show = ((BaseChart)graphBabl2LVL).series[1].show;
			((BaseChart)graphLine2lvl).series[2].show = ((BaseChart)graphBabl2LVL).series[2].show;
		}
	}

	public void ChooseGraph(string typeGraph, int level)
	{
		NameIpohi();
		switch (typeGraph)
		{
		case "Bubble":
			if (level == 1)
			{
				CreateBubbleGraph1();
			}
			else
			{
				CreateBubbleGraph2();
			}
			break;
		case "Прогноз":
			switch (level)
			{
			case 1:
				CreateПрогнозGraph1();
				break;
			case 2:
				CreateПрогнозGraph2();
				break;
			default:
				CreateПрогнозGraph4();
				break;
			}
			break;
		case "Zки":
			CreateZGraph4();
			break;
		}
	}

	private void CreateBubbleGraph1()
	{
		((Component)graphLine1lvl).gameObject.SetActive(true);
		((Component)graphBabl1LVL).gameObject.SetActive(true);
		((BaseChart)graphLine1lvl).ClearData();
		((BaseChart)graphBabl1LVL).ClearData();
		CreateBubbleTable("-");
		indexSeria = 0;
		AddSeria(graphBabl1LVL);
		AddSeria(graphLine1lvl);
		CreateBubbleTable("");
		indexSeria = 1;
		AddSeria(graphBabl1LVL);
		AddSeria(graphLine1lvl);
		CreateBubbleTable("+");
		indexSeria = 2;
		AddSeria(graphBabl1LVL);
		AddSeria(graphLine1lvl);
	}

	private void CreateBubbleGraph2()
	{
		((Component)graphLine2lvl).gameObject.SetActive(true);
		((Component)graphBabl2LVL).gameObject.SetActive(true);
		((BaseChart)graphLine2lvl).ClearData();
		((BaseChart)graphBabl2LVL).ClearData();
		CreateBubbleTable("-");
		indexSeria = 0;
		AddSeria(graphBabl2LVL);
		AddSeria(graphLine2lvl);
		CreateBubbleTable("");
		indexSeria = 1;
		AddSeria(graphBabl2LVL);
		AddSeria(graphLine2lvl);
		CreateBubbleTable("+");
		indexSeria = 2;
		AddSeria(graphBabl2LVL);
		AddSeria(graphLine2lvl);
		Title val = ((BaseChart)graphBabl2LVL).EnsureChartComponent<Title>();
		switch (lvl2.Blocks1DD.value)
		{
		case 0:
			nameBlock = "A";
			break;
		case 1:
			nameBlock = "Б";
			break;
		case 2:
			nameBlock = "В";
			break;
		case 3:
			nameBlock = "Г";
			break;
		case 4:
			nameBlock = "Д";
			break;
		case 5:
			nameBlock = "N";
			break;
		}
		val.text = "Состояние блока " + nameBlock;
	}

	private void CreateПрогнозGraph1()
	{
		((Component)graphПрогноз1LVL).gameObject.SetActive(true);
		((BaseChart)graphПрогноз1LVL).ClearData();
		type = lvl1.M_Or_A_DD.options[lvl1.M_Or_A_DD.value].text;
		sign = lvl1.SignM_Or_A_dd.options[lvl1.SignM_Or_A_dd.value].text;
		((BaseChart)graphПрогноз1LVL).EnsureChartComponent<Title>().text = "Прогнозирование значений " + type + sign;
		XAxis val = ((BaseChart)graphПрогноз1LVL).EnsureChartComponent<XAxis>();
		YAxis val2 = ((BaseChart)graphПрогноз1LVL).EnsureChartComponent<YAxis>();
		((Axis)val).axisName.name = visualTableCode.dTable.Columns[0].ColumnName;
		((Axis)val2).axisName.name = type + sign;
		indexSeria = 0;
		CreateLineTable(type, sign, 1f);
		AddSeria(null, graphПрогноз1LVL);
		indexSeria = 1;
		CreateLineTable(type, sign, 0.1f);
		AddSeria(null, graphПрогноз1LVL);
		indexSeria = 2;
		CreateLineTable(type, sign, 0.4f);
		AddSeria(null, graphПрогноз1LVL);
		indexSeria = 3;
		CreateLineTable(type, sign, 0.7f);
		AddSeria(null, graphПрогноз1LVL);
		indexSeria = 4;
		CreateLineTable(type, sign, 0.9f);
		AddSeria(null, graphПрогноз1LVL);
	}

	private void CreateПрогнозGraph2()
	{
		((Component)graphПрогноз2LVL).gameObject.SetActive(true);
		((BaseChart)graphПрогноз2LVL).ClearData();
		type = lvl2.M_Or_A_DD2LVL.options[lvl2.M_Or_A_DD2LVL.value].text;
		sign = lvl2.SignM_Or_A_dd2LVL.options[lvl2.SignM_Or_A_dd2LVL.value].text;
		Title val = ((BaseChart)graphПрогноз2LVL).EnsureChartComponent<Title>();
		switch (lvl2.Blocks2DD.value)
		{
		case 0:
			nameBlock = "A";
			break;
		case 1:
			nameBlock = "Б";
			break;
		case 2:
			nameBlock = "В";
			break;
		case 3:
			nameBlock = "Г";
			break;
		case 4:
			nameBlock = "Д";
			break;
		case 5:
			nameBlock = "N";
			break;
		}
		val.text = "Прогнозирование значений " + type + sign + " блока " + nameBlock;
		XAxis val2 = ((BaseChart)graphПрогноз2LVL).EnsureChartComponent<XAxis>();
		YAxis val3 = ((BaseChart)graphПрогноз2LVL).EnsureChartComponent<YAxis>();
		((Axis)val2).axisName.name = visualTableCode.dTable.Columns[0].ColumnName;
		((Axis)val3).axisName.name = type + sign;
		indexSeria = 0;
		CreateLineTable(type, sign, 1f);
		AddSeria(null, graphПрогноз2LVL);
		indexSeria = 1;
		CreateLineTable(type, sign, 0.1f);
		AddSeria(null, graphПрогноз2LVL);
		indexSeria = 2;
		CreateLineTable(type, sign, 0.4f);
		AddSeria(null, graphПрогноз2LVL);
		indexSeria = 3;
		CreateLineTable(type, sign, 0.7f);
		AddSeria(null, graphПрогноз2LVL);
		indexSeria = 4;
		CreateLineTable(type, sign, 0.9f);
		AddSeria(null, graphПрогноз2LVL);
	}

	private void CreateПрогнозGraph4()
	{
		((Component)graphПрогноз4LVL).gameObject.SetActive(true);
		((BaseChart)graphПрогноз4LVL).ClearData();
		type = "M";
		sign = "";
		((BaseChart)graphПрогноз4LVL).EnsureChartComponent<Title>().text = "Прогнозирование значений z точки №" + (lvl4.PointsDD2.value + 1);
		XAxis val = ((BaseChart)graphПрогноз4LVL).EnsureChartComponent<XAxis>();
		YAxis val2 = ((BaseChart)graphПрогноз4LVL).EnsureChartComponent<YAxis>();
		((Axis)val).axisName.name = visualTableCode.dTable.Columns[0].ColumnName;
		((Axis)val2).axisName.name = "z";
		indexSeria = 0;
		CreateLineTable(type, sign, 1f);
		AddSeria(null, graphПрогноз4LVL);
		indexSeria = 1;
		CreateLineTable(type, sign, 0.1f);
		AddSeria(null, graphПрогноз4LVL);
		indexSeria = 2;
		CreateLineTable(type, sign, 0.4f);
		AddSeria(null, graphПрогноз4LVL);
		indexSeria = 3;
		CreateLineTable(type, sign, 0.7f);
		AddSeria(null, graphПрогноз4LVL);
		indexSeria = 4;
		CreateLineTable(type, sign, 0.9f);
		AddSeria(null, graphПрогноз4LVL);
	}

	private void CreateZGraph4()
	{
		((Axis)((BaseChart)graphZ4LVL).EnsureChartComponent<XAxis>()).axisName.name = visualTableCode.dTable.Columns[0].ColumnName;
		((BaseChart)graphZ4LVL).RemoveAllSerie();
		for (int i = 1; i <= buttonInLoad.CountDetectors; i++)
		{
			((BaseChart)graphZ4LVL).AddSerie<Line>("z" + i, true, false);
			FullListXAndY(CreateLineZTable(i));
			for (int j = 0; j < X.Count; j++)
			{
				((BaseChart)graphZ4LVL).AddData(i - 1, double.Parse(namePointGrapth[j]), Y[j], j.ToString(), (string)null);
			}
		}
	}

	private void CreateBubbleTable(string sign)
	{
		DataTable dataTable = new DataTable();
		valueInDEC.FullValueInTable(dataTable, "M", sign, 1f);
		valueInDEC.FullValueInTable(dataTable, "a", sign, 1f);
		valueInDEC.FullValueInTable(dataTable, "onlyM", sign, 0.9f);
		valueInDEC.FullValueInTable(dataTable, "onlya", sign, 0.9f);
		FullListXAndY(dataTable);
	}

	private void CreateLineTable(string type, string sign, float _A)
	{
		A = _A;
		DataTable dataTable = new DataTable();
		valueInDEC.FullValueInTable(dataTable, "Эпохаcol", type, 1f);
		valueInDEC.FullValueInTable(dataTable, "smooth" + type, sign, A);
		DataRowCollection rows = dataTable.Rows;
		DataRow dataRow = rows[rows.Count - 1];
		List<string> list = namePointGrapth;
		dataRow[0] = (int.Parse(list[list.Count - 1]) + 1).ToString();
		FullListXAndY(dataTable);
	}

	private DataTable CreateLineZTable(int i)
	{
		DataTable dataTable = new DataTable();
		valueInDEC.ZTable(i);
		valueInDEC.FullValueInTable(dataTable, "tableZ", "", 1f);
		valueInDEC.FullValueInTable(dataTable, "onlyM", "z", A);
		DataRowCollection rows = dataTable.Rows;
		DataRow dataRow = rows[rows.Count - 1];
		List<string> list = namePointGrapth;
		dataRow[0] = (int.Parse(list[list.Count - 1]) + 1).ToString();
		return dataTable;
	}

	private void AddSeria(ScatterChart scatterChart = null, LineChart lineChart = null)
	{
		if ((Object)(object)scatterChart != (Object)null)
		{
			for (int i = 0; i < X.Count; i++)
			{
				((BaseChart)scatterChart).AddData(indexSeria, X[i], Y[i], namePointGrapth[i], (string)null);
			}
			return;
		}
		for (int j = 0; j < X.Count; j++)
		{
			((BaseChart)lineChart).AddData(indexSeria, double.Parse(namePointGrapth[j]), Y[j], namePointGrapth[j], (string)null);
		}
		if (((Component)graphПрогноз4LVL).gameObject.activeSelf)
		{
			((BaseChart)lineChart).series[indexSeria].serieName = "z при А=" + A;
		}
		else
		{
			((BaseChart)lineChart).series[indexSeria].serieName = type + sign + " при А=" + A;
		}
	}

	private void FullListXAndY(DataTable data)
	{
		if (X.Count > 0)
		{
			X.Clear();
		}
		if (Y.Count > 0)
		{
			Y.Clear();
		}
		foreach (DataRow row in data.Rows)
		{
			if (double.TryParse(row[0].ToString(), out var result))
			{
				X.Add(result);
			}
			if (double.TryParse(row[1].ToString(), out result))
			{
				Y.Add(result);
			}
		}
	}

	private void NameIpohi()
	{
		namePointGrapth.Clear();
		foreach (DataRow row in visualTableCode.dTable.Rows)
		{
			namePointGrapth.Add(row[0].ToString());
		}
		List<string> list = namePointGrapth;
		List<string> list2 = namePointGrapth;
		list.Add((int.Parse(list2[list2.Count - 1]) + 1).ToString());
	}
}
