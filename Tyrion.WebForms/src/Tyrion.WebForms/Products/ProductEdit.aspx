<%@ Page Title="Edit Product" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductEdit.aspx.cs" Inherits="Tyrion.WebForms.Products.ProductEdit" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <h2>
        <asp:Label ID="lblPageTitle" runat="server" Text="New Product" />
    </h2>

    <div class="card">
        <div class="card-body">
            <asp:HiddenField ID="hfProductId" runat="server" Value="0" />

            <div class="row mb-3">
                <div class="col-md-6">
                    <label class="form-label">Product Name</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" />
                    <asp:RequiredFieldValidator ID="rfvName" runat="server"
                        ControlToValidate="txtName"
                        ErrorMessage="Product Name is required."
                        CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="col-md-6">
                    <label class="form-label">SKU</label>
                    <asp:TextBox ID="txtSku" runat="server" CssClass="form-control" />
                    <asp:RequiredFieldValidator ID="rfvSku" runat="server"
                        ControlToValidate="txtSku"
                        ErrorMessage="SKU is required."
                        CssClass="text-danger" Display="Dynamic" />
                </div>
            </div>

            <div class="row mb-3">
                <div class="col-md-4">
                    <label class="form-label">Category</label>
                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select">
                        <asp:ListItem Text="-- Select Category --" Value="" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvCategory" runat="server"
                        ControlToValidate="ddlCategory"
                        InitialValue=""
                        ErrorMessage="Category is required."
                        CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="col-md-4">
                    <label class="form-label">Price</label>
                    <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" TextMode="Number" />
                    <asp:RequiredFieldValidator ID="rfvPrice" runat="server"
                        ControlToValidate="txtPrice"
                        ErrorMessage="Price is required."
                        CssClass="text-danger" Display="Dynamic" />
                    <asp:RangeValidator ID="rvPrice" runat="server"
                        ControlToValidate="txtPrice"
                        MinimumValue="0.01" MaximumValue="999999.99" Type="Double"
                        ErrorMessage="Price must be between 0.01 and 999999.99."
                        CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="col-md-4">
                    <label class="form-label">Stock Quantity</label>
                    <asp:TextBox ID="txtStockQuantity" runat="server" CssClass="form-control" TextMode="Number" />
                </div>
            </div>

            <div class="row mb-3">
                <div class="col-md-12">
                    <label class="form-label">Description</label>
                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" />
                </div>
            </div>

            <div class="row mb-3">
                <div class="col-md-4">
                    <div class="form-check">
                        <asp:CheckBox ID="chkIsActive" runat="server" CssClass="form-check-input" Checked="true" />
                        <label class="form-check-label">Active</label>
                    </div>
                </div>
            </div>

            <div class="mt-3">
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                <a href="ProductList" class="btn btn-secondary ms-2">Cancel</a>
            </div>

            <asp:Label ID="lblMessage" runat="server" CssClass="text-success mt-2 d-block" Visible="false" />
        </div>
    </div>
</asp:Content>
