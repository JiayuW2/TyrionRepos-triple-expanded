<%@ Page Title="Inventory - Stock Levels" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StockLevels.aspx.cs" Inherits="Tyrion.WebForms.Inventory.StockLevels" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .low-stock { background-color: #f8d7da !important; }
        .out-of-stock { background-color: #dc3545 !important; color: white; }
    </style>
</asp:Content>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Inventory - Stock Levels</h2>

    <div class="row mb-3">
        <div class="col-md-3">
            <div class="card border-danger">
                <div class="card-body text-center">
                    <h5 class="card-title text-danger">Out of Stock</h5>
                    <p class="card-text fs-2">
                        <asp:Label ID="lblOutOfStock" runat="server" Text="0" />
                    </p>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card border-warning">
                <div class="card-body text-center">
                    <h5 class="card-title text-warning">Low Stock</h5>
                    <p class="card-text fs-2">
                        <asp:Label ID="lblLowStock" runat="server" Text="0" />
                    </p>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card border-success">
                <div class="card-body text-center">
                    <h5 class="card-title text-success">In Stock</h5>
                    <p class="card-text fs-2">
                        <asp:Label ID="lblInStock" runat="server" Text="0" />
                    </p>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card">
                <div class="card-body text-center">
                    <h5 class="card-title">Total SKUs</h5>
                    <p class="card-text fs-2">
                        <asp:Label ID="lblTotalSkus" runat="server" Text="0" />
                    </p>
                </div>
            </div>
        </div>
    </div>

    <div class="card">
        <div class="card-header d-flex justify-content-between align-items-center">
            <h5 class="mb-0">Stock Levels</h5>
            <div class="form-check">
                <asp:CheckBox ID="chkShowLowOnly" runat="server" AutoPostBack="True"
                    OnCheckedChanged="chkShowLowOnly_CheckedChanged" />
                <label class="form-check-label">Show low stock only</label>
            </div>
        </div>
        <div class="card-body">
            <asp:GridView ID="gvStockLevels" runat="server" CssClass="table table-striped table-hover"
                AutoGenerateColumns="False" GridLines="None"
                AllowSorting="True" AllowPaging="True" PageSize="30"
                OnRowDataBound="gvStockLevels_RowDataBound"
                OnPageIndexChanging="gvStockLevels_PageIndexChanging">
                <Columns>
                    <asp:BoundField DataField="Sku" HeaderText="SKU" SortExpression="Sku" />
                    <asp:BoundField DataField="ProductName" HeaderText="Product" SortExpression="ProductName" />
                    <asp:BoundField DataField="CategoryName" HeaderText="Category" SortExpression="CategoryName" />
                    <asp:BoundField DataField="QuantityOnHand" HeaderText="On Hand" SortExpression="QuantityOnHand" />
                    <asp:BoundField DataField="ReorderPoint" HeaderText="Reorder Point" />
                    <asp:BoundField DataField="QuantityOnOrder" HeaderText="On Order" />
                    <asp:BoundField DataField="LastRestocked" HeaderText="Last Restocked" DataFormatString="{0:MM/dd/yyyy}" />
                </Columns>
                <PagerStyle CssClass="pagination-ys" />
            </asp:GridView>
        </div>
    </div>
</asp:Content>
