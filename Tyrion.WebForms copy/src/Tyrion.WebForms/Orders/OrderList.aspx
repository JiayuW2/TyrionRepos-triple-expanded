<%@ Page Title="Orders" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderList.aspx.cs" Inherits="Tyrion.WebForms.Orders.OrderList" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Orders</h2>

    <div class="card mb-3">
        <div class="card-body">
            <div class="row">
                <div class="col-md-3">
                    <label class="form-label">Status</label>
                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                        <asp:ListItem Text="-- All Statuses --" Value="" />
                        <asp:ListItem Text="Pending" Value="Pending" />
                        <asp:ListItem Text="Processing" Value="Processing" />
                        <asp:ListItem Text="Shipped" Value="Shipped" />
                        <asp:ListItem Text="Delivered" Value="Delivered" />
                        <asp:ListItem Text="Cancelled" Value="Cancelled" />
                    </asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <label class="form-label">From Date</label>
                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date" />
                </div>
                <div class="col-md-3">
                    <label class="form-label">To Date</label>
                    <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date" />
                </div>
                <div class="col-md-3 d-flex align-items-end">
                    <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-primary" OnClick="btnFilter_Click" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-outline-secondary ms-2" OnClick="btnClear_Click" />
                </div>
            </div>
        </div>
    </div>

    <asp:GridView ID="gvOrders" runat="server" CssClass="table table-striped table-hover"
        AutoGenerateColumns="False" GridLines="None"
        AllowSorting="True" AllowPaging="True" PageSize="25"
        OnPageIndexChanging="gvOrders_PageIndexChanging">
        <Columns>
            <asp:BoundField DataField="OrderId" HeaderText="Order #" SortExpression="OrderId" />
            <asp:BoundField DataField="CustomerName" HeaderText="Customer" SortExpression="CustomerName" />
            <asp:BoundField DataField="OrderDate" HeaderText="Order Date" DataFormatString="{0:MM/dd/yyyy HH:mm}" SortExpression="OrderDate" />
            <asp:BoundField DataField="ItemCount" HeaderText="Items" />
            <asp:BoundField DataField="Total" HeaderText="Total" DataFormatString="{0:C}" SortExpression="Total" />
            <asp:BoundField DataField="Status" HeaderText="Status" SortExpression="Status" />
            <asp:HyperLinkField Text="Details" DataNavigateUrlFields="OrderId" DataNavigateUrlFormatString="~/Orders/OrderDetails?id={0}" />
        </Columns>
        <PagerStyle CssClass="pagination-ys" />
    </asp:GridView>
</asp:Content>
