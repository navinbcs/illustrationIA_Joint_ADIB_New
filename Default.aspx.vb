Imports System
Imports System.IO
Imports System.Data
Imports System.data.SqlClient
Imports System.Security.Cryptography
Imports System.Management
Imports System.Net
Imports System.Drawing
Imports System.Drawing.Text
Imports com.vectramind.synapse

Partial Class _Default
    Inherits System.Web.UI.Page
    Dim password As String
    Dim proxy As com.vectramind.synapse.SynapseWs
    Dim str_msg As String
    Dim AutoId As Integer
    Dim mobNo As String
    Dim mobile_no As String
	Dim fromEmail As String = ConfigurationManager.AppSettings("FROM_EMAIL")

    Private connectionString As String = ConfigurationManager.ConnectionStrings("web_illustrateConnectionString").ConnectionString
	
    Public Shared Function CreateRandomString(ByVal lenght As Integer) As String

        Dim guidResult As String = System.Guid.NewGuid().ToString()
        guidResult = guidResult.Replace("-", String.Empty)
        Return guidResult.Substring(0, lenght)

    End Function
    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        Try
            Dim a(10), b(10)
            Label6.Visible = False

          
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

            If Trim(txtbankcode.Text) = "" Then
                Label6.Visible = True
                Label6.Text = "Bank Code can not be blank."
                Exit Sub
            End If


            If Trim(txtcode.Text) <> Session("Msg") Then
                txtcode.Text = ""
                Label6.Visible = True
                Label6.Text = "Please enter the captcha Text as shown in the screen."
                Exit Sub
            Else
                txtcode.Text = ""
            End If


            Dim sqlconn As String
            Dim web_conn As SqlConnection
            Dim web_cmd As SqlCommand
            Dim sqry As String
            Dim dr As SqlDataReader
            Dim domain_status As Integer

            Dim mcount As Integer
            Dim bank_name, bank_domain As String
            Dim cnt As Integer
            Dim param As SqlParameter


            web_conn = New SqlConnection(connectionString)

            '*******************************************************************************************
            Dim Org_bankDmain As String
            Try
                Dim J As Integer
                a = txtemail.Text.Split("@")
                For J = LBound(a) To UBound(a)

                    Org_bankDmain = a(1)

                Next
            Catch ex As Exception

            End Try

            Try
                web_conn.Open()
                web_cmd = New SqlCommand("Select count(*) from Bank_Master where Security_Code='" & Replace(Trim(HttpUtility.HtmlEncode(txtbankcode.Text)), "'", "''") & "' and status=1", web_conn)

                dr = web_cmd.ExecuteReader
                Try


                    dr.Read()
                    cnt = dr(0)

                Catch ex As Exception

                End Try
                dr.Close()
                web_cmd.Cancel()
                web_conn.Close()



            Catch ex As Exception
                web_conn.Close()
            End Try

            If cnt < 1 Then
                Label6.Text = "Please enter valid Bank Code."
                Label6.Visible = True
                Exit Sub
            End If
            Try
                web_conn.Open()
                web_cmd = New SqlCommand("Select count(*) from Bank_Master where status=1 and bank_Domain='" & Org_bankDmain & "' ", web_conn)

                dr = web_cmd.ExecuteReader
                Try


                    dr.Read()
                    cnt = dr(0)

                Catch ex As Exception

                End Try
                dr.Close()
                web_cmd.Cancel()
                web_conn.Close()
            Catch ex As Exception
                web_conn.Close()

            End Try


            If cnt < 1 Then
                Label6.Text = "Please enter valid Email Address."
                Label6.Visible = True
                Exit Sub
            End If


            ''**************************************************************************************************

            web_conn.Open()
            web_cmd = New SqlCommand("Select UserName,Bank_Domain,Status from Bank_Master where status=1 and bank_Domain='" & Org_bankDmain & "'  and Security_Code='" & Replace(Trim(HttpUtility.HtmlEncode(txtbankcode.Text)), "'", "''") & "' ", web_conn)
            param = web_cmd.Parameters.Add("@SecCode", SqlDbType.VarChar, 20)
            param.Value = Replace(Trim(HttpUtility.HtmlEncode(txtbankcode.Text)), "'", "''")


            dr = web_cmd.ExecuteReader
            Try


                dr.Read()
                bank_name = dr(0)
                bank_domain = dr(1)
                domain_status = dr(2)

            Catch ex As Exception

            End Try
            dr.Close()
            web_cmd.Cancel()
            web_conn.Close()


            'If cnt > 1 Then
            '    web_conn.Open()
            '    web_cmd = New SqlCommand("Select Bank_Domain from Bank_Master where Security_Code= @SecCode order by  Bank_Domain  desc", web_conn)
            '    param = web_cmd.Parameters.Add("@SecCode", SqlDbType.VarChar, 20)
            '    param.Value = Replace(Trim(HttpUtility.HtmlEncode(txtbankcode.Text)), "'", "''")


            '    dr = web_cmd.ExecuteReader
            '    Try


            '        dr.Read()
            '        bank_domain2 = dr(0)


            '    Catch ex As Exception

            '    End Try
            '    dr.Close()
            '    web_cmd.Cancel()
            '    web_conn.Close()

            'End If


            'If bank_domain <> "" And domain_status = 1 Then


            '    Dim J As Integer
            '    a = txtemail.Text.Split("@")
            '    For J = LBound(a) To UBound(a)
            '        If a(1) = bank_domain Then

            '        ElseIf a(1) = bank_domain2 Then


            '        Else
            '            Label6.Text = "Please enter valid Email Address."
            '            Label6.Visible = True
            '            Exit Sub
            '        End If
            '    Next
            'End If




            Dim count As Integer

            Try
                web_conn.Open()
                sqry = "Select count(*) from tbl_Illust_auth where Email='" & Replace(Trim(HttpUtility.HtmlEncode(txtemail.Text)), "'", "''") & "' "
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

                Try
                    web_conn.Open()
                    sqry = "Select count(*) from aspnet_Membership where Email='" & Replace(Trim(HttpUtility.HtmlEncode(txtemail.Text)), "'", "''") & "' "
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

            End If


            mobile_no = Replace(Trim(HttpUtility.HtmlEncode(DropMob.Text)), "'", "''") & Replace(Trim(HttpUtility.HtmlEncode(txtMobile.Text)), "'", "''")

            Dim strClientIP As String
            Try

                strClientIP = Request.UserHostAddress()
            Catch ex As Exception

            End Try
            If bank_name <> "" Then

                If count = 0 Then

                    Try

                        Try
                            If Trim(txtbankcode.Text).ToString.ToUpper = "RAK#200#" Then
                                web_conn.Open()
                                sqry = ""
                                sqry = "select count(*) from Rak_illustration where Email='" & Trim(txtemail.Text) & "' and ( contact1='" & mobile_no & "' or  contact2='" & mobile_no & "')"
                                web_cmd = New SqlCommand(sqry, web_conn)
                                dr = web_cmd.ExecuteReader
                                Try


                                    dr.Read()
                                    count = dr(0)

                                Catch ex As Exception

                                End Try
                                dr.Close()
                                web_conn.Close()


                                If count = 0 Then
                                    Label6.Text = "The Email and Mobile No do not match with our record"
                                    Label6.Visible = True
                                    Exit Sub
                                End If
                            End If


                        Catch ex As Exception

                        End Try

                        web_conn.Open()
                        If Trim(txtbankcode.Text).ToString.ToUpper = "RAK#200#" Then
                            sqry = ""
                            sqry = "Insert into tbl_Illust_auth (tblauth_bank_name,email,phone,bank,Uname,act_date,snno,tblauth_auto_gen_code) values ('" & bank_name & "', " & _
                                    " '" & Replace(Trim(HttpUtility.HtmlEncode(txtemail.Text)), "'", "''") & "','" & mobile_no & "','" & Replace(Trim(HttpUtility.HtmlEncode(txtbankcode.Text)), "'", "''") & "','" & Replace(Trim((txtname.Text)), "'", "''") & "','" & Now.Date & "','" & strClientIP & "','1')"

                        Else
                            sqry = ""
                            sqry = "Insert into tbl_Illust_auth (tblauth_bank_name,email,phone,bank,Uname,act_date,snno) values ('" & bank_name & "', " & _
                                    " '" & Replace(Trim(HttpUtility.HtmlEncode(txtemail.Text)), "'", "''") & "','" & mobile_no & "','" & Replace(Trim(HttpUtility.HtmlEncode(txtbankcode.Text)), "'", "''") & "','" & Replace(Trim((txtname.Text)), "'", "''") & "','" & DateTime.Today.ToString("MM/dd/yyyy") & "','" & strClientIP & "')"

                        End If



                        web_cmd = New SqlCommand(sqry, web_conn)
                        web_cmd.ExecuteNonQuery()
                        web_cmd.Cancel()
                        web_conn.Close()



                    Catch ex As Exception
                        Exit Sub

                    End Try

                Else
                    Label6.Text = "The user has already registerd."
                    Label6.Visible = True
                    Exit Sub

                End If

            Else

                Label6.Text = "The Bank Code is Invalid . "
                Label6.Visible = True
                Exit Sub

            End If

            password = Guid.NewGuid().ToString().Substring(0, 8)

            Try
                Dim newUser As MembershipUser = Membership.CreateUser(HttpUtility.HtmlEncode(txtemail.Text), password, HttpUtility.HtmlEncode(txtemail.Text))

                sendSMS(Trim(txtemail.Text), password)
                SendEmails(bank_name)
                lblusername.Text = Trim(txtemail.Text)
                txtemail.Text = ""
                txtMobile.Text = ""
                DropMob.Text = ""

                txtname.Text = ""
                txtbankcode.Text = ""

                If bank_name.ToLower = "rak" Then
                    lblrak.Visible = True
                    Label3.Visible = False
                    lblactivate.Visible = False
                    lblusername.Visible = True
                Else
                    lblactivate.Visible = True
                    Label3.Visible = False
                    lblrak.Visible = False
                    lblusername.Visible = False
                End If

            Catch e1 As MembershipCreateUserException


                Label6.Text = GetErrorMessage(e1.StatusCode)
                Label6.Visible = True
                Exit Sub

            End Try
        Catch ex As Exception
            Label6.Text = Err.Description
            Label6.Visible = True
        End Try



    End Sub
    Public Function GetErrorMessage(ByVal status As MembershipCreateStatus) As String

        Select Case status
            Case MembershipCreateStatus.DuplicateUserName
                Return "E-mail address already exists."

            Case MembershipCreateStatus.DuplicateEmail
                Return "A username for that e-mail address already exists. Please enter a different e-mail address."

            Case MembershipCreateStatus.InvalidPassword
                Return "The password provided is invalid. Please enter a valid password value."

            Case MembershipCreateStatus.InvalidEmail
                Return "The e-mail address provided is invalid. Please check the value and try again."

            Case MembershipCreateStatus.InvalidAnswer
                Return "The password retrieval answer provided is invalid. Please check the value and try again."

            Case MembershipCreateStatus.InvalidQuestion
                Return "The password retrieval question provided is invalid. Please check the value and try again."

            Case MembershipCreateStatus.ProviderError
                Return "The authentication provider Returned an error. Please verify your entry and try again. If the problem persists, please contact your system administrator."

            Case MembershipCreateStatus.UserRejected
                Return "The user creation request has been canceled. Please verify your entry and try again. If the problem persists, please contact your system administrator."

            Case Else
                Return "An unknown error occurred. Please verify your entry and try again. If the problem persists, please contact your system administrator."
        End Select
    End Function


    Private Shared Function Decrypt(ByVal strText As String, ByVal sDecrKey As String) As String
        Dim IV() As Byte = {&H12, &H34, &H56, &H78, &H90, &HAB, &HCD, &HEF}
        Dim inputByteArray(strText.Length) As Byte
        Try
            Dim byKey() As Byte = System.Text.Encoding.UTF8.GetBytes(Microsoft.VisualBasic.Left(sDecrKey, 8))
            Dim des As New DESCryptoServiceProvider
            inputByteArray = Convert.FromBase64String(strText)
            Dim ms As New MemoryStream
            Dim cs As New CryptoStream(ms, des.CreateDecryptor(byKey, IV), CryptoStreamMode.Write)
            cs.Write(inputByteArray, 0, inputByteArray.Length)
            cs.FlushFinalBlock()
            Dim encoding As System.Text.Encoding = System.Text.Encoding.UTF8
            Return encoding.GetString(ms.ToArray())
        Catch ex As Exception
            Return "Incorrect Auto Generated Code"
        End Try
    End Function




    Sub SendEmails(ByVal bank_name1 As String)
        Dim Email_Subject As String
        Dim Email_Body As String
        Dim EmailMessage As New Mail.MailMessage
        Try
            Dim DecodePWDbase64 As Byte() = Convert.FromBase64String(ConfigurationManager.AppSettings("SMTP_PASS"))

            Dim fromEmail As String = ConfigurationManager.AppSettings("FROM_EMAIL")
            Dim bccEmail As String = ConfigurationManager.AppSettings("EMAIL_BCC")
            Dim smtpHost As String = ConfigurationManager.AppSettings("SMTP_HOST")
            Dim smtpUser As String = ConfigurationManager.AppSettings("SMTP_USER")
            Dim smtpPass As String = Encoding.UTF8.GetString(DecodePWDbase64) 'ConfigurationManager.AppSettings("SMTP_PASS")
            Dim smtpPort As Integer = Integer.Parse(ConfigurationManager.AppSettings("SMTP_PORT"))
            Dim smtpCredentials As Boolean = Boolean.Parse(ConfigurationManager.AppSettings("SMTP_Credentials"))
            Dim smtpSSL As Boolean = Boolean.Parse(ConfigurationManager.AppSettings("SMTP_SSL"))
            Dim mailSendFlag As String = ConfigurationManager.AppSettings("MAIL_SEND_FLAG")
            Dim domainLink As String = ConfigurationManager.AppSettings("DOMAIN_LINK")

            If Trim(txtbankcode.Text).ToString.ToUpper = "RAK#200#" Then
                EmailMessage = New Mail.MailMessage(fromEmail, fromEmail)
            Else
                EmailMessage = New Mail.MailMessage(fromEmail, txtemail.Text)
            End If
           
            Email_Subject = "Web Illustration user registration process" & "  " & Trim(txtname.Text) & ""
            Email_Body = "Dear &nbsp;" & Trim(txtname.Text) & ",<br/><br/><br/>" &
          " Thank you for registering for use of the SALAMA Illustration Software. We have noted the following details as part of your registration." &
 " <br/><br/> &nbsp; &nbsp;Name: &nbsp;" & txtname.Text & "" &
  "<br /> &nbsp; &nbsp;Email ID: &nbsp;" & txtemail.Text & " " &
  "<br /> &nbsp; &nbsp;Distributor:&nbsp;" & bank_name1 & "" &
   "<br />&nbsp; &nbsp;Phone No: &nbsp; " & mobile_no & " " &
