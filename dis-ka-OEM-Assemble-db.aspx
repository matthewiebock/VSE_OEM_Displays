<%@ Page Title="" Language="C#" MasterPageFile="~/OEM_Displays.Master" AutoEventWireup="true" CodeBehind="Dis-ka-OEM-Assemble-Dashboard.aspx.cs" Inherits="VSE_OEM_Displays.dis_ka_OEM_Assemble_db" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        .kpi-strip {
            display: flex;
            gap: 10px;
            margin: 8px 0 14px 0;
            flex-wrap: wrap;
        }
        .kpi-card {
            flex: 1 1 0;
            min-width: 130px;
            border-radius: 6px;
            padding: 10px 14px;
            color: #ffffff;
            text-align: center;
        }
        .kpi-card .kpi-label {
            font-family: Calibri;
            font-size: 13pt;
            font-weight: bold;
            letter-spacing: 0.5px;
            display: block;
        }
        .kpi-card .kpi-value {
            font-family: Calibri;
            font-size: 30pt;
            font-weight: bold;
            display: block;
            line-height: 1.1;
        }
        .kpi-past-due, .kpi-due-today { background-color: #cc0000; }
        .kpi-due-3 { background-color: #e07b00; }
        .kpi-due-7 { background-color: #cca300; }
        .kpi-total { background-color: #003366; }

        .category-strip {
            display: flex;
            gap: 10px;
            margin: 0 0 14px 0;
            flex-wrap: wrap;
        }
        .category-card {
            flex: 1 1 0;
            min-width: 130px;
            border: 2px solid #0066FF;
            border-radius: 6px;
            padding: 6px 12px;
            text-align: center;
            background-color: #001a33;
            color: #ffffff;
        }
        .category-card.active {
            background-color: #0066FF;
        }
        .category-card .category-name {
            font-family: Calibri;
            font-size: 13pt;
            font-weight: bold;
            display: block;
        }
        .category-card .category-count {
            font-family: Calibri;
            font-size: 18pt;
            font-weight: bold;
            display: block;
        }
    </style>

    <script>
        // Variables
        var PageRefreshDuration = 40000; // sec * 1000 

        //======================================
        // Script to Swap Title for Each Grid
        //======================================
        var picPaths = ['images/Assembly ev.png'],   // Report Title Images Location
            reportName = ['Fuel Control', 'Governor', 'Fuel Pump', 'Misc'],  // Define the Report Names
            reportTitle = ['OEM Fuel Control', 'OEM Governor', 'OEM Fuel Pump', 'OEM Misc'],
            categoryCardIds = ['catCardFC', 'catCardGov', 'catCardFP', 'catCardMisc'],
            curPic = -1;

        var imgO = new Array();
        for (i = 0; i < picPaths.length; i++) {
            imgO[i] = new Image();
            imgO[i].src = picPaths[i];
        }

        function highlightCategoryCard(index) {
            for (var i = 0; i < categoryCardIds.length; i++) {
                var el = document.getElementById(categoryCardIds[i]);
                if (!el) continue;
                if (i === index) {
                    el.classList.add('active');
                } else {
                    el.classList.remove('active');
                }
            }
        }

        $(document).ready(function () {
            var $grids = $('.grid-container');

            imgCont = document.getElementById('imgBanner');

            curPic = (++curPic > reportName.length - 1) ? 0 : curPic;
            imgCont.src = imgO[0].src;

            console.log("Current : " + curPic);

            updateLabel(reportTitle[curPic]);
            $(".footer #ReportNameText").text(reportName[curPic]);
            highlightCategoryCard(curPic);

            function cycleDivs() {

                console.log("cycle div");
                curPic = (++curPic > reportName.length - 1) ? 0 : curPic;
                imgCont.src = imgO[0].src;

                console.log("Current 1 : " + curPic);

                updateLabel(reportTitle[curPic]);
                $(".footer #ReportNameText").text(reportName[curPic]);
                highlightCategoryCard(curPic);
                //console.log("Title 1: " + reportTitle[curPic]);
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

                setTimeout(cycleDivs, 30000);
            } 

            // Start the cycle after an initial delay
            setTimeout(cycleDivs, 30000);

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

        //=================================================
        // Script to Color te Rows with the defined rules
        //=================================================
        $(document).ready(function () {

            $('#Data_GridView1 tr').each(function () {
                var d_col = parseFloat($(this).children('td:eq(6)').text());

                var COLOR = {
                    red: '#ff0000', // exceeds due date (past due)
                    yellow: '#ffff00', // 1-2 days from due date
                    orange: '#ffa500', // 3-5 days from due date
                    green: '#92d050', // more than 5 days out
                    pink: '#e2b3a8'  // (kept from original, see note below)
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

            $('#Data_GridView2 tr').each(function () {
                var d_col = parseFloat($(this).children('td:eq(6)').text());

                var COLOR = {
                    red: '#ff0000', // exceeds due date (past due)
                    yellow: '#ffff00', // 1-2 days from due date
                    orange: '#ffa500', // 3-5 days from due date
                    green: '#92d050', // more than 5 days out
                    pink: '#e2b3a8'  // (kept from original, see note below)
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

            $('#Data_GridView3 tr').each(function () {
                var d_col = parseFloat($(this).children('td:eq(6)').text());

                var COLOR = {
                    red: '#ff0000', // exceeds due date (past due)
                    yellow: '#ffff00', // 1-2 days from due date
                    orange: '#ffa500', // 3-5 days from due date
                    green: '#92d050', // more than 5 days out
                    pink: '#e2b3a8'  // (kept from original, see note below)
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

            $('#Data_GridView4 tr').each(function () {
                var d_col = parseFloat($(this).children('td:eq(6)').text());

                var COLOR = {
                    red: '#ff0000', // exceeds due date (past due)
                    yellow: '#ffff00', // 1-2 days from due date
                    orange: '#ffa500', // 3-5 days from due date
                    green: '#92d050', // more than 5 days out
                    pink: '#e2b3a8'  // (kept from original, see note below)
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
    <a href="images/">images/</a><a href="css/">css/</a>
    <img id="imgBanner" class = "titleev"  src="images/Assembly ev.png" />
    <div id="pagetitle" class="pagetitle">
        <asp:Label ID="lblReportTitle"  ClientIDMode="Static" runat="server" Text="Report Title" />
    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Data" runat="server">

<asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>

        <div class="kpi-strip">
            <div class="kpi-card kpi-past-due">
                <asp:Label ID="lblPastDue" CssClass="kpi-value" runat="server" Text="0" />
                <asp:Label CssClass="kpi-label" runat="server" Text="Past Due" />
            </div>
            <div class="kpi-card kpi-due-today">
                <asp:Label ID="lblDueToday" CssClass="kpi-value" runat="server" Text="0" />
                <asp:Label CssClass="kpi-label" runat="server" Text="Due Today" />
            </div>
            <div class="kpi-card kpi-due-3">
                <asp:Label ID="lblDue3Days" CssClass="kpi-value" runat="server" Text="0" />
                <asp:Label CssClass="kpi-label" runat="server" Text="Due Next 3 Days" />
            </div>
            <div class="kpi-card kpi-due-7">
                <asp:Label ID="lblDue7Days" CssClass="kpi-value" runat="server" Text="0" />
                <asp:Label CssClass="kpi-label" runat="server" Text="Due Next 7 Days" />
            </div>
            <div class="kpi-card kpi-total">
                <asp:Label ID="lblTotalUnits" CssClass="kpi-value" runat="server" Text="0" />
                <asp:Label CssClass="kpi-label" runat="server" Text="Total Units" />
            </div>
        </div>

        <div class="category-strip">
            <div class="category-card active" id="catCardFC">
                <asp:Label CssClass="category-name" runat="server" Text="Fuel Control" />
                <asp:Label ID="lblCatFuelControl" CssClass="category-count" runat="server" Text="0" />
            </div>
            <div class="category-card" id="catCardGov">
                <asp:Label CssClass="category-name" runat="server" Text="Governor" />
                <asp:Label ID="lblCatGovernor" CssClass="category-count" runat="server" Text="0" />
            </div>
            <div class="category-card" id="catCardFP">
                <asp:Label CssClass="category-name" runat="server" Text="Fuel Pump" />
                <asp:Label ID="lblCatFuelPump" CssClass="category-count" runat="server" Text="0" />
            </div>
            <div class="category-card" id="catCardMisc">
                <asp:Label CssClass="category-name" runat="server" Text="Misc" />
                <asp:Label ID="lblCatMisc" CssClass="category-count" runat="server" Text="0" />
            </div>
        </div>

        <div class="grid-container" id="grid1" style="display: block;">
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" 
            AllowPaging="false" PageSize="25" Width="100%">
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
        </asp:GridView>
        </div>
        
        <div class="grid-container" id="grid2" style="display: none;">
            <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" 
                AllowPaging="false" PageSize="25" Width="100%">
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
            </asp:GridView>
            </div>

        <div class="grid-container" id="grid3" style="display: none;">
            <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="False" 
                AllowPaging="false" PageSize="25" Width="100%">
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
            </asp:GridView>
            </div>

        <div class="grid-container" id="grid4" style="display: none;">
            <asp:GridView ID="GridView4" runat="server" AutoGenerateColumns="False" 
                AllowPaging="false" PageSize="25" Width="100%">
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
            </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="CountDownTimer" runat="server">

    <span id="content">
    <!-- Human readable duration -->
    <h1 id="Timer" class="alt-1">0h2m01s</h1>
</span>
<span id="paused">
    <a class="loader" id="pausedText">Paused</a>
</span>
<span id="ReportName">
    <a id="ReportNameText"></a>
</span>

</asp:Content>
