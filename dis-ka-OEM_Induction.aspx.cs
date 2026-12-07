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
    public partial class dis_ka_OEM_Induction : System.Web.UI.Page
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["Quantum"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGridView_Induction_WO(GridView1);
                hfGV1PageCount.Value = GridView1.PageCount.ToString();

                BindGridView_Induction_Open(GridView2);
                hfGV2PageCount.Value = GridView2.PageCount.ToString();

                BindGridView_Induction_Picking(GridView3);
                hfGV3PageCount.Value = GridView3.PageCount.ToString();

                BindGridView_Induction(GridView4);
                hfGV4PageCount.Value = GridView4.PageCount.ToString();
            }
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            BindGridView_Induction_WO(GridView1);
            hfGV1PageCount.Value = GridView1.PageCount.ToString();
        }

        protected void GridView2_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView2.PageIndex = e.NewPageIndex;
            BindGridView_Induction_Open(GridView2);
            hfGV2PageCount.Value = GridView2.PageCount.ToString();
        }

        protected void GridView3_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView3.PageIndex = e.NewPageIndex;
            BindGridView_Induction_Picking(GridView3);
            hfGV3PageCount.Value = GridView3.PageCount.ToString();
        }

        protected void GridView4_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView4.PageIndex = e.NewPageIndex;
            BindGridView_Induction(GridView4);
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


        public void BindGridView_Induction_WO(GridView gridView)
        {
            const string query = @"
                    SELECT 
                        woo.SI_NUMBER,
                        wos.DESCRIPTION      as WS_DESC,
                        stm.SERIAL_NUMBER,
                        woo.DUE_DATE,
                        pm.PN,
                        pm.DESCRIPTION       as PART_DESC,
                        wos.WOS_AUTO_KEY,
                        woo.WOO_AUTO_KEY,
                        CAST(NVL(woo.DUE_DATE, SYSDATE) - TRUNC(SYSDATE) AS INTEGER) AS DAYS
                    FROM APSCO.WO_OPERATION woo
                    JOIN APSCO.WO_STATUS wos on woo.WOS_AUTO_KEY = wos.WOS_AUTO_KEY
                    JOIN APSCO.WO_STATUS wos on woo.WOS_AUTO_KEY = wos.WOS_AUTO_KEY
                    JOIN APSCO.PARTS_MASTER pm on woo.PNM_AUTO_KEY = pm.PNM_AUTO_KEY
                    LEFT OUTER JOIN APSCO.STOCK_RESERVATIONS str on woo.WOO_AUTO_KEY = str.WOO_AUTO_KEY
                    JOIN APSCO.STOCK stm on str.STM_AUTO_KEY = stm.STM_AUTO_KEY
  
                    WHERE wos.DESCRIPTION not in ('Closed')
                    AND wos.DESCRIPTION IN ('1-WO Created')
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

        public void BindGridView_Induction_Open(GridView gridView)
        {
            const string query = @"
                    SELECT 
                        woo.SI_NUMBER,
                        wos.DESCRIPTION      as WS_DESC,
                        stm.SERIAL_NUMBER,
                        woo.DUE_DATE,
                        pm.PN,
                        pm.DESCRIPTION       as PART_DESC,
                        wos.WOS_AUTO_KEY,
                        woo.WOO_AUTO_KEY,
                        CAST(NVL(woo.DUE_DATE, SYSDATE) - TRUNC(SYSDATE) AS INTEGER) AS DAYS
                    FROM APSCO.WO_OPERATION woo
                    JOIN APSCO.WO_STATUS wos on woo.WOS_AUTO_KEY = wos.WOS_AUTO_KEY
                    JOIN APSCO.WO_STATUS wos on woo.WOS_AUTO_KEY = wos.WOS_AUTO_KEY
                    JOIN APSCO.PARTS_MASTER pm on woo.PNM_AUTO_KEY = pm.PNM_AUTO_KEY
                    LEFT OUTER JOIN APSCO.STOCK_RESERVATIONS str on woo.WOO_AUTO_KEY = str.WOO_AUTO_KEY
                    JOIN APSCO.STOCK stm on str.STM_AUTO_KEY = stm.STM_AUTO_KEY
  
                    WHERE wos.DESCRIPTION not in ('Closed')
                    AND wos.DESCRIPTION IN ('2-Open')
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

        public void BindGridView_Induction_Picking(GridView gridView)
        {
            const string query = @"
                    SELECT 
                        woo.SI_NUMBER,
                        wos.DESCRIPTION      as WS_DESC,
                        stm.SERIAL_NUMBER,
                        woo.DUE_DATE,
                        pm.PN,
                        pm.DESCRIPTION       as PART_DESC,
                        wos.WOS_AUTO_KEY,
                        woo.WOO_AUTO_KEY,
                        CAST(NVL(woo.DUE_DATE, SYSDATE) - TRUNC(SYSDATE) AS INTEGER) AS DAYS
                    FROM APSCO.WO_OPERATION woo
                    JOIN APSCO.WO_STATUS wos on woo.WOS_AUTO_KEY = wos.WOS_AUTO_KEY
                    JOIN APSCO.WO_STATUS wos on woo.WOS_AUTO_KEY = wos.WOS_AUTO_KEY
                    JOIN APSCO.PARTS_MASTER pm on woo.PNM_AUTO_KEY = pm.PNM_AUTO_KEY
                    LEFT OUTER JOIN APSCO.STOCK_RESERVATIONS str on woo.WOO_AUTO_KEY = str.WOO_AUTO_KEY
                    JOIN APSCO.STOCK stm on str.STM_AUTO_KEY = stm.STM_AUTO_KEY
  
                    WHERE wos.DESCRIPTION not in ('Closed')
                    AND wos.DESCRIPTION IN ('3-Picking')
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

        public void BindGridView_Induction(GridView gridView)
        {
            const string query = @"
                    SELECT 
                        woo.SI_NUMBER,
                        wos.DESCRIPTION      as WS_DESC,
                        stm.SERIAL_NUMBER,
                        woo.DUE_DATE,
                        pm.PN,
                        pm.DESCRIPTION       as PART_DESC,
                        wos.WOS_AUTO_KEY,
                        woo.WOO_AUTO_KEY,
                        CAST(NVL(woo.DUE_DATE, SYSDATE) - TRUNC(SYSDATE) AS INTEGER) AS DAYS
                    FROM APSCO.WO_OPERATION woo
                    JOIN APSCO.WO_STATUS wos on woo.WOS_AUTO_KEY = wos.WOS_AUTO_KEY
                    JOIN APSCO.WO_STATUS wos on woo.WOS_AUTO_KEY = wos.WOS_AUTO_KEY
                    JOIN APSCO.PARTS_MASTER pm on woo.PNM_AUTO_KEY = pm.PNM_AUTO_KEY
                    LEFT OUTER JOIN APSCO.STOCK_RESERVATIONS str on woo.WOO_AUTO_KEY = str.WOO_AUTO_KEY
                    JOIN APSCO.STOCK stm on str.STM_AUTO_KEY = stm.STM_AUTO_KEY
  
                    WHERE wos.DESCRIPTION not in ('Closed')
                    AND wos.DESCRIPTION IN ('4-Induction')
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
    }
}