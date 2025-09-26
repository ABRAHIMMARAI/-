Public Class Form1
    Dim x, y, w, k As String
    Dim i As Integer

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Randomize()
        Me.BackColor = System.Drawing.ColorTranslator.FromOle(RGB(Rnd() *
            255, Rnd() * 255, Rnd() * 255))
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        w = Chr(13) + Chr(10)
        TextBox1.Text = "الحمدلله" + w + "رب العالمين"
        Label1.Text = "الحمدلله" + w + " رب العالمين"
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        x = "؟ هل تريد الخروج"
        y = "تحذير"
        k = MsgBox(x, MsgBoxStyle.YesNo + MsgBoxStyle.Critical +
                    MsgBoxStyle.MsgBoxRight, y)
        If k = 6 Then End
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        i = InputBox("0,15 ادخل عدد بين", "صندوق الادخال")
        If i >= 0 And i <= 15 Then
            Me.BackColor = System.Drawing.ColorTranslator.FromOle(QBColor(Val(i)))
        Else
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        w = Chr(13) + Chr(10)
        x = "جامعة اللمك سعود" + w
        x = x + "مركز التدريب وخدمة المجتمع" + w
        x = x + "دبلوم الحاسب الالي" + w
        x = x + "اعداد الاستاذ ابراهيم" + w
        x = x + "للعام الدراسي 1442هجري " + w
        y = "حول المشروع"
        MsgBox(x, MsgBoxStyle.Information + MsgBoxStyle.MsgBoxRight, y)
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged

    End Sub
End Class
