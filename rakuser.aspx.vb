
Imports System
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports System.Data.SqlClient
Partial Class rakuser
    Inherits System.Web.UI.Page

  
    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        Try
            Label6.Text = ""
            If Trim(txtemail.Text) = "" Then
                Label6.Visible = True
                Label6.Text = "Email can not be blank."
                Exit Sub
            End If
            If Trim(txtname.Text) = "" Then
                Label6.Visible = True
                Label6.Text = "Name can not be blank ."
                Exit Sub
            End If
            If Trim(txtMobile.Text) = "" Then
                Label6.Visible = True
                Label6.Text = "Mobile No can not be blank ."
                Exit Sub
            End If
            If Trim(txtbankcode.Text) <> "rak#200#" Then
                Label6.Visible = True
                Label6.Text = "Bank Code is not valid"
                Exit Sub
            End If
            lblerror.Text = ""

            Dim sqlconn As String
            Dim web_conn As SqlConnection
            Dim web_cmd As SqlCommand
            Dim sqry As String
            Dim dr As SqlDataReader
            Dim domain_status As Integer

            Dim mcount As Integer
            Dim bank_name, bank_domain, bank_domain2 As String
            Dim cnt As Integer
            Dim param As SqlParameter
            Dim mobile_no As String
            mobile_no = DropMob.Text & txtMobile.Text



            web_conn = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("web_illustrateConnectionString").ConnectionString)

            Dim count As Integer

            Try
                web_conn.Open()
                sqry = ""
                sqry = "select count(*) from Rak_illustration where Email='" & Replace(Trim(HttpUtility.HtmlEncode(txtemail.Text)), "'", "''") & "' "

                web_cmd = New SqlCommand(sqry, web_conn)
                dr = web_cmd.ExecuteReader
                Try


                    dr.Read()
                    count = dr(0)

                Catch ex As Exception

                End Try
                dr.Close()
                web_conn.Close()
            Catch ex As Exception

            End Try


            If count = 0 Then
                sqry = ""
                sqry = "Insert into Rak_illustration (Name,email,Contact1,Contact2) values ('" & Replace(Trim(HttpUtility.HtmlEncode(txtname.Text)), "'", "''") & "', " & _
                        " '" & Replace(Trim(HttpUtility.HtmlEncode(txtemail.Text)), "'", "''") & "','" & mobile_no & "','" & mobile_no & "')"
                web_conn.Open()
                web_cmd = New SqlCommand(sqry, web_conn)
                web_cmd.ExecuteNonQuery()
                web_cmd.Cancel()
                web_conn.Close()

                lblerror.Text = "Saved Successfully"
                lblerror.Visible = True
            Else
                lblerror.Text = "The user is already exist in the system"
                lblerror.Visible = True
            End If

            Try
                txtname.Text = ""
                txtMobile.Text = ""
                txtemail.Text = ""
                DropMob.Text = ""
                txtbankcode.Text = ""
            Catch ex As Exception

            End Try
            view()
        Catch ex As Exception

        End Try
    End Sub

    Sub view()
        Dim sqlconn As String
        Dim web_conn As Data.SqlClient.SqlConnection
        Dim web_cmd As Data.SqlClient.SqlCommand
        Dim sqry As String
        Dim dr As Data.SqlClient.SqlDataReader
        'Dim mcmd As Data.SqlClient.SqlCommand
        Dim da As Data.SqlClient.SqlDataAdapter
        Dim ds As Data.DataSet
        sqry = ""
        sqry = "select Name,Email,Contact1,Contact2 from  Rak_illustration order by name asc"
     
        web_conn = New Data.SqlClient.SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("web_illustrateConnectionString").ConnectionString)
        web_conn.Open()
        web_cmd = New Data.SqlClient.SqlCommand(sqry, web_conn)

        da = New Data.SqlClient.SqlDataAdapter

        da.SelectCommand = web_cmd
        ds = New Data.DataSet

        web_cmd.ExecuteNonQuery()
        da.Fill(ds)
        web_conn.Close()


        GridView2.DataSourceID = ""
        GridView2.DataSource = ds
        GridView2.DataBind()



    End Sub

    Protected Sub DropMob_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        If DropMob.Text.ToString.Length = 1 Then
            DropMob.Text = DropMob.Text & "00"
        ElseIf DropMob.Text.ToString.Length = 2 Then
            DropMob.Text = DropMob.Text & "0"
        ElseIf DropMob.Text.ToString.Length = 0 Then
            DropMob.Text = DropMob.Text & "000"
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            view()
        Catch ex As Exception

        End Try
    End Sub
End Class
