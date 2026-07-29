<%@ Page Title="Products" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductList.aspx.cs" Inherits="Tyrion.WebForms.Products.ProductList" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-3">
        <h2>Products</h2>
        <a href="ProductEdit" class="btn btn-primary">
            <i class="bi bi-plus-circle"></i> Add Product
        </a>
    </div>

    <div class="card mb-3">
        <div class="card-body">
            <div class="row">
                <div class="col-md-4">
                    <label class="form-label">Filter by Category</label>
                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select"
                        AutoPostBack="True" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                        <asp:ListItem Text="-- All Categories --" Value="" />
                    </asp:DropDownList>
                </div>
            </div>
        </div>
    </div>

    <asp:GridView ID="gvProducts" runat="server" CssClass="table table-striped table-hover"
        AutoGenerateColumns="False" GridLines="None"
        AllowSorting="True" AllowPaging="True" PageSize="20"
        OnPageIndexChanging="gvProducts_PageIndexChanging">
        <Columns>
            <asp:BoundField DataField="ProductId" HeaderText="ID" SortExpression="ProductId" />
            <asp:BoundField DataField="Name" HeaderText="Product Name" SortExpression="Name" />
            <asp:BoundField DataField="CategoryName" HeaderText="Category" SortExpression="CategoryName" />
            <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="{0:C}" SortExpression="Price" />
            <asp:BoundField DataField="StockQuantity" HeaderText="Stock" SortExpression="StockQuantity" />
            <asp:CheckBoxField DataField="IsActive" HeaderText="Active" />
            <asp:HyperLinkField Text="Edit" DataNavigateUrlFields="ProductId" DataNavigateUrlFormatString="~/Products/ProductEdit?id={0}" />
        </Columns>
        <PagerStyle CssClass="pagination-ys" />
    </asp:GridView>
</asp:Content>
