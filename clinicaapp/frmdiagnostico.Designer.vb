<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmdiagnostico
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.dgvdiagnostico = New System.Windows.Forms.DataGridView()
        Me.lbllista = New System.Windows.Forms.Label()
        CType(Me.dgvdiagnostico, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvdiagnostico
        '
        Me.dgvdiagnostico.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvdiagnostico.Location = New System.Drawing.Point(12, 228)
        Me.dgvdiagnostico.Name = "dgvdiagnostico"
        Me.dgvdiagnostico.Size = New System.Drawing.Size(643, 228)
        Me.dgvdiagnostico.TabIndex = 0
        '
        'lbllista
        '
        Me.lbllista.AutoSize = True
        Me.lbllista.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbllista.Location = New System.Drawing.Point(208, 101)
        Me.lbllista.Name = "lbllista"
        Me.lbllista.Size = New System.Drawing.Size(251, 75)
        Me.lbllista.TabIndex = 1
        Me.lbllista.Text = "LISTA DE PERSONAS " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "          Y SUS " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "   TRATAMIENTOS"
        '
        'frmdiagnostico
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(667, 492)
        Me.Controls.Add(Me.lbllista)
        Me.Controls.Add(Me.dgvdiagnostico)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmdiagnostico"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "frmdiagnostico"
        CType(Me.dgvdiagnostico, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvdiagnostico As DataGridView
    Friend WithEvents lbllista As Label
End Class
