Imports System.IO.Ports

''' <summary>
''' Planta VB - Parte 1
''' Interfaz de monitoreo y control de una planta (temperatura, humedad,
''' concentración de gas y velocidad de turbina) por puerto serie.
'''
''' Controles principales (ver Form1.Designer.vb):
'''   CB_puertos   : ComboBox con los puertos serie disponibles
'''   Btn_puerto   : Botón Conectar / Desconectar
'''   Btn_estado   : Botón Apagado / Encendido (envía "1" o "0")
'''   Btn_enviar   : Botón Enviar Datos (envía los 7 valores del panel)
'''   VSB_xxx      : 7 VScrollBar del Panel de Control
'''   TB_xxx       : 7 TextBox del Panel de Control (valores a enviar)
'''   TB_recXXX    : 7 TextBox de "Datos recibidos" (solo lectura)
'''   TB_senXXX    : 4 TextBox de "Datos de Sensores" (solo lectura)
'''   SerialPort1  : Puerto serie (9600 baudios, 8 bits, sin paridad, 1 bit de paro)
'''
''' Protocolo con el microcontrolador (cada mensaje termina con salto de línea):
'''   VB -> micro : "1" (encender) | "0" (apagar) |
'''                 "Tmin Tmax Hmin Hmax Gmin Gmax Turbina" (7 valores)
'''   micro -> VB : "1" (confirmación encendido) | "0" (confirmación apagado) |
'''                 "Temp Hum Gas Turbina" (4 valores de sensores) |
'''                 "tem hum gas vel_tur vel_tem vel_hum vel_gas vel"
'''                 (8 valores, reporte del código del maestro 14 dic 2026) |
'''                 "Tmin Tmax Hmin Hmax Gmin Gmax Turbina" (7 valores recibidos)
''' </summary>
Public Class Form1

    ' Delegado para actualizar la interfaz desde el hilo de DataReceived.
    ' El evento DataReceived corre en un hilo secundario y NO puede tocar
    ' los controles directamente: por eso se usa Invoke.
    Private Delegate Sub ProcesarDatosDelegate(ByVal cadena As String)

    '=====================================================================
    ' 1. EVENTO LOAD
    '=====================================================================
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' El microcontrolador termina cada mensaje con retorno de carro + salto
        ' de línea (Serial.println), así se lee la línea completa.
        SerialPort1.NewLine = vbCrLf

        ' Deshabilitar todos los elementos del formulario, excepto CB_puertos
        Btn_puerto.Enabled = False
        Btn_estado.Enabled = False
        Btn_enviar.Enabled = False

        VSB_tempMin.Enabled = False
        VSB_tempMax.Enabled = False
        VSB_humMin.Enabled = False
        VSB_humMax.Enabled = False
        VSB_gasMin.Enabled = False
        VSB_gasMax.Enabled = False
        VSB_turbina.Enabled = False

        TB_tempMin.Enabled = False
        TB_tempMax.Enabled = False
        TB_humMin.Enabled = False
        TB_humMax.Enabled = False
        TB_gasMin.Enabled = False
        TB_gasMax.Enabled = False
        TB_turbina.Enabled = False

        ' Btn_estado: texto "Apagado" y fondo rojo
        Btn_estado.Text = "Apagado"
        Btn_estado.BackColor = Color.Red

        ' Btn_puerto: texto "Conectar" y fondo rojo
        Btn_puerto.Text = "Conectar"
        Btn_puerto.BackColor = Color.Red

        ' CB_puertos: primer ítem "Sel. Puerto" y luego los puertos habilitados
        CB_puertos.Items.Add("Sel. Puerto")
        For Each puerto As String In SerialPort.GetPortNames()
            CB_puertos.Items.Add(puerto)
        Next
        CB_puertos.SelectedIndex = 0

        ' Inicializar los ScrollBar en 0 y los TextBox del panel en "0"
        VSB_tempMin.Value = 0
        VSB_tempMax.Value = 0
        VSB_humMin.Value = 0
        VSB_humMax.Value = 0
        VSB_gasMin.Value = 0
        VSB_gasMax.Value = 0
        VSB_turbina.Value = 0

        TB_tempMin.Text = "0"
        TB_tempMax.Text = "0"
        TB_humMin.Text = "0"
        TB_humMax.Text = "0"
        TB_gasMin.Text = "0"
        TB_gasMax.Text = "0"
        TB_turbina.Text = "0"
    End Sub

    '=====================================================================
    ' 2. EVENTO SelectedIndexChanged DE CB_puertos
    '=====================================================================
    Private Sub CB_puertos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CB_puertos.SelectedIndexChanged
        If CB_puertos.SelectedIndex > 0 Then
            ' Se eligió un puerto real: habilitar Btn_puerto con fondo verde
            Btn_puerto.Enabled = True
            Btn_puerto.BackColor = Color.Green
        Else
            ' Volvió a "Sel. Puerto": deshabilitar Btn_puerto con fondo rojo
            Btn_puerto.Enabled = False
            Btn_puerto.BackColor = Color.Red
        End If
    End Sub

    '=====================================================================
    ' 3. EVENTO CLIC DE Btn_puerto (Conectar / Desconectar)
    '=====================================================================
    Private Sub Btn_puerto_Click(sender As Object, e As EventArgs) Handles Btn_puerto.Click
        If CB_puertos.SelectedIndex > 0 Then

            If Btn_puerto.Text = "Conectar" Then
                Try
                    ' Abrir el puerto seleccionado. Si falla, el botón NO cambia
                    ' de estado y se muestra el error.
                    SerialPort1.PortName = CB_puertos.SelectedItem.ToString()
                    SerialPort1.Open()

                    Btn_puerto.Text = "Desconectar"
                    Btn_puerto.BackColor = Color.Green
                    Btn_estado.Enabled = True
                    CB_puertos.Enabled = False
                Catch ex As Exception
                    MessageBox.Show("No se pudo abrir el puerto " & CB_puertos.SelectedItem.ToString() &
                                    ": " & ex.Message, "Error de conexión",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            ElseIf Btn_puerto.Text = "Desconectar" Then
                ' Cerrar el puerto
                If SerialPort1.IsOpen Then
                    SerialPort1.Close()
                End If

                Btn_puerto.Text = "Conectar"
                Btn_puerto.BackColor = Color.Red
                CB_puertos.Enabled = True

                ' Al desconectar, el control de encendido y el panel
                ' vuelven a su estado inicial
                Btn_estado.Enabled = False
                Btn_estado.Text = "Apagado"
                Btn_estado.BackColor = Color.Red
                HabilitarPanel(False)
            End If

        End If
    End Sub

    '=====================================================================
    ' 4. EVENTO CLIC DE Btn_estado (Apagado / Encendido)
    '    El clic SOLO envía el comando ("1" para encender, "0" para apagar).
    '    El texto y el color del botón cambian en DataReceived, cuando el
    '    microcontrolador confirma con "1" o "0".
    '=====================================================================
    Private Sub Btn_estado_Click(sender As Object, e As EventArgs) Handles Btn_estado.Click
        If Not SerialPort1.IsOpen Then Exit Sub

        If Btn_estado.Text = "Apagado" Then
            SerialPort1.WriteLine("1")   ' Orden de encender
        ElseIf Btn_estado.Text = "Encendido" Then
            SerialPort1.WriteLine("0")   ' Orden de apagar
        End If
    End Sub

    '=====================================================================
    ' 5. EVENTO DataReceived DE SerialPort1
    '    Lee una línea completa y la pasa al hilo de la interfaz con Invoke.
    '=====================================================================
    Private Sub SerialPort1_DataReceived(sender As Object, e As SerialDataReceivedEventArgs) Handles SerialPort1.DataReceived
        Try
            Dim cadena As String = SerialPort1.ReadLine()
            Me.Invoke(New ProcesarDatosDelegate(AddressOf ProcesarDatos), New Object() {cadena})
        Catch ex As TimeoutException
            ' Línea incompleta: se ignora
        Catch ex As InvalidOperationException
            ' El puerto se cerró durante la lectura: se ignora
        End Try
    End Sub

    ' Procesa la cadena recibida (ya en el hilo de la interfaz).
    ' La cadena se divide por espacios en blanco en un arreglo String.
    Private Sub ProcesarDatos(ByVal cadena As String)
        Dim partes As String() = cadena.Trim().Split({" "c}, StringSplitOptions.RemoveEmptyEntries)

        If partes.Length = 1 Then
            ' --- Confirmación de estado: "1" encender / "0" apagar ---
            If partes(0) = "1" Then
                Btn_estado.Text = "Encendido"
                Btn_estado.BackColor = Color.Green
                HabilitarPanel(True)
            ElseIf partes(0) = "0" Then
                Btn_estado.Text = "Apagado"
                Btn_estado.BackColor = Color.Red
                HabilitarPanel(False)
            End If

        ElseIf partes.Length = 4 Then
            ' --- Datos de sensores: Temperatura, Humedad, Gas, Turbina ---
            TB_senTemp.Text = partes(0)
            TB_senHum.Text = partes(1)
            TB_senGas.Text = partes(2)
            TB_senTurbina.Text = partes(3)

        ElseIf partes.Length = 8 Then
            ' --- Reporte completo del Arduino (código del maestro, 14 dic 2026):
            '     tem hum gas vel_tur vel_tem vel_hum vel_gas vel
            '     En Datos de Sensores se muestra la velocidad RESULTANTE de la
            '     turbina (partes(7), escala PWM 0-255) convertida a porcentaje.
            TB_senTemp.Text = partes(0)
            TB_senHum.Text = partes(1)
            TB_senGas.Text = partes(2)
            Dim velPwm As Integer
            If Integer.TryParse(partes(7), velPwm) Then
                TB_senTurbina.Text = Math.Round(velPwm * 100.0 / 255.0).ToString()
            Else
                TB_senTurbina.Text = partes(7)
            End If

        ElseIf partes.Length = 7 Then
            ' --- Datos recibidos: Tmin, Tmax, Hmin, Hmax, Gmin, Gmax, Turbina ---
            TB_recTempMin.Text = partes(0)
            TB_recTempMax.Text = partes(1)
            TB_recHumMin.Text = partes(2)
            TB_recHumMax.Text = partes(3)
            TB_recGasMin.Text = partes(4)
            TB_recGasMax.Text = partes(5)
            TB_recTurbina.Text = partes(6)
        End If
    End Sub

    ' Habilita o deshabilita los elementos del Panel de Control + Btn_enviar
    Private Sub HabilitarPanel(ByVal habilitar As Boolean)
        VSB_tempMin.Enabled = habilitar
        VSB_tempMax.Enabled = habilitar
        VSB_humMin.Enabled = habilitar
        VSB_humMax.Enabled = habilitar
        VSB_gasMin.Enabled = habilitar
        VSB_gasMax.Enabled = habilitar
        VSB_turbina.Enabled = habilitar

        TB_tempMin.Enabled = habilitar
        TB_tempMax.Enabled = habilitar
        TB_humMin.Enabled = habilitar
        TB_humMax.Enabled = habilitar
        TB_gasMin.Enabled = habilitar
        TB_gasMax.Enabled = habilitar
        TB_turbina.Enabled = habilitar

        Btn_enviar.Enabled = habilitar
    End Sub

    '=====================================================================
    ' 6. EVENTO CLIC DE Btn_enviar
    '    Envía por el puerto serie los 7 valores del Panel de Control
    '    (los del recuadro de la imagen del documento), concatenados
    '    con un espacio en blanco entre cada uno:
    '    Tmin Tmax Hmin Hmax Gmin Gmax Turbina
    '=====================================================================
    Private Sub Btn_enviar_Click(sender As Object, e As EventArgs) Handles Btn_enviar.Click
        If Not SerialPort1.IsOpen Then
            MessageBox.Show("Primero conecta el puerto serie.", "Sin conexión",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim cadena As String = TB_tempMin.Text & " " & TB_tempMax.Text & " " &
                               TB_humMin.Text & " " & TB_humMax.Text & " " &
                               TB_gasMin.Text & " " & TB_gasMax.Text & " " &
                               TB_turbina.Text
        SerialPort1.WriteLine(cadena)
    End Sub

    '=====================================================================
    ' SINCRONIZACIÓN ScrollBar <-> TextBox del Panel de Control
    ' El documento pide inicializar ambos en 0; para que sirvan, el valor
    ' del ScrollBar se refleja en su TextBox y viceversa.
    '=====================================================================
    Private Sub VScrollBar_Scroll(sender As Object, e As ScrollEventArgs) Handles VSB_tempMin.Scroll, VSB_tempMax.Scroll,
        VSB_humMin.Scroll, VSB_humMax.Scroll, VSB_gasMin.Scroll, VSB_gasMax.Scroll, VSB_turbina.Scroll

        Dim vsb As VScrollBar = CType(sender, VScrollBar)
        Select Case vsb.Name
            Case "VSB_tempMin" : TB_tempMin.Text = vsb.Value.ToString()
            Case "VSB_tempMax" : TB_tempMax.Text = vsb.Value.ToString()
            Case "VSB_humMin" : TB_humMin.Text = vsb.Value.ToString()
            Case "VSB_humMax" : TB_humMax.Text = vsb.Value.ToString()
            Case "VSB_gasMin" : TB_gasMin.Text = vsb.Value.ToString()
            Case "VSB_gasMax" : TB_gasMax.Text = vsb.Value.ToString()
            Case "VSB_turbina" : TB_turbina.Text = vsb.Value.ToString()
        End Select
    End Sub

    ' Si el usuario escribe el número directo en el TextBox, se refleja
    ' en el ScrollBar (limitado a su rango).
    Private Sub TB_panel_Leave(sender As Object, e As EventArgs) Handles TB_tempMin.Leave, TB_tempMax.Leave,
        TB_humMin.Leave, TB_humMax.Leave, TB_gasMin.Leave, TB_gasMax.Leave, TB_turbina.Leave

        Dim tb As TextBox = CType(sender, TextBox)
        Dim valor As Integer
        If Not Integer.TryParse(tb.Text, valor) Then
            valor = 0
        End If

        Dim vsb As VScrollBar = Nothing
        Select Case tb.Name
            Case "TB_tempMin" : vsb = VSB_tempMin
            Case "TB_tempMax" : vsb = VSB_tempMax
            Case "TB_humMin" : vsb = VSB_humMin
            Case "TB_humMax" : vsb = VSB_humMax
            Case "TB_gasMin" : vsb = VSB_gasMin
            Case "TB_gasMax" : vsb = VSB_gasMax
            Case "TB_turbina" : vsb = VSB_turbina
        End Select

        If vsb IsNot Nothing Then
            vsb.Value = Math.Max(vsb.Minimum, Math.Min(vsb.Maximum, valor))
            tb.Text = vsb.Value.ToString()
        End If
    End Sub

    ' Cerrar el puerto al salir para no dejarlo bloqueado
    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If SerialPort1.IsOpen Then
            SerialPort1.Close()
        End If
    End Sub

End Class
