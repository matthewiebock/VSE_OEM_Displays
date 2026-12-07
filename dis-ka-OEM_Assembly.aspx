<%@ Page Title="" Language="C#" MasterPageFile="~/OEM_Displays.Master" AutoEventWireup="true" CodeBehind="dis-ka-OEM_Assembly.aspx.cs" Inherits="VSE_OEM_Displays.dis_ka_OEM_Assembly" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script>
        // Variables
        var PageRefreshDuration = 40000; // sec * 1000 

        //======================================
        // Script to Swap Title for Each Grid
        //======================================
        var picPaths = ['images/Assembly ev.png'],   // Report Title Images Location
            reportName = ['Fuel Control', 'Governor', 'Fuel Pump', 'Misc'],  // Define the Report Names
            reportTitle = ['OEM Fuel Control', 'OEM Governor', 'OEM Fuel Pump', 'OEM Misc'],
            curPic = -1;

        var imgO = new Array();
        for (i = 0; i < picPaths.length; i++) {
            imgO[i] = new Image();
            imgO[i].src = picPaths[i];
        }

        //======================================
        // Grid / page rotation state
        //======================================
        var gridPage = { 1: 0, 2: 0, 3: 0, 4: 0 };
        var gridPageCount = { 1: 1, 2: 1, 3: 1, 4: 1 };

        // Real server-rendered UniqueIDs — required for __doPostBack to target
        // the correct control even when nested inside master page / UpdatePanels
        var gridViewUniqueIds = {
            1: '<%= GridView1.UniqueID %>',
            2: '<%= GridView2.UniqueID %>',
            3: '<%= GridView3.UniqueID %>',
            4: '<%= GridView4.UniqueID %>'
        };

        function refreshPageCounts() {
            gridPageCount[1] = parseInt(document.getElementById('hfGV1PageCount').value, 10) || 1;
            gridPageCount[2] = parseInt(document.getElementById('hfGV2PageCount').value, 10) || 1;
            gridPageCount[3] = parseInt(document.getElementById('hfGV3PageCount').value, 10) || 1;
            gridPageCount[4] = parseInt(document.getElementById('hfGV4PageCount').value, 10) || 1;
        }

        function rotateGridPage(gridNum) {
            if (gridPageCount[gridNum] <= 1) return;   // nothing to rotate
            gridPage[gridNum] = (gridPage[gridNum] + 1) % gridPageCount[gridNum];
            __doPostBack(gridViewUniqueIds[gridNum], 'Page$' + (gridPage[gridNum] + 1));
        }

        //=================================================
        // Script to Color the Rows with the defined rules
        //=================================================
        function colorGridRows() {
            var gridIds = ['#Data_GridView1', '#Data_GridView2', '#Data_GridView3', '#Data_GridView4'];

            gridIds.forEach(function (gridSelector) {
                $(gridSelector + ' tr').each(function () {
                    var d_col = parseFloat($(this).children('td:eq(6)').text());

                    var COLOR = {
                        red: '#ff0000',    // exceeds due date (past due)
                        yellow: '#ffff00', // 1-2 days from due date
                        orange: '#ffa500', // 3-5 days from due date
                        green: '#92d050',  // more than 5 days out
                        pink: '#e2b3a8'
                    };

                    if (d_col <= 0) {
                        $(this).children('td').css('background', COLOR.red);
                    } else if (d_col >= 1 && d_col <= 2) {
                        $(this).children('td').css('background', COLOR.yellow);
                    } else if (d_col >= 3 && d_col <= 5) {
                        $(this).children('td').css('background', COLOR.orange);
                    } else if (d_col > 5) {
                        $(this).children('td').css('background', COLOR.green);
                    }
                });
            });
        }

        $(document).ready(function () {
            var $grids = $('.grid-container');

            refreshPageCounts();
            colorGridRows();   // initial coloring on full page load

            // Single PageRequestManager instance covers ALL UpdatePanels on the page —
            // fires after any async postback completes, regardless of which grid's
            // UpdatePanel triggered it.
            if (typeof Sys !== 'undefined' && Sys.WebForms) {
                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
                    refreshPageCounts();
                    colorGridRows();
                });
            }

            //imgCont = document.getElementById('imgBanner');

            curPic = (++curPic > reportName.length - 1) ? 0 : curPic;
            //imgCont.src = imgO[0].src;

            console.log("Current : " + curPic);

            updateLabel(reportTitle[curPic]);
            $(".footer #ReportNameText").text(reportName[curPic]);

            function cycleDivs() {

                console.log("cycle div");
                curPic = (++curPic > reportName.length - 1) ? 0 : curPic;
                //imgCont.src = imgO[0].src;

                console.log("Current 1 : " + curPic);

                updateLabel(reportTitle[curPic]);
                $(".footer #ReportNameText").text(reportName[curPic]);

                if (grid1.style.display === 'none' && curPic == 0) {
                    grid1.style.display = 'block';
                    grid2.style.display = 'none';
                    grid3.style.display = 'none';
                    grid4.style.display = 'none';
                } else if (grid2.style.display === 'none' && curPic == 1) {
                    grid1.style.display = 'none';
                    grid2.style.display = 'block';
                    grid3.style.display = 'none';
                    grid4.style.display = 'none';
                } else if (grid3.style.display === 'none' && curPic == 2) {
                    grid1.style.display = 'none';
                    grid2.style.display = 'none';
                    grid3.style.display = 'block';
                    grid4.style.display = 'none';
                } else if (grid4.style.display === 'none' && curPic == 3) {
                    grid1.style.display = 'none';
                    grid2.style.display = 'none';
                    grid3.style.display = 'none';
                    grid4.style.display = 'block';
                }

                // reset the grid coming into view back to its first page
                gridPage[curPic + 1] = 0;

                setTimeout(cycleDivs, 60000);   // rotate grids every 1 minute
            } 

            // Start the cycle after an initial delay
            setTimeout(cycleDivs, 60000);   // rotate grids every 1 minute

            // rotate pages within whichever grid is currently visible, every 30s
            setInterval(function () {
                rotateGridPage(curPic + 1);
            }, 30000);

        });

        function updateLabel(titlename) {
            console.log("Title : " + titlename);
            var lblElement = document.getElementById('<%= lblReportTitle.ClientID %>');
            if (lblElement) {
                lblElement.textContent = titlename;
            }
        }

        //=================================================
        // Script to set the time the Refresh will Work
        //=================================================
        window.jQuery(function ($) {
            "use strict";

            $('time').countDown({
                with_separators: false
            });
            $('.alt-1').countDown({
                css_class: 'countdown-alt-1'
            });
            $('.alt-2').countDown({
                css_class: 'countdown-alt-2'
            });

            var d = new Date();
            var curr_hour = d.getHours();
            var curr_min = d.getMinutes();
            var wd = d.getDay();


            if ((curr_hour >= 7 && curr_hour < 17)) {
                $('#pausedText').text('');
                $('#pausedText').removeClass("loader");
            }

            $('time').on('time.elapsed', function () {
                if (wd != 0 && wd != 6) {                       // Only works on Week Days 0: Sun 6: Sat
                    if (curr_hour >= 6 && curr_hour < 17) {     // Defines the Working Hours where page is refreshed
                        $('#pausedText').text('Loading...');    // Displays "Loading..." animation while querying the Db
                        $('#pausedText').addClass("loader");
                        location.reload();
                    } else {

                        $('#pausedText').text('Paused');        // Displays "Pause" in After Work Hours
                        $('#pausedText').addClass("loader");
                    }
                } else {
                    $('#pausedText').show();
                    $('#pausedText').text('Holiday');           // Displays "Holiday" in Week End
                    $('#pausedText').addClass("loader");
                }
            });
        });

        function refreshAt(hours, minutes, seconds) {
            var now = new Date();
            var then = new Date();

            if (now.getHours() > hours ||
                (now.getHours() == hours && now.getMinutes() > minutes) ||
                now.getHours() == hours && now.getMinutes() == minutes && now.getSeconds() >= seconds) {
                then.setDate(now.getDate() + 1);
            }
            then.setHours(hours);
            then.setMinutes(minutes);
            then.setSeconds(seconds);

            var timeout = (then.getTime() - now.getTime());
            setTimeout(function () { window.location.reload(true); }, timeout);
        }

        refreshAt(6, 30, 0);		// refresh the page in the morning 
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Title" runat="server">
    <%--<img id="imgBanner" class = "titleev"  src="images/Assembly ev.png" />--%>
    <div id="pagetitle" class="pagetitle">
        <asp:Label ID="lblReportTitle"  ClientIDMode="Static" runat="server" Text="Report Title" />
    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Data" runat="server">

<asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>

<div class="grid-container" id="grid1" style="display: block;">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" 
                AllowPaging="True" PageSize="20" Width="100%"
                OnPageIndexChanging="GridView1_PageIndexChanging">
                <AlternatingRowStyle BackColor="#99CCFF" />
                <Columns>
                    <asp:BoundField DataField="PN"       HeaderText="Part #" SortExpression="PN" />
                    <asp:BoundField DataField="PART_DESC"       HeaderText="Part Desc" SortExpression="PART_DESC" />
                    <asp:BoundField DataField="SERIAL_NUMBER" HeaderText="Serial #" SortExpression="SERIAL_NUMBER" />
                    <asp:BoundField DataField="SI_NUMBER" HeaderText="WO #" SortExpression="SI_NUMBER" />
                    <asp:BoundField DataField="WTM_DESC" HeaderText="Operation" SortExpression="WTM_DESC" />
                    <asp:BoundField DataField="DUE_DATE"    HeaderText="Due Date"       ReadOnly="True" SortExpression="DUE_DATE"  DataFormatString="{0:MMMM d, yyyy}" />
                    <asp:BoundField DataField="DAYS" HeaderText="Days" SortExpression="DAYS" />
                </Columns>
                <HeaderStyle BackColor="#0066FF" Font-Names="Calibri" Font-Size="18pt" ForeColor="White" Font-Bold="true"/>
                <RowStyle Font-Names="Calibri" Font-Size="20pt" HorizontalAlign="Center" Font-Bold="true" />
                <PagerSettings Visible="False" />
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hfGV1PageCount" runat="server" ClientIDMode="Static" Value="1" />
</div>

