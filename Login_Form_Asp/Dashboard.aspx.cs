using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Login_Form_Asp
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["user"] != null)
            {
                Response.Write("Welcome to the Dashboard file" + Session["user"].ToString());
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }

        protected void logbtn_Click(object sender, EventArgs e)
        {

            if (Session["user"] != null)
            {
                Session["user"] = null;
                Response.Redirect("Login_form.aspx");
            }
        }
    }
}