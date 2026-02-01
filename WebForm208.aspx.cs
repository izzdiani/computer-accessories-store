using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ITD21203Test208
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            double price208 = 0;

            if (DropDownList1.SelectedValue == "mouse")
            {
                Image1.ImageUrl = "Images208/Mouse.png";
                price208 = 29.90;
            }
            else if (DropDownList1.SelectedValue == "keyboard")
            {
                Image1.ImageUrl = "Images208/Keyboard.png";
                price208 = 49.90;
            }
            else if (DropDownList1.SelectedValue == "headphone")
            {
                Image1.ImageUrl = "Images208/Headphone.png";
                price208 = 39.90;
            }
            else if (DropDownList1.SelectedValue == "web camera")
            {
                Image1.ImageUrl = "Images208/Web Camera.png";
                price208 = 39.90;
            }
            else if (DropDownList1.SelectedValue == "thumb drive")
            {
                Image1.ImageUrl = "Images208/Thumb Drive.png";
                price208 = 25.00;
            }
            else if (DropDownList1.SelectedValue == "speaker")
            {
                Image1.ImageUrl = "Images208/Speaker.png";
                price208 = 69.90;
            }
            else if (DropDownList1.SelectedValue == "monitor")
            {
                Image1.ImageUrl = "Images208/Monitor.png";
                price208 = 329.00;
            }
            else if (DropDownList1.SelectedValue == "desktop pc")
            {
                Image1.ImageUrl = "Images208/PC.png";
                price208 = 1199.00;
            }
            else if (DropDownList1.SelectedValue == "router")
            {
                Image1.ImageUrl = "Images208/Router.png";
                price208 = 99.90;
            }

            Label1.Text = "RM " + price208.ToString("0.00");


        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int quantity208 = int.Parse(TextBox1.Text);

            double price208 = double.Parse(Label1.Text.Replace("RM ", ""));

            double total = price208 * quantity208;

            Label3.Text = "Total : RM " + total.ToString("0.00");
        }
    }
}