<%@ Page Title="Order Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderDetails.aspx.cs" Inherits="Tyrion.WebForms.Orders.OrderDetails" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-3">
        <h2>Order #<asp:Label ID="lblOrderId" runat="server" /></h2>
        <a href="OrderList" class="btn btn-outline-secondary">Back to Orders</a>
    </div>

    <div class="row">
        <div class="col-md-6">
            <div class="card mb-3">
                <div class="card-header">
                    <h5>Order Information</h5>
                </div>
                <div class="card-body">
                    <dl class="row mb-0">
                        <dt class="col-sm-4">Customer</dt>
                        <dd class="col-sm-8"><asp:Label ID="lblCustomerName" runat="server" /></dd>

                        <dt class="col-sm-4">Order Date</dt>
                        <dd class="col-sm-8"><asp:Label ID="lblOrderDate" runat="server" /></dd>

                        <dt class="col-sm-4">Status</dt>
                        <dd class="col-sm-8"><asp:Label ID="lblStatus" runat="server" CssClass="badge bg-primary" /></dd>

                        <dt class="col-sm-4">Subtotal</dt>
                        <dd class="col-sm-8"><asp:Label ID="lblSubtotal" runat="server" /></dd>

                        <dt class="col-sm-4">Shipping</dt>
                        <dd class="col-sm-8"><asp:Label ID="lblShipping" runat="server" /></dd>

                        <dt class="col-sm-4">Tax</dt>
                        <dd class="col-sm-8"><asp:Label ID="lblTax" runat="server" /></dd>

                        <dt class="col-sm-4"><strong>Total</strong></dt>
                        <dd class="col-sm-8"><strong><asp:Label ID="lblTotal" runat="server" /></strong></dd>
                    </dl>
                </div>
            </div>
        </div>

        <div class="col-md-6">
            <div class="card mb-3">
                <div class="card-header">
                    <h5>Update Status</h5>
                </div>
                <div class="card-body">
                    <div class="input-group">
                        <asp:DropDownList ID="ddlNewStatus" runat="server" CssClass="form-select">
                            <asp:ListItem Text="Pending" Value="Pending" />
                            <asp:ListItem Text="Processing" Value="Processing" />
                            <asp:ListItem Text="Shipped" Value="Shipped" />
                            <asp:ListItem Text="Delivered" Value="Delivered" />
                            <asp:ListItem Text="Cancelled" Value="Cancelled" />
                        </asp:DropDownList>
                        <asp:Button ID="btnUpdateStatus" runat="server" Text="Update" CssClass="btn btn-primary" OnClick="btnUpdateStatus_Click" />
                    </div>
                    <asp:Label ID="lblStatusMessage" runat="server" CssClass="text-success mt-2 d-block" Visible="false" />
                </div>
            </div>
        </div>
    </div>

    <div class="card mb-3">
        <div class="card-header">
            <h5>Order Items</h5>
        </div>
        <div class="card-body">
            <asp:GridView ID="gvOrderItems" runat="server" CssClass="table table-striped"
                AutoGenerateColumns="False" GridLines="None">
                <Columns>
                    <asp:BoundField DataField="ProductName" HeaderText="Product" />
                    <asp:BoundField DataField="Sku" HeaderText="SKU" />
                    <asp:BoundField DataField="Quantity" HeaderText="Qty" />
                    <asp:BoundField DataField="UnitPrice" HeaderText="Unit Price" DataFormatString="{0:C}" />
                    <asp:BoundField DataField="LineTotal" HeaderText="Line Total" DataFormatString="{0:C}" />
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <div class="card">
        <div class="card-header">
            <h5>Status History</h5>
        </div>
        <div class="card-body">
            <asp:GridView ID="gvStatusHistory" runat="server" CssClass="table table-sm"
                AutoGenerateColumns="False" GridLines="None">
                <Columns>
                    <asp:BoundField DataField="Timestamp" HeaderText="Date/Time" DataFormatString="{0:MM/dd/yyyy HH:mm}" />
                    <asp:BoundField DataField="FromStatus" HeaderText="From" />
                    <asp:BoundField DataField="ToStatus" HeaderText="To" />
                    <asp:BoundField DataField="ChangedBy" HeaderText="Changed By" />
                    <asp:BoundField DataField="Notes" HeaderText="Notes" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
