<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Contactos2.aspx.cs" Inherits="Contactos.aspx.Contactos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Gestion de Contactos</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
    <div class="container mt-5">
        <div class="card shadow-sm p-4 border rounded">
            <h2 class="mb-4 text-center">Gestión de Contactos</h2>

            <asp:Label ID="lblMensaje" runat="server" CssClass="mb-3 fw-bold"></asp:Label>

            <div class="mb-3">
                <label for="txtNombre" class="form-label">Nombre</label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" />
            </div>

            <div class="mb-3">
                <label for="txtTelefono" class="form-label">Teléfono</label>
                <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" />
            </div>

            <div class="mb-3">
                <label for="txtEmail" class="form-label">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
            </div>

            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="btn btn-primary" OnClick="btnAgregar_Click" />

            <div id="loader" style="display:none; position:fixed; left:50%; top:50%; transform:translate(-50%, -50%);
                border: 8px solid #f3f3f3; border-top: 8px solid #3498db; border-radius: 50%; width: 60px; height: 60px;
                animation: spin 1s linear infinite; z-index:9999;">
            </div>
            <asp:GridView ID="gvContactos" runat="server" CssClass="table table-striped table-hover mt-4"
                AutoGenerateColumns="false" DataKeyNames="Id"
                OnRowEditing="gvContactos_RowEditing" OnRowCancelingEdit="gvContactos_RowCancelingEdit"
                OnRowUpdating="gvContactos_RowUpdating" OnRowDeleting="gvContactos_RowDeleting">

                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="True" ItemStyle-Width="50px" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                    <asp:BoundField DataField="Email" HeaderText="Email" />
                    <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
                </Columns>

            </asp:GridView>
            <style>
              @keyframes spin {
                 0% { transform: rotate(0deg); }
                 100% { transform: rotate(360deg); }
               }
             </style>
             <script>
                 // Función para mostrar el loader
                 function mostrarLoader() {
                     document.getElementById('loader').style.display = 'block';
                 }

                 // Función para ocultar el loader (opcional si quieres usarla)
                 function ocultarLoader() {
                     document.getElementById('loader').style.display = 'none';
                 }

                 // Cuando la página haya cargado, asignamos el evento click al botón btnAgregar
                 window.onload = function () {
                     document.getElementById('<%= btnAgregar.ClientID %>').addEventListener('click', function () {
                         mostrarLoader();
                     });
                 }
             </script>
             <script>
                 // Mostrar loader cuando se envía el formulario (postback)
                 document.getElementById('form1').addEventListener('submit', function () {
                     document.getElementById('loader').style.display = 'block';
                 });

                 // Asegurar que loader esté oculto cuando la página termine de cargar
                 window.onload = function () {
                     document.getElementById('loader').style.display = 'none';
                 };
             </script>

        </div>
    </div>
</form>
</body>
</html>
