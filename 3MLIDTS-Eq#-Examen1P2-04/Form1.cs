using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO.Ports;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace _3MLIDTS_Eq_9Examen1P2_04
{
    public partial class Form1 : Form
    {
        SerialPort sp;
        bool servoOn = false;

        Regex nameRegex = new Regex(@"^[\p{L} ]+$", RegexOptions.Compiled);
        Regex dateRegex = new Regex(@"^(0[1-9]|[12]\d|3[01])/(0[1-9]|1[0-2])/\d{4}$", RegexOptions.Compiled);

        public Form1()
        {
            InitializeComponent();
            InitSerial();
            txtName.TextChanged += TxtName_TextChanged;
            txtName.Leave += TxtName_Leave;
            txtDate.TextChanged += TxtDate_TextChanged;
            txtDate.Leave += TxtDate_Leave;
            btnServo.Click += BtnServo_Click;
        }

        void InitSerial()
        {
            sp = new SerialPort("COM7", 9600); 
            sp.DataReceived += Sp_DataReceived;
            try
            {
                sp.Open();
                lblSerialStatus.Text = "Serial: Conectado";
            }
            catch (Exception ex)
            {
                lblSerialStatus.Text = "Serial: Error -> " + ex.Message;
            }
        }

        private void TxtName_TextChanged(object sender, EventArgs e)
        {
            if (!nameRegex.IsMatch(txtName.Text) && txtName.Text.Length > 0)
                lblNameError.Text = "Nombre: caracteres inválidos.";
            else
                lblNameError.Text = "";
        }

        private void TxtName_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
                lblNameError.Text = "Nombre requerido.";
            else if (!nameRegex.IsMatch(txtName.Text))
                lblNameError.Text = "Nombre inválido (solo letras y espacios).";
            else
                lblNameError.Text = "";
        }

        private void TxtDate_TextChanged(object sender, EventArgs e)
        {
            if (!dateRegex.IsMatch(txtDate.Text) && txtDate.Text.Length > 0)
                lblDateError.Text = "Fecha formato dd/mm/yyyy.";
            else
                lblDateError.Text = "";
        }

        private void TxtDate_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDate.Text))
                lblDateError.Text = "Fecha requerida.";
            else if (!dateRegex.IsMatch(txtDate.Text))
                lblDateError.Text = "Formato inválido (dd/mm/yyyy).";
            else
                lblDateError.Text = "";
        }

        private void Sp_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string line = sp.ReadLine().Trim(); 
                if (line.StartsWith("RAW:"))
                {
                    string rawStr = line.Substring(4);
                    if (int.TryParse(rawStr, out int raw))
                    {
                        double celsius = raw * 0.4887585532746823;
                        double fahrenheit = celsius * 9.0 / 5.0 + 32.0;
                        // Actualizar UI desde hilo UI
                        this.BeginInvoke(new Action(() =>
                        {
                            lblRaw.Text = raw.ToString();
                            lblCelsius.Text = celsius.ToString("0.00") + " °C";
                            lblFahrenheit.Text = fahrenheit.ToString("0.00") + " °F";
                        }));
                    }
                }
                else if (line.StartsWith("TEMP:")) 
                {
                    string tempStr = line.Substring(5);
                    if (double.TryParse(tempStr, out double celsius))
                    {
                        double fahrenheit = celsius * 9.0 / 5.0 + 32.0;
                        this.BeginInvoke(new Action(() =>
                        {
                            lblCelsius.Text = celsius.ToString("0.00") + " °C";
                            lblFahrenheit.Text = fahrenheit.ToString("0.00") + " °F";
                        }));
                    }
                }
            }
            catch { /* opcional: log */ }
        }


        private void BtnServo_Click(object sender, EventArgs e)
        {
            if (sp == null || !sp.IsOpen)
            {
                MessageBox.Show("Puerto serial no conectado.");
                return;
            }

            servoOn = !servoOn;
            if (servoOn)
            {
                lblServoStatus.Text = "Servo: ON";
                btnServo.Text = "Apagar servo";
                sp.WriteLine("S1");
            }
            else
            {
                lblServoStatus.Text = "Servo: OFF";
                btnServo.Text = "Encender servo";
                sp.WriteLine("S0");
            }
        }

        // Dispose: cerrar puerto
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (sp != null && sp.IsOpen) sp.Close();
            base.OnFormClosing(e);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
