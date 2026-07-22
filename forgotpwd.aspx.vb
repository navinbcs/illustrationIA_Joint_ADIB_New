Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Data
Imports System.Net.Mail
Imports System
Imports System.IO
Imports System.Security.Cryptography
Imports System.Net
Imports System.Web.Security
Imports System.Management
Imports System.Drawing
Imports System.Drawing.Text
Imports com.vectramind.synapse
Imports System.Data.OleDb


Partial Class forgotpwd
    Inherits System.Web.UI.Page
    Dim proxy As com.vectramind.synapse.SynapseWs
    Dim str_msg As String
    Dim AutoId As Integer
    Dim mobNo As String
    Dim bool As Boolean
    Dim fromEmail As String = ConfigurationManager.AppSettings("FROM_EMAIL")

    Private connectionString As String = ConfigurationManager.ConnectionStrings("web_illustrateConnectionString").ConnectionString

    Protected Sub btnPass_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPass.Click
        Dim oldpswd As String
        Dim newpwd As String
        lblMessage.Text = ""
        Dim sqlconn As String
        Dim web_conn As Data.SqlClient.SqlConnection
        Dim web_cmd As Data.SqlClient.SqlCommand
        Dim sqry As String
        Dim dr As Data.SqlClient.SqlDataReader
        Dim dst As New DataSet

        sqry = " Select IsLockedOut,IsApproved from aspnet_Membership where Email='" + HttpUtility.HtmlEncode(txtEmail.Text) + "'"

        web_conn = New SqlConnection(connectionString)
        web_conn.Open()
        web_cmd = New SqlCommand(sqry, web_conn)
        dr = web_cmd.ExecuteReader()

        If (dr.HasRows) Then
            Do While dr.Read()

                If dr.GetBoolean(0) = True Then
                    lblMessage.Text = "The User is Locked . Please contact " & fromEmail
                    Exit Sub
                End If

                If (dr.GetBoolean(1) = False) Then
                    lblMessage.Text = "The User is Deactivated . Please contact " & fromEmail
                    Exit Sub
                End If

            Loop


        End If
        web_cmd.Cancel()
        web_conn.Close()



        Try
            Dim u As MembershipUser = Membership.GetUser(HttpUtility.HtmlEncode(txtEmail.Text))
            u.UnlockUser()
            oldpswd = u.ResetPassword
            newpwd = Guid.NewGuid().ToString().Substring(0, 8)
            u.ChangePassword(oldpswd, newpwd)

            Try

                web_conn = New Data.SqlClient.SqlConnection(connectionString)
                web_conn.Open()
                web_cmd = New Data.SqlClient.SqlCommand("update tbl_Illust_auth set tblauth_auto_gen_code='1' where Email='" & HttpUtility.HtmlEncode(txtEmail.Text) & "'", web_conn)
                web_cmd.ExecuteNonQuery()
                web_cmd.Cancel()
                web_conn.Close()

            Catch ex As Exception

            End Try

            sendSMS(HttpUtility.HtmlEncode(txtEmail.Text), newpwd)


            SendEmails(HttpUtility.HtmlEncode(txtEmail.Text), newpwd)


            lblMessage.Text = "Please check your Email Inbox/Mobile"
            txtEmail.Text = ""
        Catch ex As Exception
            lblMessage.Text = "Please check your Email Inbox/Mobile"
            txtEmail.Text = ""
        End Try


    End Sub




    Sub SendEmails(ByVal email As String, ByVal password As String)
        Dim Email_Subject As String
        Dim Email_Body As String

        Dim a(10), b(10)

        Dim sqlconn As String
        Dim web_conn As SqlConnection
        Dim web_cmd As SqlCommand
        Dim sqry As String
        Dim dr As SqlDataReader
        Dim domain_status As Integer
        Dim sec_code As String

        web_conn = New SqlConnection(connectionString)

        Dim J As Integer
        a = txtEmail.Text.Trim.Split("@")
        For J = LBound(a) To UBound(a)
            If a(1).ToString.ToLower = "rakbank.ae" Then
                Exit For
            End If
        Next J

        If a(1) = "rakbank.ae" Then
            ' password = "************"
        End If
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


            Dim EmailMessage As New Mail.MailMessage(fromEmail, txtEmail.Text)
            ' EmailMessage.Headers.Add("Disposition-Notification-To", "tom.jose@salamalife.ae")
            Email_Subject = "SALAMA Illustration - Password Reset"

            If a(1) = "rakbank.ae" Then
                Email_Body = "<span style='font-size: 11pt; color: #1f497d; font-family: 'Calibri','sans-serif';'>Dear User,<br/><br/><br/>" &
           " We have received a request to reset your password for the SALAMA Illustration.Your SALAMA Illustration password has been reset.Password is sent via SMS to your registered mobile phone. <br/> " &
           "  <br/>" &
            "Your Username  is   <b> " & txtEmail.Text & " </b><br/><br/>" &
            " Your new password is   <b> " & password & " </b><br/><br/>" &
           " Once you log in you can change this password using the Change Password option <br/> " &
   "<br />  For any queries, please email " & fromEmail &
" <br /><br /><br />" &
          " Regards <br />" &
           "SALAMA</span>"
            Else
                Email_Body = "<span style='font-size: 11pt; color: #1f497d; font-family: 'Calibri','sans-serif';'>Dear User,<br/><br/><br/>" &
                           " We have received a request to reset your password for the SALAMA Illustration. <br/> " &
                           "  <br/>" &
                            "Your Username  is   <b> " & txtEmail.Text & " </b><br/><br/>" &
                           " Your new password is   <b> " & password & " </b><br/><br/>" &
                           " Once you log in you can change this password using the Change Password option <br/> " &
                   "<br />  For any queries, please email " & fromEmail &
               " <br /><br /><br />" &
                          " Regards <br />" &
                           "SALAMA</span>"
            End If


            If a(1) = "rakbank.ae" Then

                'Try
                '    Try

                '        web_conn.Open()



                '        sqry = ""
                '        sqry = "select tblauth_auto_gen_code from tbl_illust_auth where Email='" & Trim(txtEmail.Text) & "'"
                '        web_cmd = New SqlCommand(sqry, web_conn)
                '        dr = web_cmd.ExecuteReader
                '        dr.Read()
                '        sec_code = dr(0).ToString
                '        dr.Close()
                '        web_cmd.Cancel()

                '    Catch ex As Exception


                '    End Try
                'Catch ex As Exception

                'End Try
                'If Trim(sec_code) = "Contact Centre" Then

                '    EmailMessage.CC.Add("takaful@rakbank.ae")

                'ElseIf Trim(sec_code) = "Direct Sales" Then

                '    EmailMessage.CC.Add("bancasales@rakbank.ae")
                '    EmailMessage.CC.Add("Prashanth@rakbank.ae")

                'ElseIf Trim(sec_code) = "Support Teams" Then

                '    EmailMessage.CC.Add("Jewelyn.Roy@rakbank.ae")
                '    EmailMessage.CC.Add("shankar.negi@rakbank.ae")

                'End If
            End If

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

            'illustration@salamalife.ae", "SALFTlifeUSR!"

            If mailSendFlag.ToUpper() = "Y" Then
                smtp.Send(EmailMessage)
            End If


        Catch generalEx As Exception

            lblMessage.Text = "An error occurred: " & generalEx.Message

        End Try



    End Sub

    Sub sendSMS(ByVal email As String, ByVal password As String)

        Dim a(10), b(10)

        Dim J As Integer
        a = Trim(txtEmail.Text).Split("@")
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

        web_conn = New SqlConnection(connectionString)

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

End Class