<div class="grid-container" id="grid2" style="display: none;">
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" 
                AllowPaging="True" PageSize="20" Width="100%"
                OnPageIndexChanging="GridView2_PageIndexChanging">
                <AlternatingRowStyle BackColor="#99CCFF" />
                <Columns>
                    <asp:BoundField DataField="PN"       HeaderText="Part #" SortExpression="PN" />
                    <asp:BoundField DataField="PART_DESC"       HeaderText="Part Desc" SortExpression="PART_DESC" />
                    <asp:BoundField DataField="SERIAL_NUMBER" HeaderText="Serial #" SortExpression="SERIAL_NUMBER" />
                    <asp:BoundField DataField="SI_NUMBER" HeaderText="WO #" SortExpression="SI_NUMBER" />
                    <asp:BoundField DataField="WTM_DESC" HeaderText="Operation" SortExpression="WTM_DESC" />
                    <asp:BoundField DataField="DUE_DATE"    HeaderText="Due Date"       ReadOnly="True" SortExpression="DUE_DATE"  DataFormatString="{0:MMMM d, yyyy}" />
                    <asp:BoundField DataField="DAYS" HeaderText="Days" SortExpression="DAYS" />
                </Columns>
                <HeaderStyle BackColor="#0066FF" Font-Names="Calibri" Font-Size="18pt" ForeColor="White" Font-Bold="true"/>
                <RowStyle Font-Names="Calibri" Font-Size="20pt" HorizontalAlign="Center" Font-Bold="true" />
                <PagerSettings Visible="False" />
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hfGV2PageCount" runat="server" ClientIDMode="Static" Value="1" />
</div>

