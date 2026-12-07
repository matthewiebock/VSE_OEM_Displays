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
    public partial class dis_ka_OEM_Test : System.Web.UI.Page
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["Quantum"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGridView_Test_FCU(GridView1);
                hfGV1PageCount.Value = GridView1.PageCount.ToString();

                BindGridView_Test_GOV(GridView2);
                hfGV2PageCount.Value = GridView2.PageCount.ToString();

                BindGridView_Test_FP(GridView3);
                hfGV3PageCount.Value = GridView3.PageCount.ToString();

                BindGridView_Test_Misc(GridView4);
                hfGV4PageCount.Value = GridView4.PageCount.ToString();
            }
        }

        // Registers every page index as a valid postback argument on each render,
        // since PagerSettings.Visible="False" means the pager UI (which normally
        // does this automatically) never gets rendered.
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

        //=====================================================
        // Page-rotation postback handlers
        //=====================================================
        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            BindGridView_Test_FCU(GridView1);
            hfGV1PageCount.Value = GridView1.PageCount.ToString();
        }

        protected void GridView2_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView2.PageIndex = e.NewPageIndex;
            BindGridView_Test_GOV(GridView2);
            hfGV2PageCount.Value = GridView2.PageCount.ToString();
        }

        protected void GridView3_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView3.PageIndex = e.NewPageIndex;
            BindGridView_Test_FP(GridView3);
            hfGV3PageCount.Value = GridView3.PageCount.ToString();
        }

        protected void GridView4_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView4.PageIndex = e.NewPageIndex;
            BindGridView_Test_Misc(GridView4);
            hfGV4PageCount.Value = GridView4.PageCount.ToString();
        }

        //=====================================================
        // Data-binding methods (query row cap raised so there's
        // actually something to page through — adjust as needed)
        //=====================================================

        public void BindGridView_Test(GridView gridView)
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
                      AND WTM_DESC in ('Test')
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
                    System.Diagnostics.Debug.WriteLine($"Oracle error: {ex.Message}");
                    throw;
                }
            }
        }

        public void BindGridView_Test_FCU(GridView gridView)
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
                      AND WTM_DESC in ('Test')
                      AND UPPER(PART_DESC) like ('%FUEL CONTROL%')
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
                    System.Diagnostics.Debug.WriteLine($"Oracle error: {ex.Message}");
                    throw;
                }
            }
        }

        public void BindGridView_Test_GOV(GridView gridView)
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
                      AND WTM_DESC in ('Test')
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
                    System.Diagnostics.Debug.WriteLine($"Oracle error: {ex.Message}");
                    throw;
                }
            }
        }

        public void BindGridView_Test_FP(GridView gridView)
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
                      AND WTM_DESC in ('Test')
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
                    System.Diagnostics.Debug.WriteLine($"Oracle error: {ex.Message}");
                    throw;
                }
            }
        }

        public void BindGridView_Test_Misc(GridView gridView)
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
                      AND WTM_DESC in ('Test')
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
                    System.Diagnostics.Debug.WriteLine($"Oracle error: {ex.Message}");
                    throw;
                }
            }
        }

    }
}