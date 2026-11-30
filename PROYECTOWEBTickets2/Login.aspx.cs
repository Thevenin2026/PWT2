using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace PROYECTOWEBTickets2
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

            if (!IsPostBack)
            {
                CargarRolesDesdeBD();
            }
        }

        protected void btnNuevaCuenta_Click(object sender, EventArgs e)
        {
            Response.Redirect("NuevaCuenta.aspx");
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            {
                if (ddlRoles.SelectedValue == "0")
                {
                    return;
                }

                string connStr = ConfigurationManager.ConnectionStrings["ConexionBDProyecto"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connStr))
                {

                    string query = "SELECT IdUsuario, Nombre, IdRol FROM Usuarios " +
                        "WHERE Usuario = @usuario AND Clave = @clave AND IdRol = @idRol";


                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text.Trim());
                    cmd.Parameters.AddWithValue("@clave", txtContraseña.Text.Trim()); 
                    cmd.Parameters.AddWithValue("@idRol", ddlRoles.SelectedValue);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                      
                        Session["IdUsuario"] = reader["IdUsuario"];
                        Session["Nombre"] = reader["Nombre"];
                        Session["IdRol"] = reader["IdRol"];

                        int idRol = Convert.ToInt32(reader["IdRol"]);

         
                        if (idRol == 1) 
                        {
                            Response.Redirect("Configuracion.aspx");
                        }
                        else if (idRol == 2)
                        {
                            Response.Redirect("MenuPrincipalAgente.aspx");
                        }
                        else if (idRol == 3)
                        {
                            Response.Redirect("CrearTicket.aspx");
                        }
                    }
                }
            }
        }

        protected void btnAtras_Click(object sender, EventArgs e)
        {
            Response.Redirect("Inicio.aspx");
        }


        protected void ddlRoles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlRoles.SelectedValue))
            {
                Response.Redirect(ddlRoles.SelectedValue);
            }
        }

        private void CargarRolesDesdeBD()
        {
            string conexion = ConfigurationManager.ConnectionStrings["ConexionBDProyecto"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("SELECT IdRol, Nombre FROM Roles", con);
                con.Open();

                ddlRoles.DataSource = cmd.ExecuteReader();
                ddlRoles.DataTextField = "Nombre";
                ddlRoles.DataValueField = "IdRol";
                ddlRoles.DataBind();
            }
        }
    }
}