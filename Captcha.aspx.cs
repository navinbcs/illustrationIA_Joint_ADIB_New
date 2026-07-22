using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Drawing.Drawing2D;
 
public partial class Captcha : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Bitmap bmp = new Bitmap(Server.MapPath("~\\images\\salama.jpg"));
        MemoryStream memStream = new MemoryStream();
 
        int width = bmp.Width;
        int height = bmp.Height;
        string familyName = "Arial";
        //string text = Request.Cookies["Captcha"]["value"];
         string text ="";
        try
        {
            if (Session["Captcha"].ToString() != "")
            {
                text = Session["Captcha"].ToString();
            }
            else
            {
                Random oRandom = new Random();
                int iNumber = oRandom.Next(100000, 999999);
                Session["Captcha"] = iNumber.ToString().Substring(2);
                text = Session["Captcha"].ToString();
            }
        }
        catch
        {
            Random oRandom = new Random();
            int iNumber = oRandom.Next(100000, 999999);
            Session["Captcha"] = iNumber.ToString().Substring(2);
            text = Session["Captcha"].ToString();
        }
       
       
        Bitmap bitmap = new Bitmap(bmp, new Size(width, height));
        Graphics g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
 
        int xCopyright = width - 100;
        int yCopyright = height - 40;
 
        Rectangle rect;
        Font font;
        int newfontsize = 35;
 
        font = new Font(familyName, newfontsize, FontStyle.Italic);
 
        rect = new Rectangle(xCopyright, yCopyright, 0, 0);
 
        StringFormat format = new StringFormat();
        format.Alignment = StringAlignment.Near;
        format.LineAlignment = StringAlignment.Near;
        GraphicsPath path = new GraphicsPath();
        path.AddString(text, font.FontFamily, (int)font.Style, font.Size, rect, format);
 
        HatchBrush hatchBrush = new HatchBrush(
            HatchStyle.LargeConfetti,
            Color.FromName("White"),
            Color.FromName("Black"));
        g.FillPath(hatchBrush, path);
 
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.ContentType = "image/jpeg";
 

        bitmap.Save(memStream, ImageFormat.Jpeg);
 
        bmp.Dispose();
        font.Dispose();
        hatchBrush.Dispose();
        g.Dispose();
 
        memStream.WriteTo(HttpContext.Current.Response.OutputStream);
        bitmap.Dispose();
    }
}