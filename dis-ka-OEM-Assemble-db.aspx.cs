using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;


namespace VSE_OEM_Displays
{
    public partial class dis_ka_OEM_Assemble_db : System.Web.UI.Page
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["Quantum"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGridView_Assembly_FCU(GridView1);
                BindGridView_Assembly_GOV(GridView2);
                BindGridView_Assembly_FP(GridView3);
                BindGridView_Assembly_Misc(GridView4);
                BindDashboardSummary();
            }
        }

        // ==========================================================
        // KPI summary strip: past due / due today / due in 3 & 7 days /
        // total units in process, plus a per-category unit count for
        // the four grids this page cycles through (Fuel Control,
        // Governor, Fuel Pump, Misc). Uses the same base "ranked" CTE
        // as the four BindGridView_Assembly_* methods, but with no
        // FETCH FIRST and no category filter, so the counts reflect
        // every in-process unit rather than just the first 20 rows
        // shown in each grid.
        // ==========================================================
        public void BindDashboardSummary()
        {
            const string query = @"
                    WITH ranked AS (
                      SELECT 
                        woo.SI_NUMBER,
                        wt.SEQUENCE,
                        wos.DESCRIPTION      as WS_DESC,
                        WTM.DESCRIPTION      as WTM_DESC,
                        stm.SERIAL_NUMBER,
                        WTL.START_TIME,
                        WTL.STOP_TIME,
                        woo.DUE_DATE,
                        pm.PN,
                        pm.DESCRIPTION       as PART_DESC,
                        wos.WOS_AUTO_KEY,
                        woo.WOO_AUTO_KEY,
                        CAST(NVL(woo.DUE_DATE, SYSDATE) - TRUNC(SYSDATE) AS INTEGER) AS DAYS,
                        ROW_NUMBER() OVER (
                          PARTITION BY woo.WOO_AUTO_KEY 
                          ORDER BY WTL.START_TIME DESC, WTL.STOP_TIME DESC
                        ) as rn
                      FROM APSCO.WO_OPERATION woo
                      INNER JOIN APSCO.WO_TASK wt on woo.WOO_AUTO_KEY = wt.WOO_AUTO_KEY
                      JOIN APSCO.WO_TASK_LABOR WTL ON WTL.WOT_AUTO_KEY = WT.WOT_AUTO_KEY
                      JOIN APSCO.WO_TASK_MASTER WTM on WT.WTM_AUTO_KEY = WTM.WTM_AUTO_KEY
                      JOIN APSCO.WO_STATUS wos on woo.WOS_AUTO_KEY = wos.WOS_AUTO_KEY
                      JOIN APSCO.PARTS_MASTER pm on woo.PNM_AUTO_KEY = pm.PNM_AUTO_KEY
                      LEFT OUTER JOIN APSCO.STOCK_RESERVATIONS str on woo.WOO_AUTO_KEY = str.WOO_AUTO_KEY
                      JOIN APSCO.STOCK stm on str.STM_AUTO_KEY = stm.STM_AUTO_KEY
                      WHERE woo.DOC_NUMBER like 'HWO%'
                        AND wos.DESCRIPTION not in ('Closed')
                    ),
                    filtered AS (
                      SELECT *
                      FROM ranked
                      WHERE rn = 1
                        AND WTM_DESC in ('Assemble')
                    )
                    SELECT
                      SUM(CASE WHEN DAYS < 0 THEN 1 ELSE 0 END)                       AS PAST_DUE,
                      SUM(CASE WHEN DAYS = 0 THEN 1 ELSE 0 END)                       AS DUE_TODAY,
                      SUM(CASE WHEN DAYS BETWEEN 1 AND 3 THEN 1 ELSE 0 END)           AS DUE_3_DAYS,
                      SUM(CASE WHEN DAYS BETWEEN 1 AND 7 THEN 1 ELSE 0 END)           AS DUE_7_DAYS,
                      COUNT(*)                                                       AS TOTAL_UNITS,
                      SUM(CASE WHEN UPPER(PART_DESC) LIKE '%FUEL CONTROL%'
                                THEN 1 ELSE 0 END)                                   AS CAT_FUEL_CONTROL,
                      SUM(CASE WHEN UPPER(PART_DESC) LIKE '%GOVERNOR%'
                                AND UPPER(PART_DESC) NOT LIKE '%FUEL CONTROL%'
                                THEN 1 ELSE 0 END)                                   AS CAT_GOVERNOR,
                      SUM(CASE WHEN UPPER(PART_DESC) LIKE '%FUEL PUMP%'
                                THEN 1 ELSE 0 END)                                   AS CAT_FUEL_PUMP,
                      SUM(CASE WHEN NOT (UPPER(PART_DESC) LIKE '%FUEL CONTROL%'
                                      OR UPPER(PART_DESC) LIKE '%GOVERNOR%'
                                      OR UPPER(PART_DESC) LIKE '%FUEL PUMP%')
                                THEN 1 ELSE 0 END)                                   AS CAT_MISC
                    FROM filtered";

            using (OracleConnection conn = new OracleConnection(_connectionString))
            using (OracleCommand cmd = new OracleCommand(query, conn))
            {
                try
                {
                    conn.Open();
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int GetInt(string col) => reader.IsDBNull(reader.GetOrdinal(col))
                                ? 0
                                : Convert.ToInt32(reader[col]);

                            int pastDue = GetInt("PAST_DUE");
                            int dueToday = GetInt("DUE_TODAY");
                            int due3 = GetInt("DUE_3_DAYS");
                            int due7 = GetInt("DUE_7_DAYS");
                            int total = GetInt("TOTAL_UNITS");
                            int catFC = GetInt("CAT_FUEL_CONTROL");
                            int catGov = GetInt("CAT_GOVERNOR");
                            int catFP = GetInt("CAT_FUEL_PUMP");
                            int catMisc = GetInt("CAT_MISC");

                            lblPastDue.Text = pastDue.ToString();
                            lblDueToday.Text = dueToday.ToString();
                            lblDue3Days.Text = due3.ToString();
                            lblDue7Days.Text = due7.ToString();
                            lblTotalUnits.Text = total.ToString();

                            lblCatFuelControl.Text = catFC.ToString();
                            lblCatGovernor.Text = catGov.ToString();
                            lblCatFuelPump.Text = catFP.ToString();
                            lblCatMisc.Text = catMisc.ToString();
                        }
                    }
                }
                catch (OracleException ex)
                {
                    // Log the exception (replace with your logging framework)
                    System.Diagnostics.Debug.WriteLine($"Oracle error: {ex.Message}");
                    throw;
                }
            }
        }

        public void BindGridView_Assembly(GridView gridView)
        {
            const string query = @"
                    WITH ranked AS (
                      SELECT 
                        woo.SI_NUMBER,
                        wt.SEQUENCE,
                        wos.DESCRIPTION      as WS_DESC,
                        WTM.DESCRIPTION      as WTM_DESC,
                        stm.SERIAL_NUMBER,
                        WTL.START_TIME,
                        WTL.STOP_TIME,
                        woo.DUE_DATE,
                        pm.PN,
                        pm.DESCRIPTION       as PART_DESC,
                        wos.WOS_AUTO_KEY,
                        woo.WOO_AUTO_KEY,
                        CAST(NVL(woo.DUE_DATE, SYSDATE) - TRUNC(SYSDATE) AS INTEGER) AS DAYS,
                        ROW_NUMBER() OVER (
                          PARTITION BY woo.WOO_AUTO_KEY 
                          ORDER BY WTL.START_TIME DESC, WTL.STOP_TIME DESC
                        ) as rn
                      FROM APSCO.WO_OPERATION woo
                      INNER JOIN APSCO.WO_TASK wt on woo.WOO_AUTO_KEY = wt.WOO_AUTO_KEY
                      JOIN APSCO.WO_TASK_LABOR WTL ON WTL.WOT_AUTO_KEY = WT.WOT_AUTO_KEY
                      JOIN APSCO.WO_TASK_MASTER WTM on WT.WTM_AUTO_KEY = WTM.WTM_AUTO_KEY
                      JOIN APSCO.WO_STATUS wos on woo.WOS_AUTO_KEY = wos.WOS_AUTO_KEY
                      JOIN APSCO.PARTS_MASTER pm on woo.PNM_AUTO_KEY = pm.PNM_AUTO_KEY
                      LEFT OUTER JOIN APSCO.STOCK_RESERVATIONS str on woo.WOO_AUTO_KEY = str.WOO_AUTO_KEY
                      JOIN APSCO.STOCK stm on str.STM_AUTO_KEY = stm.STM_AUTO_KEY
                      WHERE woo.DOC_NUMBER like 'HWO%'
                        AND wos.DESCRIPTION not in ('Closed')
                    )
                    SELECT *
                    FROM ranked
                    WHERE rn = 1
                      AND WTM_DESC in ('Assemble')
                    ORDER BY DUE_DATE ASC, SI_NUMBER
                    FETCH FIRST 20 ROWS ONLY";

            using (OracleConnection conn = new OracleConnection(_connectionString))
            using (OracleCommand cmd = new OracleCommand(query, conn))
            using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
            {
                try
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gridView.DataSource = dt;
                    gridView.DataBind();
                }
                catch (OracleException ex)
                {
                    // Log the exception (replace with your logging framework)
                    System.Diagnostics.Debug.WriteLine($"Oracle error: {ex.Message}");
                    throw;
                }
            }
        }


        public void BindGridView_Assembly_FCU(GridView gridView)
        {
            const string query = @"
                    WITH ranked AS (
                      SELECT 
                        woo.SI_NUMBER,
                        wt.SEQUENCE,
                        wos.DESCRIPTION      as WS_DESC,
                        WTM.DESCRIPTION      as WTM_DESC,
                        stm.SERIAL_NUMBER,
                        WTL.START_TIME,
                        WTL.STOP_TIME,
                        woo.DUE_DATE,
                        pm.PN,
                        pm.DESCRIPTION       as PART_DESC,
                        wos.WOS_AUTO_KEY,
                        woo.WOO_AUTO_KEY,
                        CAST(NVL(woo.DUE_DATE, SYSDATE) - TRUNC(SYSDATE) AS INTEGER) AS DAYS,
                        ROW_NUMBER() OVER (
                          PARTITION BY woo.WOO_AUTO_KEY 
                          ORDER BY WTL.START_TIME DESC, WTL.STOP_TIME DESC
                        ) as rn
                      FROM APSCO.WO_OPERATION woo
                      INNER JOIN APSCO.WO_TASK wt on woo.WOO_AUTO_KEY = wt.WOO_AUTO_KEY
                      JOIN APSCO.WO_TASK_LABOR WTL ON WTL.WOT_AUTO_KEY = WT.WOT_AUTO_KEY
                      JOIN APSCO.WO_TASK_MASTER WTM on WT.WTM_AUTO_KEY = WTM.WTM_AUTO_KEY
                      JOIN APSCO.WO_STATUS wos on woo.WOS_AUTO_KEY = wos.WOS_AUTO_KEY
                      JOIN APSCO.PARTS_MASTER pm on woo.PNM_AUTO_KEY = pm.PNM_AUTO_KEY
                      LEFT OUTER JOIN APSCO.STOCK_RESERVATIONS str on woo.WOO_AUTO_KEY = str.WOO_AUTO_KEY
                      JOIN APSCO.STOCK stm on str.STM_AUTO_KEY = stm.STM_AUTO_KEY
                      WHERE woo.DOC_NUMBER like 'HWO%'
                        AND wos.DESCRIPTION not in ('Closed')
                    )
                    SELECT *
                    FROM ranked
                    WHERE rn = 1
                      AND WTM_DESC in ('Assemble')
                      AND UPPER(PART_DESC) like ('%FUEL CONTROL%')
                    ORDER BY DUE_DATE ASC, SI_NUMBER
                    FETCH FIRST 20 ROWS ONLY";

            using (OracleConnection conn = new OracleConnection(_connectionString))
            using (OracleCommand cmd = new OracleCommand(query, conn))
            using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
            {
                try
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gridView.DataSource = dt;
                    gridView.DataBind();
                }
                catch (OracleException ex)
                {
                    // Log the exception (replace with your logging framework)
                    System.Diagnostics.Debug.WriteLine($"Oracle error: {ex.Message}");
                    throw;
                }
            }
        }

        public void BindGridView_Assembly_GOV(GridView gridView)
        {
            const string query = @"
                    WITH ranked AS (
                      SELECT 
                        woo.SI_NUMBER,
                        wt.SEQUENCE,
                        wos.DESCRIPTION      as WS_DESC,
                        WTM.DESCRIPTION      as WTM_DESC,
                        stm.SERIAL_NUMBER,
                        WTL.START_TIME,
                        WTL.STOP_TIME,
                        woo.DUE_DATE,
                        pm.PN,
                        pm.DESCRIPTION       as PART_DESC,
                        wos.WOS_AUTO_KEY,
                        woo.WOO_AUTO_KEY,
                        CAST(NVL(woo.DUE_DATE, SYSDATE) - TRUNC(SYSDATE) AS INTEGER) AS DAYS,
                        ROW_NUMBER() OVER (
                          PARTITION BY woo.WOO_AUTO_KEY 
                          ORDER BY WTL.START_TIME DESC, WTL.STOP_TIME DESC
                        ) as rn
                      FROM APSCO.WO_OPERATION woo
                      INNER JOIN APSCO.WO_TASK wt on woo.WOO_AUTO_KEY = wt.WOO_AUTO_KEY
                      JOIN APSCO.WO_TASK_LABOR WTL ON WTL.WOT_AUTO_KEY = WT.WOT_AUTO_KEY
                      JOIN APSCO.WO_TASK_MASTER WTM on WT.WTM_AUTO_KEY = WTM.WTM_AUTO_KEY
                      JOIN APSCO.WO_STATUS wos on woo.WOS_AUTO_KEY = wos.WOS_AUTO_KEY
                      JOIN APSCO.PARTS_MASTER pm on woo.PNM_AUTO_KEY = pm.PNM_AUTO_KEY
                      LEFT OUTER JOIN APSCO.STOCK_RESERVATIONS str on woo.WOO_AUTO_KEY = str.WOO_AUTO_KEY
                      JOIN APSCO.STOCK stm on str.STM_AUTO_KEY = stm.STM_AUTO_KEY
                      WHERE woo.DOC_NUMBER like 'HWO%'
                        AND wos.DESCRIPTION not in ('Closed')
                    )
                    SELECT *
                    FROM ranked
                    WHERE rn = 1
                      AND WTM_DESC in ('Assemble')
                      AND UPPER(PART_DESC) like ('%GOVERNOR%')
                      AND NOT (UPPER(PART_DESC) LIKE '%FUEL CONTROL%')
                    ORDER BY DUE_DATE ASC, SI_NUMBER
                    FETCH FIRST 20 ROWS ONLY";

            using (OracleConnection conn = new OracleConnection(_connectionString))
            using (OracleCommand cmd = new OracleCommand(query, conn))
            using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
            {
                try
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gridView.DataSource = dt;
                    gridView.DataBind();
                }
                catch (OracleException ex)
                {
                    // Log the exception (replace with your logging framework)
                    System.Diagnostics.Debug.WriteLine($"Oracle error: {ex.Message}");
                    throw;
                }
            }
        }

        public void BindGridView_Assembly_FP(GridView gridView)
        {
            const string query = @"
                    WITH ranked AS (
                      SELECT 
                        woo.SI_NUMBER,
                        wt.SEQUENCE,
                        wos.DESCRIPTION      as WS_DESC,
                        WTM.DESCRIPTION      as WTM_DESC,
                        stm.SERIAL_NUMBER,
                        WTL.START_TIME,
                        WTL.STOP_TIME,
                        woo.DUE_DATE,
                        pm.PN,
                        pm.DESCRIPTION       as PART_DESC,
                        wos.WOS_AUTO_KEY,
                        woo.WOO_AUTO_KEY,
                        CAST(NVL(woo.DUE_DATE, SYSDATE) - TRUNC(SYSDATE) AS INTEGER) AS DAYS,
                        ROW_NUMBER() OVER (
                          PARTITION BY woo.WOO_AUTO_KEY 
                          ORDER BY WTL.START_TIME DESC, WTL.STOP_TIME DESC
                        ) as rn
                      FROM APSCO.WO_OPERATION woo
                      INNER JOIN APSCO.WO_TASK wt on woo.WOO_AUTO_KEY = wt.WOO_AUTO_KEY
                      JOIN APSCO.WO_TASK_LABOR WTL ON WTL.WOT_AUTO_KEY = WT.WOT_AUTO_KEY
                      JOIN APSCO.WO_TASK_MASTER WTM on WT.WTM_AUTO_KEY = WTM.WTM_AUTO_KEY
                      JOIN APSCO.WO_STATUS wos on woo.WOS_AUTO_KEY = wos.WOS_AUTO_KEY
                      JOIN APSCO.PARTS_MASTER pm on woo.PNM_AUTO_KEY = pm.PNM_AUTO_KEY
                      LEFT OUTER JOIN APSCO.STOCK_RESERVATIONS str on woo.WOO_AUTO_KEY = str.WOO_AUTO_KEY
                      JOIN APSCO.STOCK stm on str.STM_AUTO_KEY = stm.STM_AUTO_KEY
                      WHERE woo.DOC_NUMBER like 'HWO%'
                        AND wos.DESCRIPTION not in ('Closed')
                    )
                    SELECT *
                    FROM ranked
                    WHERE rn = 1
                      AND WTM_DESC in ('Assemble')
                      AND UPPER(PART_DESC) like ('%FUEL PUMP%')
                    ORDER BY DUE_DATE ASC, SI_NUMBER
                    FETCH FIRST 20 ROWS ONLY";

            using (OracleConnection conn = new OracleConnection(_connectionString))
            using (OracleCommand cmd = new OracleCommand(query, conn))
            using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
            {
                try
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gridView.DataSource = dt;
                    gridView.DataBind();
                }
                catch (OracleException ex)
                {
                    // Log the exception (replace with your logging framework)
                    System.Diagnostics.Debug.WriteLine($"Oracle error: {ex.Message}");
                    throw;
                }
            }
        }

        public void BindGridView_Assembly_Misc(GridView gridView)
        {
            const string query = @"
                    WITH ranked AS (
                      SELECT 
                        woo.SI_NUMBER,
                        wt.SEQUENCE,
                        wos.DESCRIPTION      as WS_DESC,
                        WTM.DESCRIPTION      as WTM_DESC,
                        stm.SERIAL_NUMBER,
                        WTL.START_TIME,
                        WTL.STOP_TIME,
                        woo.DUE_DATE,
                        pm.PN,
                        pm.DESCRIPTION       as PART_DESC,
                        wos.WOS_AUTO_KEY,
                        woo.WOO_AUTO_KEY,
                        CAST(NVL(woo.DUE_DATE, SYSDATE) - TRUNC(SYSDATE) AS INTEGER) AS DAYS,
                        ROW_NUMBER() OVER (
                          PARTITION BY woo.WOO_AUTO_KEY 
                          ORDER BY WTL.START_TIME DESC, WTL.STOP_TIME DESC
                        ) as rn
                      FROM APSCO.WO_OPERATION woo
                      INNER JOIN APSCO.WO_TASK wt on woo.WOO_AUTO_KEY = wt.WOO_AUTO_KEY
                      JOIN APSCO.WO_TASK_LABOR WTL ON WTL.WOT_AUTO_KEY = WT.WOT_AUTO_KEY
                      JOIN APSCO.WO_TASK_MASTER WTM on WT.WTM_AUTO_KEY = WTM.WTM_AUTO_KEY
                      JOIN APSCO.WO_STATUS wos on woo.WOS_AUTO_KEY = wos.WOS_AUTO_KEY
                      JOIN APSCO.PARTS_MASTER pm on woo.PNM_AUTO_KEY = pm.PNM_AUTO_KEY
                      LEFT OUTER JOIN APSCO.STOCK_RESERVATIONS str on woo.WOO_AUTO_KEY = str.WOO_AUTO_KEY
                      JOIN APSCO.STOCK stm on str.STM_AUTO_KEY = stm.STM_AUTO_KEY
                      WHERE woo.DOC_NUMBER like 'HWO%'
                        AND wos.DESCRIPTION not in ('Closed')
                    )
                    SELECT *
                    FROM ranked
                    WHERE rn = 1
                      AND WTM_DESC in ('Assemble')
                      AND NOT (UPPER(PART_DESC) LIKE '%FUEL CONTROL%'
                              OR UPPER(PART_DESC) LIKE '%GOVERNOR%'
                              OR UPPER(PART_DESC) LIKE '%FUEL PUMP%')
                    ORDER BY DUE_DATE ASC, SI_NUMBER
                    FETCH FIRST 20 ROWS ONLY";

            using (OracleConnection conn = new OracleConnection(_connectionString))
            using (OracleCommand cmd = new OracleCommand(query, conn))
            using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
            {
                try
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gridView.DataSource = dt;
                    gridView.DataBind();
                }
                catch (OracleException ex)
                {
                    // Log the exception (replace with your logging framework)
                    System.Diagnostics.Debug.WriteLine($"Oracle error: {ex.Message}");
                    throw;
                }
            }
        }

    }
}