"<br /><br />Your Log in credentials are:<br /> " &
"<br /> &nbsp; &nbsp;User Name: &nbsp;" & txtemail.Text & " " &
  "<br /> &nbsp; &nbsp;Password:&nbsp;<b> " & password & "" &
  "</b> <br /><br />To access the SALAMA Illustration;<br /> " &
  "<br /> &nbsp; &nbsp;Go to:  " & domainLink &
  "<br /> &nbsp; &nbsp;Enter the User Name and Password as provided above to log in." &
 "<br /><br />Notes:<br /> " &
"<br /> &nbsp; &nbsp;<b>Change Password:</b>	You can change your password once you log in using the (Change Password) option. " &
"<br /><br /> &nbsp; &nbsp;<b>Forgot Password:</b>	If you forget your password at any point after registration, select the (Forgot Password) option from SALAMA Illustration Link noted above. " &
 "<br /><br />Email Contact:<br /> " &
   "<br /> &nbsp; &nbsp;For any queries, please email " & fromEmail &
" <br /><br /><br />" &
           " Regards <br />" &
            "SALAMA"

			With EmailMessage
                .Subject = Email_Subject
                .Body = Email_Body
                .IsBodyHtml = True
            End With

            If Not String.IsNullOrEmpty(bccEmail) Then
                EmailMessage.Bcc.Add(bccEmail)
            End If

            Dim smtp As New Net.Mail.SmtpClient
            smtp.Host = smtpHost
            smtp.EnableSsl = smtpSSL
            smtp.Port = smtpPort
            smtp.UseDefaultCredentials = smtpCredentials 'False
            smtp.Credentials = New System.Net.NetworkCredential(smtpUser, smtpPass)
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12

            If mailSendFlag.ToUpper() = "Y" Then
                smtp.Send(EmailMessage)
            End If


        Catch generalEx As Exception

            Label2.Text = "An error occurred: " & generalEx.Message

        End Try


    End Sub


    Sub sendSMS(ByVal email As String, ByVal password As String)

        Dim a(10), b(10)

        Dim J As Integer
        a = Trim(txtemail.Text).Split("@")
        For J = LBound(a) To UBound(a)
            If (a(1).ToString.ToLower = "rakbank.ae") Or (a(1).ToString.ToLower = "mashreq.com") Then

                Exit For
            End If
        Next J

        If (a(1).ToString.ToLower = "rakbank.ae") Or (a(1).ToString.ToLower = "mashreq.com") Then
        Else
            Exit Sub
        End If
        Dim sqlconn As String
        Dim web_conn As SqlConnection
        Dim web_cmd As SqlCommand
        Dim sqry As String
        Dim dr As SqlDataReader
        Dim domain_status As Integer
        Dim Phone As String
       
        web_conn = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("web_illustrateConnectionString").ConnectionString)

        Try

            web_conn.Open()



            sqry = ""
            sqry = "select phone from tbl_illust_auth where Email='" & Trim(email) & "'"
            web_cmd = New SqlCommand(sqry, web_conn)
            dr = web_cmd.ExecuteReader
            dr.Read()
            Phone = dr(0).ToString
            dr.Close()
            web_cmd.Cancel()

        Catch ex As Exception


        End Try

        proxy = New com.vectramind.synapse.SynapseWs


        Try
            If Phone.ToString.Length = 10 Then
                mobNo = ""
                mobNo = "971" & Val(Phone)
            ElseIf Phone.ToString.Length = 9 Then
                mobNo = ""
                mobNo = "971" & Phone
            End If

        Catch ex As Exception

        End Try
        Try
            str_msg = "Your SALAMA Illustration One Time Password is  " & password & ".Please use it to activate your illustration ID till Midnight today."
        Catch ex As Exception

        End Try


        Try
            AutoId = proxy.SubmitMessage("salama1", "1salama3816", str_msg, "0", "SALAMA", mobNo, "1")

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Label6.Visible = False
        Dim agcode As String
        agcode = Request.QueryString("acode")

        If IsPostBack = False Then
            Image7.ImageUrl = "~/test.aspx"
        End If
        'If Not IsPostBack Then
        '    Try
        '        Dim bmp As New Bitmap(Server.MapPath("~\images\salama.jpg"))
        '        Dim memStream As New IO.MemoryStream()
        '        Dim bitmap As Bitmap
        '        Dim g As Graphics

        '        Dim width As Integer = bmp.Width

        '        Dim height As Integer = bmp.Height

        '        Dim familyName As String = "Arial"
        '        Dim text As String

        '        ' text = Request.Cookies("Captcha")("value")
        '        text = CreateRandomString(5)
        '        bitmap = New Bitmap(bmp, New Size(width, height))

        '        g = Graphics.FromImage(bitmap)

        '        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias


        '        Dim xCopyright = width - 150

        '        Dim yCopyright = height - 50



        '        Dim rect As Rectangle
        '        Dim font As Font
        '        Dim newfontsize As Integer = 45



        '        font = New Font(familyName, newfontsize, FontStyle.Italic)

        '        rect = New Rectangle(xCopyright, yCopyright, 0, 0)

        '        Dim format As New StringFormat
        '        format.Alignment = StringAlignment.Near
        '        format.LineAlignment = StringAlignment.Near
        '        Dim path As New Drawing2D.GraphicsPath
        '        path.AddString(text, font.FontFamily, font.Style, font.Size, rect, format)

        '        Dim hatchBrush As New Drawing2D.HatchBrush(Drawing2D.HatchStyle.LargeConfetti.GetHashCode, Color.FromName("White"), Color.FromName("Black"))

        '        g.FillPath(hatchBrush, path)
        '        HttpContext.Current.Response.Clear()

        '        HttpContext.Current.Response.ContentType = "image/jpeg"
        '        bitmap.Save(memStream, System.Drawing.Imaging.ImageFormat.Jpeg)



        '        bmp.Dispose()

        '        font.Dispose()

        '        hatchBrush.Dispose()

        '        g.Dispose()



        '        memStream.WriteTo(HttpContext.Current.Response.OutputStream)

        '        bitmap.Dispose()


        '    Catch ex As Exception

        '    End Try
        'End If

    End Sub

    Private Shared Function Encrypt(ByVal strText As String, ByVal strEncrKey As String) As String
        Dim IV() As Byte = {&H12, &H34, &H56, &H78, &H90, &HAB, &HCD, &HEF}
        Try
            Dim bykey() As Byte = System.Text.Encoding.UTF8.GetBytes(Microsoft.VisualBasic.Left(strEncrKey, 8))
            Dim InputByteArray() As Byte = System.Text.Encoding.UTF8.GetBytes(strText)
            Dim des As New DESCryptoServiceProvider
            Dim ms As New MemoryStream
            Dim cs As New CryptoStream(ms, des.CreateEncryptor(bykey, IV), CryptoStreamMode.Write)
            cs.Write(InputByteArray, 0, InputByteArray.Length)
            cs.FlushFinalBlock()
            Return Convert.ToBase64String(ms.ToArray())
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

   
    Protected Sub DropMob_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        If DropMob.Text.ToString.Length = 1 Then
            DropMob.Text = DropMob.Text & "00"
        ElseIf DropMob.Text.ToString.Length = 2 Then
            DropMob.Text = DropMob.Text & "0"
        ElseIf DropMob.Text.ToString.Length = 0 Then
            DropMob.Text = DropMob.Text & "000"
        End If
    End Sub

    Protected Sub txtMobile_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub
End Class
