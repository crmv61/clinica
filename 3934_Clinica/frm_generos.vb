Imports System.Data
Imports System.Data.SqlClient
Public Class frm_generos
    Dim cn As New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" &
    System.AppDomain.CurrentDomain.BaseDirectory & "bdossos.mdf;Integrated Security=True;Connect Timeout=30")
    Dim adapt As New SqlDataAdapter
    Dim cmd As New SqlCommand
    Private Sub frm_generos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cn.Open()
        Mostra_Dados()
    End Sub
    Sub Mostra_Dados()
        Dim dt As DataTable = New DataTable()
        adapt = New SqlDataAdapter("select * from generos", cn)
        adapt.Fill(dt)
        DataGridView1.DataSource = dt
    End Sub

    Private Sub btn_atualizar_Click(sender As Object, e As EventArgs) Handles btn_atualizar.Click
        If (txt_genero.Text.Length > 0) Then
            cmd = New SqlCommand("update generos set genero=@gen where id_genero=@id", cn)
            cmd.Parameters.AddWithValue("@id", txt_id.Text)
            cmd.Parameters.AddWithValue("@gen", txt_genero.Text)
            cmd.ExecuteNonQuery()
            MsgBox("Género atualizado", MsgBoxStyle.Information, "CRUD Géneros")
            Mostra_Dados()
            Limpa_Campos()
        End If
    End Sub
    Sub Limpa_Campos()
        txt_id.Clear()
        txt_genero.Clear()
    End Sub

    Private Sub btn_sair_Click(sender As Object, e As EventArgs) Handles btn_sair.Click
        cn.Close()
        Me.Close()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub DataGridView1_RowHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridView1.RowHeaderMouseClick
        Dim linha As DataGridViewRow
        linha = DataGridView1.Rows(e.RowIndex)
        txt_id.Text = linha.Cells(0).Value.ToString
        txt_genero.Text = linha.Cells(1).Value.ToString
    End Sub

    Private Sub btn_inserir_Click(sender As Object, e As EventArgs) Handles btn_inserir.Click
        If btn_inserir.Text = "Novo" Then
            Limpa_Campos()
            btn_inserir.Text = "Inserir"
        Else
            If txt_genero.Text.Length > 0 Then
                cmd = New SqlCommand("insert into generos(genero) values(@gen)", cn)
                cmd.Parameters.AddWithValue("@gen", txt_genero.Text)
                cmd.ExecuteNonQuery()
                MsgBox("Género registado", MsgBoxStyle.Information, "CRUD Géneros")
                Mostra_Dados()
                Limpa_Campos()
                btn_inserir.Text = "Novo"
            Else
                MsgBox("Erro ao registar o género", MsgBoxStyle.Critical, "CRUD Géneros")
            End If
        End If
    End Sub

    Private Sub btn_eliminar_Click(sender As Object, e As EventArgs) Handles btn_eliminar.Click
        If txt_id.Text <> "" Then
            cmd = New SqlCommand("delete from generos where id_genero=@id", cn)
            cmd.Parameters.AddWithValue("@id", txt_id.Text)
            cmd.ExecuteNonQuery()
            MsgBox("Género eliminado", MsgBoxStyle.Information, "CRUD Géneros")
            Mostra_Dados()
            Limpa_Campos()
        Else
            MsgBox("Erro ao eliminar o género", MsgBoxStyle.Critical, "CRUD Géneros")
        End If
    End Sub
End Class