using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PROYECTOWEBTickets2
{
    public partial class NuevaCuenta : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarRoles();
            }
        }

        private void CargarRoles()
        {
            string connStr = ConfigurationManager.ConnectionStrings["ConexionBDProyecto"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT IdRol, NombreRol FROM Roles", con);
                con.Open();
                ddlRoles.DataSource = cmd.ExecuteReader();
                ddlRoles.DataTextField = "NombreRol";
                ddlRoles.DataValueField = "IdRol";
                ddlRoles.DataBind();
                ddlRoles.Items.Insert(0, new ListItem("Selecciona un rol...", "0"));
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {

            string connStr = ConfigurationManager.ConnectionStrings["ConexionBDProyecto"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                string check = "SELECT COUNT(*) FROM Usuarios WHERE Usuario = @usuario OR CorreoElectronico = @correo";
                using (SqlCommand cmdCheck = new SqlCommand(check, con))
                {
                    cmdCheck.Parameters.AddWithValue("@usuario", txtUsuario.Text.Trim());
                    cmdCheck.Parameters.AddWithValue("@correo", txtCorreo.Text.Trim());
                    int existe = (int)cmdCheck.ExecuteScalar();
                    if (existe > 0)
                    {
                        lblMensaje.Text = "Ese usuario o correo ya está registrado.";
                        return;
                    }
                }

                // Insertar
                string insert = "INSERT INTO Usuarios (Nombre, Usuario, CorreoElectronico, Clave, IdRol) VALUES (@nombre, @usuario, @correo, @clave, @idRol)";
                using (SqlCommand cmd = new SqlCommand(insert, con))
                {
                    cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text.Trim());
                    cmd.Parameters.AddWithValue("@correo", txtCorreo.Text.Trim());
                    cmd.Parameters.AddWithValue("@clave", txtContraseña.Text.Trim());
                    cmd.Parameters.AddWithValue("@idRol", ddlRoles.SelectedValue);

                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("Login.aspx");
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("login.aspx");
        }
    }
}