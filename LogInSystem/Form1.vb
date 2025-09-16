Public Class Form1
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        Try
            Dim username As String = txtUser.Text
            Dim password As String = txtPass.Text

            If username = "" Then
                lblResult.Text = "Username cannot be empty."
            ElseIf password = "" Then
                lblResult.Text = "Password cannot be empty."
            Else
                lblResult.Text = "Login successful. Welcome, " & username & "!"
            End If

        Catch ex As Exception
            lblResult.Text = "An error occurred: " & ex.Message
        Finally
            MessageBox.Show("Login process finished.")
        End Try
    End Sub
End Class

