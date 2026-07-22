Imports System
Imports System.IO
Imports System.Data
Imports System.data.SqlClient
Imports System.Net
Imports System.Drawing
Imports System.Drawing.Text

Partial Class test1
   Inherits System.Web.UI.Page

    
    Public Shared Function CreateRandomString(ByVal lenght As Integer) As String

        Dim guidResult As String = System.Guid.NewGuid().ToString()
        guidResult = guidResult.Replace("-", String.Empty)
        Return guidResult.Substring(0, lenght)

    End Function





    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Try
                Dim bmp As New Bitmap(Server.MapPath("~\images\salama1.jpg"))
                Dim memStream As New IO.MemoryStream()
                Dim bitmap As Bitmap
                Dim g As Graphics

                Dim width As Integer = bmp.Width

                Dim height As Integer = bmp.Height

                Dim familyName As String = "Arial"
                Dim text As String


                text = CreateRandomString(5)
                Session("Msg") = text
                bitmap = New Bitmap(bmp, New Size(width, height))

                g = Graphics.FromImage(bitmap)

                g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias


                Dim xCopyright = width - 100

                Dim yCopyright = height - 37.5



                Dim rect As Rectangle
                Dim font As Font
                'Dim newfontsize As Integer = 45
                Dim newfontsize As Integer = 30


                font = New Font(familyName, newfontsize, FontStyle.Italic)

                rect = New Rectangle(xCopyright, yCopyright, 0, 0)

                Dim format As New StringFormat
                format.Alignment = StringAlignment.Near
                format.LineAlignment = StringAlignment.Near
                Dim path As New Drawing2D.GraphicsPath
                path.AddString(text, font.FontFamily, font.Style, font.Size, rect, format)

                Dim hatchBrush As New Drawing2D.HatchBrush(Drawing2D.HatchStyle.LargeConfetti.GetHashCode, Color.FromName("Black"), Color.FromName("Black"))

                g.FillPath(hatchBrush, path)
                HttpContext.Current.Response.Clear()

                HttpContext.Current.Response.ContentType = "image/jpeg"
                bitmap.Save(memStream, System.Drawing.Imaging.ImageFormat.Jpeg)



                bmp.Dispose()

                font.Dispose()

                hatchBrush.Dispose()

                g.Dispose()



                memStream.WriteTo(HttpContext.Current.Response.OutputStream)

                bitmap.Dispose()


            Catch ex As Exception

            End Try
        End If
    End Sub
End Class






