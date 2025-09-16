Public Class Form1

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        lblMessage.Text = ""

        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()


        If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
            lblMessage.ForeColor = Color.Red
            lblMessage.Text = "Username and Password cannot be empty."
            Return
        End If


        If username = "Wilmer" AndAlso password = "password123" Then
            lblMessage.ForeColor = Color.Green
            lblMessage.Text = "Login successful!"
        Else
            lblMessage.ForeColor = Color.Red
            lblMessage.Text = "Invalid username or password."
        End If

    End Sub
End Class