<div class="grid-container" id="grid3" style="display: none;">
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="False" 
                AllowPaging="True" PageSize="20" Width="100%"
                OnPageIndexChanging="GridView3_PageIndexChanging">
                <AlternatingRowStyle BackColor="#99CCFF" />
                <Columns>
                    <asp:BoundField DataField="PN"       HeaderText="Part #" SortExpression="PN" />
                    <asp:BoundField DataField="PART_DESC"       HeaderText="Part Desc" SortExpression="PART_DESC" />
                    <asp:BoundField DataField="SERIAL_NUMBER" HeaderText="Serial #" SortExpression="SERIAL_NUMBER" />
                    <asp:BoundField DataField="SI_NUMBER" HeaderText="WO #" SortExpression="SI_NUMBER" />
                    <asp:BoundField DataField="WTM_DESC" HeaderText="Operation" SortExpression="WTM_DESC" />
                    <asp:BoundField DataField="DUE_DATE"    HeaderText="Due Date"       ReadOnly="True" SortExpression="DUE_DATE"  DataFormatString="{0:MMMM d, yyyy}" />
                    <asp:BoundField DataField="DAYS" HeaderText="Days" SortExpression="DAYS" />
                </Columns>
                <HeaderStyle BackColor="#0066FF" Font-Names="Calibri" Font-Size="18pt" ForeColor="White" Font-Bold="true"/>
                <RowStyle Font-Names="Calibri" Font-Size="20pt" HorizontalAlign="Center" Font-Bold="true" />
                <PagerSettings Visible="False" />
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hfGV3PageCount" runat="server" ClientIDMode="Static" Value="1" />
</div>

<div class="grid-container" id="grid4" style="display: none;">
    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
        <ContentTemplate>
            <asp:GridView ID="GridView4" runat="server" AutoGenerateColumns="False" 
                AllowPaging="True" PageSize="20" Width="100%"
                OnPageIndexChanging="GridView4_PageIndexChanging">
                <AlternatingRowStyle BackColor="#99CCFF" />
                <Columns>
                    <asp:BoundField DataField="PN"       HeaderText="Part #" SortExpression="PN" />
                    <asp:BoundField DataField="PART_DESC"       HeaderText="Part Desc" SortExpression="PART_DESC" />
                    <asp:BoundField DataField="SERIAL_NUMBER" HeaderText="Serial #" SortExpression="SERIAL_NUMBER" />
                    <asp:BoundField DataField="SI_NUMBER" HeaderText="WO #" SortExpression="SI_NUMBER" />
                    <asp:BoundField DataField="WTM_DESC" HeaderText="Operation" SortExpression="WTM_DESC" />
                    <asp:BoundField DataField="DUE_DATE"    HeaderText="Due Date"       ReadOnly="True" SortExpression="DUE_DATE"  DataFormatString="{0:MMMM d, yyyy}" />
                    <asp:BoundField DataField="DAYS" HeaderText="Days" SortExpression="DAYS" />
                </Columns>
                <HeaderStyle BackColor="#0066FF" Font-Names="Calibri" Font-Size="18pt" ForeColor="White" Font-Bold="true"/>
                <RowStyle Font-Names="Calibri" Font-Size="20pt" HorizontalAlign="Center" Font-Bold="true" />
                <PagerSettings Visible="False" />
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hfGV4PageCount" runat="server" ClientIDMode="Static" Value="1" />
</div>

<asp:UpdatePanel ID="upInduction" runat="server">
    <ContentTemplate>
        <asp:Label ID="lblInductionError" runat="server"
                   CssClass="alert alert-danger" Visible="false" />

        <asp:GridView ID="gvInductionOpen" runat="server" />

        <asp:Timer ID="tmrInductionRetry" runat="server"
                   Interval="10000" Enabled="false"
                   OnTick="tmrInductionRetry_Tick" />
    </ContentTemplate>
</asp:UpdatePanel>

</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="CountDownTimer" runat="server">

    <span id="content">
    <!-- Human readable duration -->
    <h1 id="Timer" class="alt-1">0h8m01s</h1>
</span>
<span id="paused">
    <a class="loader" id="pausedText">Paused</a>
</span>
<span id="ReportName">
    <a id="ReportNameText"></a>
</span>

</asp:Content>