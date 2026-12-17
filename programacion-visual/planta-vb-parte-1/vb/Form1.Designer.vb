<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    'No se puede modificar con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.GB_panel = New System.Windows.Forms.GroupBox()
        Me.Lbl_tituloTemp = New System.Windows.Forms.Label()
        Me.Lbl_tempMin = New System.Windows.Forms.Label()
        Me.Lbl_tempMax = New System.Windows.Forms.Label()
        Me.VSB_tempMin = New System.Windows.Forms.VScrollBar()
        Me.VSB_tempMax = New System.Windows.Forms.VScrollBar()
        Me.TB_tempMin = New System.Windows.Forms.TextBox()
        Me.TB_tempMax = New System.Windows.Forms.TextBox()
        Me.Lbl_tituloHum = New System.Windows.Forms.Label()
        Me.Lbl_humMin = New System.Windows.Forms.Label()
        Me.Lbl_humMax = New System.Windows.Forms.Label()
        Me.VSB_humMin = New System.Windows.Forms.VScrollBar()
        Me.VSB_humMax = New System.Windows.Forms.VScrollBar()
        Me.TB_humMin = New System.Windows.Forms.TextBox()
        Me.TB_humMax = New System.Windows.Forms.TextBox()
        Me.Lbl_tituloGas = New System.Windows.Forms.Label()
        Me.Lbl_gasMin = New System.Windows.Forms.Label()
        Me.Lbl_gasMax = New System.Windows.Forms.Label()
        Me.VSB_gasMin = New System.Windows.Forms.VScrollBar()
        Me.VSB_gasMax = New System.Windows.Forms.VScrollBar()
        Me.TB_gasMin = New System.Windows.Forms.TextBox()
        Me.TB_gasMax = New System.Windows.Forms.TextBox()
        Me.Lbl_tituloTurb = New System.Windows.Forms.Label()
        Me.Lbl_turbVel = New System.Windows.Forms.Label()
        Me.VSB_turbina = New System.Windows.Forms.VScrollBar()
        Me.TB_turbina = New System.Windows.Forms.TextBox()
        Me.Lbl_puertos = New System.Windows.Forms.Label()
        Me.CB_puertos = New System.Windows.Forms.ComboBox()
        Me.Btn_puerto = New System.Windows.Forms.Button()
        Me.Btn_estado = New System.Windows.Forms.Button()
        Me.Btn_enviar = New System.Windows.Forms.Button()
        Me.GB_recibidos = New System.Windows.Forms.GroupBox()
        Me.Lbl_recTMin = New System.Windows.Forms.Label()
        Me.Lbl_recTMax = New System.Windows.Forms.Label()
        Me.Lbl_recHMin = New System.Windows.Forms.Label()
        Me.Lbl_recHMax = New System.Windows.Forms.Label()
        Me.Lbl_recGMin = New System.Windows.Forms.Label()
        Me.Lbl_recGMax = New System.Windows.Forms.Label()
        Me.Lbl_recTurb = New System.Windows.Forms.Label()
        Me.TB_recTempMin = New System.Windows.Forms.TextBox()
        Me.TB_recTempMax = New System.Windows.Forms.TextBox()
        Me.TB_recHumMin = New System.Windows.Forms.TextBox()
        Me.TB_recHumMax = New System.Windows.Forms.TextBox()
        Me.TB_recGasMin = New System.Windows.Forms.TextBox()
        Me.TB_recGasMax = New System.Windows.Forms.TextBox()
        Me.TB_recTurbina = New System.Windows.Forms.TextBox()
        Me.GB_sensores = New System.Windows.Forms.GroupBox()
        Me.Lbl_senTemp = New System.Windows.Forms.Label()
        Me.Lbl_senHum = New System.Windows.Forms.Label()
        Me.Lbl_senGas = New System.Windows.Forms.Label()
        Me.Lbl_senTurb = New System.Windows.Forms.Label()
        Me.TB_senTemp = New System.Windows.Forms.TextBox()
        Me.TB_senHum = New System.Windows.Forms.TextBox()
        Me.TB_senGas = New System.Windows.Forms.TextBox()
        Me.TB_senTurbina = New System.Windows.Forms.TextBox()
        Me.SerialPort1 = New System.IO.Ports.SerialPort(Me.components)
        Me.GB_panel.SuspendLayout()
        Me.GB_recibidos.SuspendLayout()
        Me.GB_sensores.SuspendLayout()
        Me.SuspendLayout()
        '
        'GB_panel
        '
        Me.GB_panel.Controls.Add(Me.Lbl_tituloTemp)
        Me.GB_panel.Controls.Add(Me.Lbl_tempMin)
        Me.GB_panel.Controls.Add(Me.Lbl_tempMax)
        Me.GB_panel.Controls.Add(Me.VSB_tempMin)
        Me.GB_panel.Controls.Add(Me.VSB_tempMax)
        Me.GB_panel.Controls.Add(Me.TB_tempMin)
        Me.GB_panel.Controls.Add(Me.TB_tempMax)
        Me.GB_panel.Controls.Add(Me.Lbl_tituloHum)
        Me.GB_panel.Controls.Add(Me.Lbl_humMin)
        Me.GB_panel.Controls.Add(Me.Lbl_humMax)
        Me.GB_panel.Controls.Add(Me.VSB_humMin)
        Me.GB_panel.Controls.Add(Me.VSB_humMax)
        Me.GB_panel.Controls.Add(Me.TB_humMin)
        Me.GB_panel.Controls.Add(Me.TB_humMax)
        Me.GB_panel.Controls.Add(Me.Lbl_tituloGas)
        Me.GB_panel.Controls.Add(Me.Lbl_gasMin)
        Me.GB_panel.Controls.Add(Me.Lbl_gasMax)
        Me.GB_panel.Controls.Add(Me.VSB_gasMin)
        Me.GB_panel.Controls.Add(Me.VSB_gasMax)
        Me.GB_panel.Controls.Add(Me.TB_gasMin)
        Me.GB_panel.Controls.Add(Me.TB_gasMax)
        Me.GB_panel.Controls.Add(Me.Lbl_tituloTurb)
        Me.GB_panel.Controls.Add(Me.Lbl_turbVel)
        Me.GB_panel.Controls.Add(Me.VSB_turbina)
        Me.GB_panel.Controls.Add(Me.TB_turbina)
        Me.GB_panel.Location = New System.Drawing.Point(70, 55)
        Me.GB_panel.Name = "GB_panel"
        Me.GB_panel.Size = New System.Drawing.Size(650, 365)
        Me.GB_panel.TabIndex = 0
        Me.GB_panel.TabStop = False
        Me.GB_panel.Text = "Panel de Control"
        '
        'Lbl_tituloTemp
        '
        Me.Lbl_tituloTemp.Location = New System.Drawing.Point(75, 18)
        Me.Lbl_tituloTemp.Name = "Lbl_tituloTemp"
        Me.Lbl_tituloTemp.Size = New System.Drawing.Size(130, 15)
        Me.Lbl_tituloTemp.TabIndex = 0
        Me.Lbl_tituloTemp.Text = "Temperatura"
        Me.Lbl_tituloTemp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_tempMin
        '
        Me.Lbl_tempMin.Location = New System.Drawing.Point(85, 42)
        Me.Lbl_tempMin.Name = "Lbl_tempMin"
        Me.Lbl_tempMin.Size = New System.Drawing.Size(35, 13)
        Me.Lbl_tempMin.TabIndex = 1
        Me.Lbl_tempMin.Text = "Min"
        Me.Lbl_tempMin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_tempMax
        '
        Me.Lbl_tempMax.Location = New System.Drawing.Point(155, 42)
        Me.Lbl_tempMax.Name = "Lbl_tempMax"
        Me.Lbl_tempMax.Size = New System.Drawing.Size(35, 13)
        Me.Lbl_tempMax.TabIndex = 2
        Me.Lbl_tempMax.Text = "Max"
        Me.Lbl_tempMax.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'VSB_tempMin
        '
        Me.VSB_tempMin.LargeChange = 1
        Me.VSB_tempMin.Location = New System.Drawing.Point(85, 65)
        Me.VSB_tempMin.Maximum = 50
        Me.VSB_tempMin.Name = "VSB_tempMin"
        Me.VSB_tempMin.Size = New System.Drawing.Size(28, 220)
        Me.VSB_tempMin.TabIndex = 3
        '
        'VSB_tempMax
        '
        Me.VSB_tempMax.LargeChange = 1
        Me.VSB_tempMax.Location = New System.Drawing.Point(155, 65)
        Me.VSB_tempMax.Maximum = 50
        Me.VSB_tempMax.Name = "VSB_tempMax"
        Me.VSB_tempMax.Size = New System.Drawing.Size(28, 220)
        Me.VSB_tempMax.TabIndex = 4
        '
        'TB_tempMin
        '
        Me.TB_tempMin.Location = New System.Drawing.Point(75, 300)
        Me.TB_tempMin.Name = "TB_tempMin"
        Me.TB_tempMin.Size = New System.Drawing.Size(50, 20)
        Me.TB_tempMin.TabIndex = 5
        Me.TB_tempMin.Text = "0"
        Me.TB_tempMin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TB_tempMax
        '
        Me.TB_tempMax.Location = New System.Drawing.Point(145, 300)
        Me.TB_tempMax.Name = "TB_tempMax"
        Me.TB_tempMax.Size = New System.Drawing.Size(50, 20)
        Me.TB_tempMax.TabIndex = 6
        Me.TB_tempMax.Text = "0"
        Me.TB_tempMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Lbl_tituloHum
        '
        Me.Lbl_tituloHum.Location = New System.Drawing.Point(235, 18)
        Me.Lbl_tituloHum.Name = "Lbl_tituloHum"
        Me.Lbl_tituloHum.Size = New System.Drawing.Size(130, 15)
        Me.Lbl_tituloHum.TabIndex = 7
        Me.Lbl_tituloHum.Text = "Humedad"
        Me.Lbl_tituloHum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_humMin
        '
        Me.Lbl_humMin.Location = New System.Drawing.Point(245, 42)
        Me.Lbl_humMin.Name = "Lbl_humMin"
        Me.Lbl_humMin.Size = New System.Drawing.Size(35, 13)
        Me.Lbl_humMin.TabIndex = 8
        Me.Lbl_humMin.Text = "Min"
        Me.Lbl_humMin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_humMax
        '
        Me.Lbl_humMax.Location = New System.Drawing.Point(315, 42)
        Me.Lbl_humMax.Name = "Lbl_humMax"
        Me.Lbl_humMax.Size = New System.Drawing.Size(35, 13)
        Me.Lbl_humMax.TabIndex = 9
        Me.Lbl_humMax.Text = "Max"
        Me.Lbl_humMax.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'VSB_humMin
        '
        Me.VSB_humMin.LargeChange = 1
        Me.VSB_humMin.Location = New System.Drawing.Point(245, 65)
        Me.VSB_humMin.Maximum = 100
        Me.VSB_humMin.Name = "VSB_humMin"
        Me.VSB_humMin.Size = New System.Drawing.Size(28, 220)
        Me.VSB_humMin.TabIndex = 10
        '
        'VSB_humMax
        '
        Me.VSB_humMax.LargeChange = 1
        Me.VSB_humMax.Location = New System.Drawing.Point(315, 65)
        Me.VSB_humMax.Maximum = 100
        Me.VSB_humMax.Name = "VSB_humMax"
        Me.VSB_humMax.Size = New System.Drawing.Size(28, 220)
        Me.VSB_humMax.TabIndex = 11
        '
        'TB_humMin
        '
        Me.TB_humMin.Location = New System.Drawing.Point(235, 300)
        Me.TB_humMin.Name = "TB_humMin"
        Me.TB_humMin.Size = New System.Drawing.Size(50, 20)
        Me.TB_humMin.TabIndex = 12
        Me.TB_humMin.Text = "0"
        Me.TB_humMin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TB_humMax
        '
        Me.TB_humMax.Location = New System.Drawing.Point(305, 300)
        Me.TB_humMax.Name = "TB_humMax"
        Me.TB_humMax.Size = New System.Drawing.Size(50, 20)
        Me.TB_humMax.TabIndex = 13
        Me.TB_humMax.Text = "0"
        Me.TB_humMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Lbl_tituloGas
        '
        Me.Lbl_tituloGas.Location = New System.Drawing.Point(390, 18)
        Me.Lbl_tituloGas.Name = "Lbl_tituloGas"
        Me.Lbl_tituloGas.Size = New System.Drawing.Size(130, 15)
        Me.Lbl_tituloGas.TabIndex = 14
        Me.Lbl_tituloGas.Text = "Cons. de Gas"
        Me.Lbl_tituloGas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_gasMin
        '
        Me.Lbl_gasMin.Location = New System.Drawing.Point(400, 42)
        Me.Lbl_gasMin.Name = "Lbl_gasMin"
        Me.Lbl_gasMin.Size = New System.Drawing.Size(35, 13)
        Me.Lbl_gasMin.TabIndex = 15
        Me.Lbl_gasMin.Text = "Min"
        Me.Lbl_gasMin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_gasMax
        '
        Me.Lbl_gasMax.Location = New System.Drawing.Point(470, 42)
        Me.Lbl_gasMax.Name = "Lbl_gasMax"
        Me.Lbl_gasMax.Size = New System.Drawing.Size(35, 13)
        Me.Lbl_gasMax.TabIndex = 16
        Me.Lbl_gasMax.Text = "Max"
        Me.Lbl_gasMax.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'VSB_gasMin
        '
        Me.VSB_gasMin.LargeChange = 1
        Me.VSB_gasMin.Location = New System.Drawing.Point(400, 65)
        Me.VSB_gasMin.Maximum = 100
        Me.VSB_gasMin.Name = "VSB_gasMin"
        Me.VSB_gasMin.Size = New System.Drawing.Size(28, 220)
        Me.VSB_gasMin.TabIndex = 17
        '
        'VSB_gasMax
        '
        Me.VSB_gasMax.LargeChange = 1
        Me.VSB_gasMax.Location = New System.Drawing.Point(470, 65)
        Me.VSB_gasMax.Maximum = 100
        Me.VSB_gasMax.Name = "VSB_gasMax"
        Me.VSB_gasMax.Size = New System.Drawing.Size(28, 220)
        Me.VSB_gasMax.TabIndex = 18
        '
        'TB_gasMin
        '
        Me.TB_gasMin.Location = New System.Drawing.Point(390, 300)
        Me.TB_gasMin.Name = "TB_gasMin"
        Me.TB_gasMin.Size = New System.Drawing.Size(50, 20)
        Me.TB_gasMin.TabIndex = 19
        Me.TB_gasMin.Text = "0"
        Me.TB_gasMin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TB_gasMax
        '
        Me.TB_gasMax.Location = New System.Drawing.Point(460, 300)
        Me.TB_gasMax.Name = "TB_gasMax"
        Me.TB_gasMax.Size = New System.Drawing.Size(50, 20)
        Me.TB_gasMax.TabIndex = 20
        Me.TB_gasMax.Text = "0"
        Me.TB_gasMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Lbl_tituloTurb
        '
        Me.Lbl_tituloTurb.Location = New System.Drawing.Point(545, 18)
        Me.Lbl_tituloTurb.Name = "Lbl_tituloTurb"
        Me.Lbl_tituloTurb.Size = New System.Drawing.Size(80, 15)
        Me.Lbl_tituloTurb.TabIndex = 21
        Me.Lbl_tituloTurb.Text = "Turbina"
        Me.Lbl_tituloTurb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_turbVel
        '
        Me.Lbl_turbVel.Location = New System.Drawing.Point(530, 42)
        Me.Lbl_turbVel.Name = "Lbl_turbVel"
        Me.Lbl_turbVel.Size = New System.Drawing.Size(80, 13)
        Me.Lbl_turbVel.TabIndex = 22
        Me.Lbl_turbVel.Text = "Velocidad"
        Me.Lbl_turbVel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'VSB_turbina
        '
        Me.VSB_turbina.LargeChange = 1
        Me.VSB_turbina.Location = New System.Drawing.Point(555, 65)
        Me.VSB_turbina.Maximum = 100
        Me.VSB_turbina.Name = "VSB_turbina"
        Me.VSB_turbina.Size = New System.Drawing.Size(28, 220)
        Me.VSB_turbina.TabIndex = 23
        '
        'TB_turbina
        '
        Me.TB_turbina.Location = New System.Drawing.Point(545, 300)
        Me.TB_turbina.Name = "TB_turbina"
        Me.TB_turbina.Size = New System.Drawing.Size(50, 20)
        Me.TB_turbina.TabIndex = 24
        Me.TB_turbina.Text = "0"
        Me.TB_turbina.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Lbl_puertos
        '
        Me.Lbl_puertos.AutoSize = True
        Me.Lbl_puertos.Location = New System.Drawing.Point(860, 100)
        Me.Lbl_puertos.Name = "Lbl_puertos"
        Me.Lbl_puertos.Size = New System.Drawing.Size(43, 13)
        Me.Lbl_puertos.TabIndex = 1
        Me.Lbl_puertos.Text = "Puertos"
        '
        'CB_puertos
        '
        Me.CB_puertos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CB_puertos.FormattingEnabled = True
        Me.CB_puertos.Location = New System.Drawing.Point(965, 95)
        Me.CB_puertos.Name = "CB_puertos"
        Me.CB_puertos.Size = New System.Drawing.Size(150, 21)
        Me.CB_puertos.TabIndex = 2
        '
        'Btn_puerto
        '
        Me.Btn_puerto.BackColor = System.Drawing.Color.Red
        Me.Btn_puerto.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_puerto.ForeColor = System.Drawing.Color.White
        Me.Btn_puerto.Location = New System.Drawing.Point(860, 180)
        Me.Btn_puerto.Name = "Btn_puerto"
        Me.Btn_puerto.Size = New System.Drawing.Size(255, 55)
        Me.Btn_puerto.TabIndex = 3
        Me.Btn_puerto.Text = "Conectar"
        Me.Btn_puerto.UseVisualStyleBackColor = False
        '
        'Btn_estado
        '
        Me.Btn_estado.BackColor = System.Drawing.Color.Red
        Me.Btn_estado.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_estado.ForeColor = System.Drawing.Color.White
        Me.Btn_estado.Location = New System.Drawing.Point(860, 300)
        Me.Btn_estado.Name = "Btn_estado"
        Me.Btn_estado.Size = New System.Drawing.Size(255, 55)
        Me.Btn_estado.TabIndex = 4
        Me.Btn_estado.Text = "Apagado"
        Me.Btn_estado.UseVisualStyleBackColor = False
        '
        'Btn_enviar
        '
        Me.Btn_enviar.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_enviar.Location = New System.Drawing.Point(75, 480)
        Me.Btn_enviar.Name = "Btn_enviar"
        Me.Btn_enviar.Size = New System.Drawing.Size(640, 40)
        Me.Btn_enviar.TabIndex = 5
        Me.Btn_enviar.Text = "Enviar Datos"
        Me.Btn_enviar.UseVisualStyleBackColor = True
        '
        'GB_recibidos
        '
        Me.GB_recibidos.Controls.Add(Me.Lbl_recTMin)
        Me.GB_recibidos.Controls.Add(Me.Lbl_recTMax)
        Me.GB_recibidos.Controls.Add(Me.Lbl_recHMin)
        Me.GB_recibidos.Controls.Add(Me.Lbl_recHMax)
        Me.GB_recibidos.Controls.Add(Me.Lbl_recGMin)
        Me.GB_recibidos.Controls.Add(Me.Lbl_recGMax)
        Me.GB_recibidos.Controls.Add(Me.Lbl_recTurb)
        Me.GB_recibidos.Controls.Add(Me.TB_recTempMin)
        Me.GB_recibidos.Controls.Add(Me.TB_recTempMax)
        Me.GB_recibidos.Controls.Add(Me.TB_recHumMin)
        Me.GB_recibidos.Controls.Add(Me.TB_recHumMax)
        Me.GB_recibidos.Controls.Add(Me.TB_recGasMin)
        Me.GB_recibidos.Controls.Add(Me.TB_recGasMax)
        Me.GB_recibidos.Controls.Add(Me.TB_recTurbina)
        Me.GB_recibidos.Location = New System.Drawing.Point(75, 540)
        Me.GB_recibidos.Name = "GB_recibidos"
        Me.GB_recibidos.Size = New System.Drawing.Size(640, 80)
        Me.GB_recibidos.TabIndex = 6
        Me.GB_recibidos.TabStop = False
        Me.GB_recibidos.Text = "Datos recibidos"
        '
        'Lbl_recTMin
        '
        Me.Lbl_recTMin.Location = New System.Drawing.Point(40, 15)
        Me.Lbl_recTMin.Name = "Lbl_recTMin"
        Me.Lbl_recTMin.Size = New System.Drawing.Size(50, 13)
        Me.Lbl_recTMin.TabIndex = 0
        Me.Lbl_recTMin.Text = "T Min"
        Me.Lbl_recTMin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_recTMax
        '
        Me.Lbl_recTMax.Location = New System.Drawing.Point(95, 15)
        Me.Lbl_recTMax.Name = "Lbl_recTMax"
        Me.Lbl_recTMax.Size = New System.Drawing.Size(50, 13)
        Me.Lbl_recTMax.TabIndex = 1
        Me.Lbl_recTMax.Text = "T Max"
        Me.Lbl_recTMax.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_recHMin
        '
        Me.Lbl_recHMin.Location = New System.Drawing.Point(180, 15)
        Me.Lbl_recHMin.Name = "Lbl_recHMin"
        Me.Lbl_recHMin.Size = New System.Drawing.Size(50, 13)
        Me.Lbl_recHMin.TabIndex = 2
        Me.Lbl_recHMin.Text = "H Min"
        Me.Lbl_recHMin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_recHMax
        '
        Me.Lbl_recHMax.Location = New System.Drawing.Point(235, 15)
        Me.Lbl_recHMax.Name = "Lbl_recHMax"
        Me.Lbl_recHMax.Size = New System.Drawing.Size(50, 13)
        Me.Lbl_recHMax.TabIndex = 3
        Me.Lbl_recHMax.Text = "H Max"
        Me.Lbl_recHMax.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_recGMin
        '
        Me.Lbl_recGMin.Location = New System.Drawing.Point(320, 15)
        Me.Lbl_recGMin.Name = "Lbl_recGMin"
        Me.Lbl_recGMin.Size = New System.Drawing.Size(50, 13)
        Me.Lbl_recGMin.TabIndex = 4
        Me.Lbl_recGMin.Text = "G Min"
        Me.Lbl_recGMin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_recGMax
        '
        Me.Lbl_recGMax.Location = New System.Drawing.Point(375, 15)
        Me.Lbl_recGMax.Name = "Lbl_recGMax"
        Me.Lbl_recGMax.Size = New System.Drawing.Size(50, 13)
        Me.Lbl_recGMax.TabIndex = 5
        Me.Lbl_recGMax.Text = "G Max"
        Me.Lbl_recGMax.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_recTurb
        '
        Me.Lbl_recTurb.Location = New System.Drawing.Point(500, 15)
        Me.Lbl_recTurb.Name = "Lbl_recTurb"
        Me.Lbl_recTurb.Size = New System.Drawing.Size(50, 13)
        Me.Lbl_recTurb.TabIndex = 6
        Me.Lbl_recTurb.Text = "Turb"
        Me.Lbl_recTurb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TB_recTempMin
        '
        Me.TB_recTempMin.Location = New System.Drawing.Point(40, 32)
        Me.TB_recTempMin.Name = "TB_recTempMin"
        Me.TB_recTempMin.ReadOnly = True
        Me.TB_recTempMin.Size = New System.Drawing.Size(50, 20)
        Me.TB_recTempMin.TabIndex = 7
        Me.TB_recTempMin.Text = "0"
        Me.TB_recTempMin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TB_recTempMax
        '
        Me.TB_recTempMax.Location = New System.Drawing.Point(95, 32)
        Me.TB_recTempMax.Name = "TB_recTempMax"
        Me.TB_recTempMax.ReadOnly = True
        Me.TB_recTempMax.Size = New System.Drawing.Size(50, 20)
        Me.TB_recTempMax.TabIndex = 8
        Me.TB_recTempMax.Text = "0"
        Me.TB_recTempMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TB_recHumMin
        '
        Me.TB_recHumMin.Location = New System.Drawing.Point(180, 32)
        Me.TB_recHumMin.Name = "TB_recHumMin"
        Me.TB_recHumMin.ReadOnly = True
        Me.TB_recHumMin.Size = New System.Drawing.Size(50, 20)
        Me.TB_recHumMin.TabIndex = 9
        Me.TB_recHumMin.Text = "0"
        Me.TB_recHumMin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TB_recHumMax
        '
        Me.TB_recHumMax.Location = New System.Drawing.Point(235, 32)
        Me.TB_recHumMax.Name = "TB_recHumMax"
        Me.TB_recHumMax.ReadOnly = True
        Me.TB_recHumMax.Size = New System.Drawing.Size(50, 20)
        Me.TB_recHumMax.TabIndex = 10
        Me.TB_recHumMax.Text = "0"
        Me.TB_recHumMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TB_recGasMin
        '
        Me.TB_recGasMin.Location = New System.Drawing.Point(320, 32)
        Me.TB_recGasMin.Name = "TB_recGasMin"
        Me.TB_recGasMin.ReadOnly = True
        Me.TB_recGasMin.Size = New System.Drawing.Size(50, 20)
        Me.TB_recGasMin.TabIndex = 11
        Me.TB_recGasMin.Text = "0"
        Me.TB_recGasMin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TB_recGasMax
        '
        Me.TB_recGasMax.Location = New System.Drawing.Point(375, 32)
        Me.TB_recGasMax.Name = "TB_recGasMax"
        Me.TB_recGasMax.ReadOnly = True
        Me.TB_recGasMax.Size = New System.Drawing.Size(50, 20)
        Me.TB_recGasMax.TabIndex = 12
        Me.TB_recGasMax.Text = "0"
        Me.TB_recGasMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TB_recTurbina
        '
        Me.TB_recTurbina.Location = New System.Drawing.Point(500, 32)
        Me.TB_recTurbina.Name = "TB_recTurbina"
        Me.TB_recTurbina.ReadOnly = True
        Me.TB_recTurbina.Size = New System.Drawing.Size(50, 20)
        Me.TB_recTurbina.TabIndex = 13
        Me.TB_recTurbina.Text = "0"
        Me.TB_recTurbina.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'GB_sensores
        '
        Me.GB_sensores.Controls.Add(Me.Lbl_senTemp)
        Me.GB_sensores.Controls.Add(Me.Lbl_senHum)
        Me.GB_sensores.Controls.Add(Me.Lbl_senGas)
        Me.GB_sensores.Controls.Add(Me.Lbl_senTurb)
        Me.GB_sensores.Controls.Add(Me.TB_senTemp)
        Me.GB_sensores.Controls.Add(Me.TB_senHum)
        Me.GB_sensores.Controls.Add(Me.TB_senGas)
        Me.GB_sensores.Controls.Add(Me.TB_senTurbina)
        Me.GB_sensores.Location = New System.Drawing.Point(75, 640)
        Me.GB_sensores.Name = "GB_sensores"
        Me.GB_sensores.Size = New System.Drawing.Size(640, 80)
        Me.GB_sensores.TabIndex = 7
        Me.GB_sensores.TabStop = False
        Me.GB_sensores.Text = "Datos de Sensores"
        '
        'Lbl_senTemp
        '
        Me.Lbl_senTemp.Location = New System.Drawing.Point(40, 15)
        Me.Lbl_senTemp.Name = "Lbl_senTemp"
        Me.Lbl_senTemp.Size = New System.Drawing.Size(70, 13)
        Me.Lbl_senTemp.TabIndex = 0
        Me.Lbl_senTemp.Text = "Temp"
        Me.Lbl_senTemp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_senHum
        '
        Me.Lbl_senHum.Location = New System.Drawing.Point(180, 15)
        Me.Lbl_senHum.Name = "Lbl_senHum"
        Me.Lbl_senHum.Size = New System.Drawing.Size(70, 13)
        Me.Lbl_senHum.TabIndex = 1
        Me.Lbl_senHum.Text = "Humedad"
        Me.Lbl_senHum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_senGas
        '
        Me.Lbl_senGas.Location = New System.Drawing.Point(320, 15)
        Me.Lbl_senGas.Name = "Lbl_senGas"
        Me.Lbl_senGas.Size = New System.Drawing.Size(70, 13)
        Me.Lbl_senGas.TabIndex = 2
        Me.Lbl_senGas.Text = "Cons. Gas"
        Me.Lbl_senGas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_senTurb
        '
        Me.Lbl_senTurb.Location = New System.Drawing.Point(460, 15)
        Me.Lbl_senTurb.Name = "Lbl_senTurb"
        Me.Lbl_senTurb.Size = New System.Drawing.Size(70, 13)
        Me.Lbl_senTurb.TabIndex = 3
        Me.Lbl_senTurb.Text = "Turbina"
        Me.Lbl_senTurb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TB_senTemp
        '
        Me.TB_senTemp.Location = New System.Drawing.Point(45, 32)
        Me.TB_senTemp.Name = "TB_senTemp"
        Me.TB_senTemp.ReadOnly = True
        Me.TB_senTemp.Size = New System.Drawing.Size(50, 20)
        Me.TB_senTemp.TabIndex = 4
        Me.TB_senTemp.Text = "0"
        Me.TB_senTemp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TB_senHum
        '
        Me.TB_senHum.Location = New System.Drawing.Point(185, 32)
        Me.TB_senHum.Name = "TB_senHum"
        Me.TB_senHum.ReadOnly = True
        Me.TB_senHum.Size = New System.Drawing.Size(50, 20)
        Me.TB_senHum.TabIndex = 5
        Me.TB_senHum.Text = "0"
        Me.TB_senHum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TB_senGas
        '
        Me.TB_senGas.Location = New System.Drawing.Point(325, 32)
        Me.TB_senGas.Name = "TB_senGas"
        Me.TB_senGas.ReadOnly = True
        Me.TB_senGas.Size = New System.Drawing.Size(50, 20)
        Me.TB_senGas.TabIndex = 6
        Me.TB_senGas.Text = "0"
        Me.TB_senGas.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TB_senTurbina
        '
        Me.TB_senTurbina.Location = New System.Drawing.Point(465, 32)
        Me.TB_senTurbina.Name = "TB_senTurbina"
        Me.TB_senTurbina.ReadOnly = True
        Me.TB_senTurbina.Size = New System.Drawing.Size(50, 20)
        Me.TB_senTurbina.TabIndex = 7
        Me.TB_senTurbina.Text = "0"
        Me.TB_senTurbina.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'SerialPort1
        '
        Me.SerialPort1.BaudRate = 9600
        Me.SerialPort1.ReadTimeout = 500
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1180, 740)
        Me.Controls.Add(Me.GB_panel)
        Me.Controls.Add(Me.Lbl_puertos)
        Me.Controls.Add(Me.CB_puertos)
        Me.Controls.Add(Me.Btn_puerto)
        Me.Controls.Add(Me.Btn_estado)
        Me.Controls.Add(Me.Btn_enviar)
        Me.Controls.Add(Me.GB_recibidos)
        Me.Controls.Add(Me.GB_sensores)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form1"
        Me.GB_panel.ResumeLayout(False)
        Me.GB_panel.PerformLayout()
        Me.GB_recibidos.ResumeLayout(False)
        Me.GB_recibidos.PerformLayout()
        Me.GB_sensores.ResumeLayout(False)
        Me.GB_sensores.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GB_panel As GroupBox
    Friend WithEvents Lbl_tituloTemp As Label
    Friend WithEvents Lbl_tempMin As Label
    Friend WithEvents Lbl_tempMax As Label
    Friend WithEvents VSB_tempMin As VScrollBar
    Friend WithEvents VSB_tempMax As VScrollBar
    Friend WithEvents TB_tempMin As TextBox
    Friend WithEvents TB_tempMax As TextBox
    Friend WithEvents Lbl_tituloHum As Label
    Friend WithEvents Lbl_humMin As Label
    Friend WithEvents Lbl_humMax As Label
    Friend WithEvents VSB_humMin As VScrollBar
    Friend WithEvents VSB_humMax As VScrollBar
    Friend WithEvents TB_humMin As TextBox
    Friend WithEvents TB_humMax As TextBox
    Friend WithEvents Lbl_tituloGas As Label
    Friend WithEvents Lbl_gasMin As Label
    Friend WithEvents Lbl_gasMax As Label
    Friend WithEvents VSB_gasMin As VScrollBar
    Friend WithEvents VSB_gasMax As VScrollBar
    Friend WithEvents TB_gasMin As TextBox
    Friend WithEvents TB_gasMax As TextBox
    Friend WithEvents Lbl_tituloTurb As Label
    Friend WithEvents Lbl_turbVel As Label
    Friend WithEvents VSB_turbina As VScrollBar
    Friend WithEvents TB_turbina As TextBox
    Friend WithEvents Lbl_puertos As Label
    Friend WithEvents CB_puertos As ComboBox
    Friend WithEvents Btn_puerto As Button
    Friend WithEvents Btn_estado As Button
    Friend WithEvents Btn_enviar As Button
    Friend WithEvents GB_recibidos As GroupBox
    Friend WithEvents Lbl_recTMin As Label
    Friend WithEvents Lbl_recTMax As Label
    Friend WithEvents Lbl_recHMin As Label
    Friend WithEvents Lbl_recHMax As Label
    Friend WithEvents Lbl_recGMin As Label
    Friend WithEvents Lbl_recGMax As Label
    Friend WithEvents Lbl_recTurb As Label
    Friend WithEvents TB_recTempMin As TextBox
    Friend WithEvents TB_recTempMax As TextBox
    Friend WithEvents TB_recHumMin As TextBox
    Friend WithEvents TB_recHumMax As TextBox
    Friend WithEvents TB_recGasMin As TextBox
    Friend WithEvents TB_recGasMax As TextBox
    Friend WithEvents TB_recTurbina As TextBox
    Friend WithEvents GB_sensores As GroupBox
    Friend WithEvents Lbl_senTemp As Label
    Friend WithEvents Lbl_senHum As Label
    Friend WithEvents Lbl_senGas As Label
    Friend WithEvents Lbl_senTurb As Label
    Friend WithEvents TB_senTemp As TextBox
    Friend WithEvents TB_senHum As TextBox
    Friend WithEvents TB_senGas As TextBox
    Friend WithEvents TB_senTurbina As TextBox
    Friend WithEvents SerialPort1 As IO.Ports.SerialPort

End Class
