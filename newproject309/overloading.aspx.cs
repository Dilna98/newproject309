using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace newproject309
{
    public partial class overloading : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        public int area(int a)
        {
            return a * a;

        }
        public int area(int b,int h)
        {
            int c;
            c = b * h;
            return c;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int a, b,h;
            a = Convert.ToInt32(TextBox1.Text);
            b = Convert.ToInt32(TextBox2.Text);
            h = Convert.ToInt32(TextBox5.Text);
            TextBox3.Text = area(b,h).ToString();
            TextBox4.Text = area(a).ToString();
        }
    }
}