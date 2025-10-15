<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.TabelasToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CRUDGenerosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CRUDPacientesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CRUDEspecialidadesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CRUDMédicosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CRUDMarcaçõesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CRUDUtilizadoresToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CRUDTiposUtilizadorToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripSeparator()
        Me.SairToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ListagensConsultasToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GénerosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PacientesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MédicosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EspecialidadesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MarcaçõesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TabelasToolStripMenuItem, Me.ListagensConsultasToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(845, 24)
        Me.MenuStrip1.TabIndex = 1
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'TabelasToolStripMenuItem
        '
        Me.TabelasToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CRUDGenerosToolStripMenuItem, Me.CRUDPacientesToolStripMenuItem, Me.CRUDEspecialidadesToolStripMenuItem, Me.CRUDMédicosToolStripMenuItem, Me.CRUDMarcaçõesToolStripMenuItem, Me.CRUDUtilizadoresToolStripMenuItem, Me.CRUDTiposUtilizadorToolStripMenuItem, Me.ToolStripMenuItem1, Me.SairToolStripMenuItem})
        Me.TabelasToolStripMenuItem.Name = "TabelasToolStripMenuItem"
        Me.TabelasToolStripMenuItem.Size = New System.Drawing.Size(57, 20)
        Me.TabelasToolStripMenuItem.Text = "&Tabelas"
        '
        'CRUDGenerosToolStripMenuItem
        '
        Me.CRUDGenerosToolStripMenuItem.Name = "CRUDGenerosToolStripMenuItem"
        Me.CRUDGenerosToolStripMenuItem.Size = New System.Drawing.Size(189, 22)
        Me.CRUDGenerosToolStripMenuItem.Text = "CRUD &Géneros"
        '
        'CRUDPacientesToolStripMenuItem
        '
        Me.CRUDPacientesToolStripMenuItem.Name = "CRUDPacientesToolStripMenuItem"
        Me.CRUDPacientesToolStripMenuItem.Size = New System.Drawing.Size(189, 22)
        Me.CRUDPacientesToolStripMenuItem.Text = "CRUD &Pacientes"
        '
        'CRUDEspecialidadesToolStripMenuItem
        '
        Me.CRUDEspecialidadesToolStripMenuItem.Name = "CRUDEspecialidadesToolStripMenuItem"
        Me.CRUDEspecialidadesToolStripMenuItem.Size = New System.Drawing.Size(189, 22)
        Me.CRUDEspecialidadesToolStripMenuItem.Text = "CRUD &Especialidades"
        '
        'CRUDMédicosToolStripMenuItem
        '
        Me.CRUDMédicosToolStripMenuItem.Name = "CRUDMédicosToolStripMenuItem"
        Me.CRUDMédicosToolStripMenuItem.Size = New System.Drawing.Size(189, 22)
        Me.CRUDMédicosToolStripMenuItem.Text = "CRUD &Médicos"
        '
        'CRUDMarcaçõesToolStripMenuItem
        '
        Me.CRUDMarcaçõesToolStripMenuItem.Name = "CRUDMarcaçõesToolStripMenuItem"
        Me.CRUDMarcaçõesToolStripMenuItem.Size = New System.Drawing.Size(189, 22)
        Me.CRUDMarcaçõesToolStripMenuItem.Text = "CRUD Ma&rcações"
        '
        'CRUDUtilizadoresToolStripMenuItem
        '
        Me.CRUDUtilizadoresToolStripMenuItem.Name = "CRUDUtilizadoresToolStripMenuItem"
        Me.CRUDUtilizadoresToolStripMenuItem.Size = New System.Drawing.Size(189, 22)
        Me.CRUDUtilizadoresToolStripMenuItem.Text = "CRUD &Utilizadores"
        '
        'CRUDTiposUtilizadorToolStripMenuItem
        '
        Me.CRUDTiposUtilizadorToolStripMenuItem.Name = "CRUDTiposUtilizadorToolStripMenuItem"
        Me.CRUDTiposUtilizadorToolStripMenuItem.Size = New System.Drawing.Size(189, 22)
        Me.CRUDTiposUtilizadorToolStripMenuItem.Text = "CRUD &Tipos Utilizador"
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(186, 6)
        '
        'SairToolStripMenuItem
        '
        Me.SairToolStripMenuItem.Name = "SairToolStripMenuItem"
        Me.SairToolStripMenuItem.Size = New System.Drawing.Size(189, 22)
        Me.SairToolStripMenuItem.Text = "&Sair"
        '
        'ListagensConsultasToolStripMenuItem
        '
        Me.ListagensConsultasToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.GénerosToolStripMenuItem, Me.PacientesToolStripMenuItem, Me.MédicosToolStripMenuItem, Me.EspecialidadesToolStripMenuItem, Me.MarcaçõesToolStripMenuItem})
        Me.ListagensConsultasToolStripMenuItem.Name = "ListagensConsultasToolStripMenuItem"
        Me.ListagensConsultasToolStripMenuItem.Size = New System.Drawing.Size(125, 20)
        Me.ListagensConsultasToolStripMenuItem.Text = "Listagens/Consultas"
        '
        'GénerosToolStripMenuItem
        '
        Me.GénerosToolStripMenuItem.Name = "GénerosToolStripMenuItem"
        Me.GénerosToolStripMenuItem.Size = New System.Drawing.Size(150, 22)
        Me.GénerosToolStripMenuItem.Text = "Géneros"
        '
        'PacientesToolStripMenuItem
        '
        Me.PacientesToolStripMenuItem.Name = "PacientesToolStripMenuItem"
        Me.PacientesToolStripMenuItem.Size = New System.Drawing.Size(150, 22)
        Me.PacientesToolStripMenuItem.Text = "Pacientes"
        '
        'MédicosToolStripMenuItem
        '
        Me.MédicosToolStripMenuItem.Name = "MédicosToolStripMenuItem"
        Me.MédicosToolStripMenuItem.Size = New System.Drawing.Size(150, 22)
        Me.MédicosToolStripMenuItem.Text = "Médicos"
        '
        'EspecialidadesToolStripMenuItem
        '
        Me.EspecialidadesToolStripMenuItem.Name = "EspecialidadesToolStripMenuItem"
        Me.EspecialidadesToolStripMenuItem.Size = New System.Drawing.Size(150, 22)
        Me.EspecialidadesToolStripMenuItem.Text = "Especialidades"
        '
        'MarcaçõesToolStripMenuItem
        '
        Me.MarcaçõesToolStripMenuItem.Name = "MarcaçõesToolStripMenuItem"
        Me.MarcaçõesToolStripMenuItem.Size = New System.Drawing.Size(150, 22)
        Me.MarcaçõesToolStripMenuItem.Text = "Marcações"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(845, 491)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.Text = "Clinica médica"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents TabelasToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CRUDGenerosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CRUDPacientesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CRUDEspecialidadesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CRUDMédicosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CRUDMarcaçõesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CRUDUtilizadoresToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CRUDTiposUtilizadorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem1 As ToolStripSeparator
    Friend WithEvents SairToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ListagensConsultasToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GénerosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PacientesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MédicosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EspecialidadesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MarcaçõesToolStripMenuItem As ToolStripMenuItem
End Class
