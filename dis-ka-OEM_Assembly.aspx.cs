using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace VSE_OEM_Displays
{
    public partial class dis_ka_OEM_Assembly : System.Web.UI.Page
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["Quantum"].ConnectionString;

        private const int MaxImmediateAttempts = 3;
        private static readonly TimeSpan ImmediateRetryDelay = TimeSpan.FromSeconds(2);

        // Oracle error numbers that indicate the database is unreachable / connection lost
        private static readonly int[] ConnectionErrorCodes =
        {
            1033,  // ORACLE initialization or shutdown in progress
            1034,  // ORACLE not available
            1089,  // immediate shutdown in progress
            3113,  // end-of-file on communication channel
            3114,  // not connected to ORACLE
            3135,  // connection lost contact
            12152, 12153, 12154, 12157, 12170, 12500, 12514, 12516,
            12518, 12520, 12528, 12537, 12541, 12543, 12545, 12560, 12571
        };

        private static bool IsConnectionError(OracleException ex) => ConnectionErrorCodes.Contains(ex.Number);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGridView_Assembly_FCU(GridView1, lblInductionError, tmrInductionRetry);
                hfGV1PageCount.Value = GridView1.PageCount.ToString();

                BindGridView_Assembly_GOV(GridView2, lblInductionError, tmrInductionRetry);
                hfGV2PageCount.Value = GridView2.PageCount.ToString();

                BindGridView_Assembly_FP(GridView3, lblInductionError, tmrInductionRetry);
                hfGV3PageCount.Value = GridView3.PageCount.ToString();

                BindGridView_Assembly_Misc(GridView4, lblInductionError, tmrInductionRetry);
                hfGV4PageCount.Value = GridView4.PageCount.ToString();
            }
        }

        protected void tmrInductionRetry_Tick(object sender, EventArgs e)
        {
            BindGridView_Assembly_FCU(gvInductionOpen, lblInductionError, tmrInductionRetry);
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            BindGridView_Assembly_FCU(GridView1, lblInductionError, tmrInductionRetry);
            hfGV1PageCount.Value = GridView1.PageCount.ToString();
        }

        protected void GridView2_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView2.PageIndex = e.NewPageIndex;
            BindGridView_Assembly_GOV(GridView2, lblInductionError, tmrInductionRetry);
            hfGV2PageCount.Value = GridView2.PageCount.ToString();
        }

        protected void GridView3_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView3.PageIndex = e.NewPageIndex;
            BindGridView_Assembly_FP(GridView3, lblInductionError, tmrInductionRetry);
            hfGV3PageCount.Value = GridView3.PageCount.ToString();
        }

        protected void GridView4_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView4.PageIndex = e.NewPageIndex;
            BindGridView_Assembly_Misc(GridView4, lblInductionError, tmrInductionRetry);
            hfGV4PageCount.Value = GridView4.PageCount.ToString();
        }

        protected override void Render(HtmlTextWriter writer)
        {
            RegisterGridViewPagingEventValidation(GridView1);
            RegisterGridViewPagingEventValidation(GridView2);
            RegisterGridViewPagingEventValidation(GridView3);
            RegisterGridViewPagingEventValidation(GridView4);
            base.Render(writer);
        }

        private void RegisterGridViewPagingEventValidation(GridView gridView)
        {
            for (int i = 0; i < gridView.PageCount; i++)
            {
                Page.ClientScript.RegisterForEventValidation(gridView.UniqueID, "Page$" + (i + 1));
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


        public bool BindGridView_Assembly_FCU(GridView gridView, Label lblError, System.Web.UI.Timer retryTimer)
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
                    FETCH FIRST 50 ROWS ONLY";

            for (int attempt = 1; attempt <= MaxImmediateAttempts; attempt++)
            {
                try
                {
                    using (var conn = new OracleConnection(_connectionString))
                    using (var cmd = new OracleCommand(query, conn))
                    using (var adapter = new OracleDataAdapter(cmd))
                    {
                        conn.Open();

                        var dt = new DataTable();
                        adapter.Fill(dt);

                        gridView.DataSource = dt;
                        gridView.DataBind();
                    }

                    // Success: clear error, stop retrying
                    lblError.Visible = false;
                    retryTimer.Enabled = false;
                    return true;
                }
                catch (OracleException ex) when (IsConnectionError(ex))
                {
                    Debug.WriteLine($"Oracle connection error (attempt {attempt}/{MaxImmediateAttempts}): ORA-{ex.Number:D5} {ex.Message}");

                    // Throw away pooled connections that may be dead
                    OracleConnection.ClearAllPools();

                    if (attempt < MaxImmediateAttempts)
                    {
                        Thread.Sleep(ImmediateRetryDelay);
                        continue;
                    }

                    ShowError(lblError,
                        $"Unable to connect to the database (ORA-{ex.Number:D5}). " +
                        $"Retrying automatically every {retryTimer.Interval / 1000} seconds… " +
                        $"Last attempt: {DateTime.Now:HH:mm:ss}");

                    retryTimer.Enabled = true;   // keep retrying from the page
                    return false;
                }
                catch (OracleException ex)
                {
                    // Not a connection problem (bad SQL, permissions, etc.): retrying won't help
                    Debug.WriteLine($"Oracle error: ORA-{ex.Number:D5} {ex.Message}");
                    ShowError(lblError, $"Database error: ORA-{ex.Number:D5} {ex.Message}");
                    retryTimer.Enabled = false;
                    return false;
                }
            }

            return false;
        }

        public void BindGridView_Assembly_GOV(GridView gridView, Label lblError, System.Web.UI.Timer retryTimer)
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
                    FETCH FIRST 50 ROWS ONLY";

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

        public void BindGridView_Assembly_FP(GridView gridView, Label lblError, System.Web.UI.Timer retryTimer)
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
                    FETCH FIRST 50 ROWS ONLY";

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

        public void BindGridView_Assembly_Misc(GridView gridView, Label lblError, System.Web.UI.Timer retryTimer)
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
                    FETCH FIRST 50 ROWS ONLY";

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

        private static void ShowError(Label lbl, string message)
        {
            lbl.Text = HttpUtility.HtmlEncode(message);
            lbl.Visible = true;
        }

    }
}