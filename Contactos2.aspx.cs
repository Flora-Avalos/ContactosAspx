using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;

using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace Contactos.aspx
{
    public partial class Contactos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarContactos();
            }
        }
        //Cuando se "Edita" en una fila, este metodo pone en modo edicion para q se puedan mofificar los datos
        protected void gvContactos_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvContactos.EditIndex = e.NewEditIndex;
            CargarContactos();
        }

        //hace la actualizacion "real" en la base de datos del contacto q el usuario modidica
        protected void gvContactos_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvContactos.EditIndex = -1;
            CargarContactos();
        }

        // Va actualizar los nuevos datos que el usuario ingrese 
        protected void gvContactos_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(gvContactos.DataKeys[e.RowIndex].Value);
            GridViewRow row = gvContactos.Rows[e.RowIndex];
            string nombre = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();
            string telefono = ((TextBox)row.Cells[2].Controls[0]).Text.Trim();
            string email = ((TextBox)row.Cells[3].Controls[0]).Text.Trim();

            //valida q ninguno de los campos esten  vacios 
            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(telefono) ||
                string.IsNullOrWhiteSpace(email))
            {
                lblMensaje.Text = "Todos los campos son obligatorios para editar.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                string query = "UPDATE CONTACTOS SET Nombre = @Nombre, Telefono = @Telefono, Email = @Email WHERE Id = @Id";
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Telefono", telefono);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Id", id);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMensaje.Text = "Contacto actualizado correctamente.";
                lblMensaje.ForeColor = System.Drawing.Color.Green;

                gvContactos.EditIndex = -1;
                CargarContactos();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al actualizar contacto: " + ex.Message;
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }
        //este metodo elimina al contacto q elijamos y actualiza la vista q refleja el cambio
        protected void gvContactos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvContactos.DataKeys[e.RowIndex].Value);

            try
            {
                string query = "DELETE FROM CONTACTOS WHERE Id = @Id";

                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMensaje.Text = "Contacto eliminado correctamente.";
                lblMensaje.ForeColor = System.Drawing.Color.Green;

                CargarContactos();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al eliminar contacto: " + ex.Message;
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }



        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            lblMensaje.ForeColor = System.Drawing.Color.Red;

            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))

            {
                lblMensaje.Text = "Todos los campos son OBLIGATORIOS.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            { 
            string query = "INSERT INTO CONTACTOS (Nombre, Telefono, Email) VALUES (@Nombre, @Telefono, @Email)";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());

                conn.Open();
                cmd.ExecuteNonQuery();

            }

            lblMensaje.ForeColor = System.Drawing.Color.Green;
            lblMensaje.Text = "Contacto agregado correctamente.";

            // Limpia los campos
            txtNombre.Text = "";
            txtTelefono.Text = "";
            txtEmail.Text = "";

            // Recargar GridView con datos actualizados
            CargarContactos();
            }
            catch (Exception ex)
            {
            lblMensaje.Text = "Error al agregar contacto: " + ex.Message;
            }

        }
        private void CargarContactos()
        {
            string query = "SELECT * FROM CONTACTOS";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvContactos.DataSource = dt;
                gvContactos.DataBind();
            }
        }

    }


    
    
}