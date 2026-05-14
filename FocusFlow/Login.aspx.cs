using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FocusFlow
{
    public partial class Login : System.Web.UI.Page
    {
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string mode = hfMode.Value;
            string connStr = WebConfigurationManager.ConnectionStrings["conn"].ConnectionString;

            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblMessage.Text = "Username and password are required.";
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                if (mode == "login")
                {
                    string query = "SELECT UserId FROM Users WHERE Username = @u AND Password = @p";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                        cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            int userId = Convert.ToInt32(result);
                            Session["UserId"] = userId;  // Save UserId to session here
                            Response.Redirect("Main.aspx");
                        }
                        else
                        {
                            lblMessage.Text = "Invalid username or password.";
                        }
                    }

                }
                else if (mode == "signup")
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(txtEmail.Text))
                        {
                            lblMessage.Text = "Email is required for signup.";
                            return;
                        }

                        string query = "INSERT INTO Users (Username, Password, Email) OUTPUT INSERTED.UserId VALUES (@u, @p, @e)";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                            cmd.Parameters.AddWithValue("@p", txtPassword.Text);
                            cmd.Parameters.AddWithValue("@e", txtEmail.Text);

                            int newUserId = (int)cmd.ExecuteScalar();
                            Session["UserId"] = newUserId;
                        }

                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Account created! Please log in.";
                        hfMode.Value = "login";
                        ClientScript.RegisterStartupScript(this.GetType(), "flipToLogin", "toggleForm();", true);
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627)
                            lblMessage.Text = "Username already exists.";
                        else
                            lblMessage.Text = "Database error: " + ex.Message;
                    }
                }
            }
        }
    }
}