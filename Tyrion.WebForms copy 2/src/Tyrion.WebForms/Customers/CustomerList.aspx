<%@ Page Title="Customers" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CustomerList.aspx.cs" Inherits="Tyrion.WebForms.Customers.CustomerList" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-3">
        <h2>Customers</h2>
        <a href="CustomerEdit" class="btn btn-primary">
            <i class="bi bi-plus-circle"></i> Add Customer
        </a>
    </div>

    <div class="card mb-3">
        <div class="card-body">
            <div class="row">
                <div class="col-md-4">
                    <div class="input-group">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search customers..." />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-outline-secondary" OnClick="btnSearch_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <asp:GridView ID="gvCustomers" runat="server" CssClass="table table-striped table-hover"
        AutoGenerateColumns="False" GridLines="None"
        AllowSorting="True" AllowPaging="True" PageSize="20"
        OnSorting="gvCustomers_Sorting" OnPageIndexChanging="gvCustomers_PageIndexChanging">
        <Columns>
            <asp:BoundField DataField="CustomerId" HeaderText="ID" SortExpression="CustomerId" />
            <asp:BoundField DataField="FirstName" HeaderText="First Name" SortExpression="FirstName" />
            <asp:BoundField DataField="LastName" HeaderText="Last Name" SortExpression="LastName" />
            <asp:BoundField DataField="Email" HeaderText="Email" SortExpression="Email" />
            <asp:BoundField DataField="Phone" HeaderText="Phone" />
            <asp:BoundField DataField="CreatedDate" HeaderText="Created" DataFormatString="{0:MM/dd/yyyy}" SortExpression="CreatedDate" />
            <asp:HyperLinkField Text="Edit" DataNavigateUrlFields="CustomerId" DataNavigateUrlFormatString="~/Customers/CustomerEdit?id={0}" />
        </Columns>
        <PagerStyle CssClass="pagination-ys" />
    </asp:GridView>
</asp:Content>
