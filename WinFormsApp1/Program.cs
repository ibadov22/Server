using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

public partial class Form1 : Form
{
    // --- Konfiqurasiya ---
    private const int ClientPort = 12000;
    private const int ServerPort = 12001;
    private readonly IPAddress ServerIP = IPAddress.Parse("127.0.0.1"); // Eyni kompüter üçündür.

    public Form1()
    {
        // Kontrolları ilkin vəziyyətə gətirir. (Form1.Designer.cs-dən gəlir)
        InitializeComponent();

        // Serverdən məlumat qəbul etmək üçün dinləməni arxa planda (yeni bir Task) başla
        Task.Run(() => StartUdpListener());
    }

    // ----------------------------------------------------------------------
    // --- 1. Məlumat Göndərmə (Start düyməsi kliklənəndə) ---
    // ----------------------------------------------------------------------
    private void startButton_Click(object sender, EventArgs e)
    {
        string command = "GET_SCREENSHOT";
        byte[] commandBytes = Encoding.ASCII.GetBytes(command);

        try
        {
            using (var client = new UdpClient())
            {
                // Serverə (127.0.0.1:12001) əmri göndər
                client.Send(commandBytes, commandBytes.Length, new IPEndPoint(ServerIP, ServerPort));
                MessageBox.Show("Ekran görüntüsü tələbi Serverə göndərildi.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Göndərmə xətası: {ex.Message}", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ----------------------------------------------------------------------
    // --- 2. UDP Dinləmə (Serverdən Şəkil Qəbulu) ---
    // ----------------------------------------------------------------------
    private void StartUdpListener()
    {
        UdpClient listener = null;
        try
        {
            // Client öz portunda (12000) dinləyir
            listener = new UdpClient(ClientPort);
            IPEndPoint groupEP = new IPEndPoint(IPAddress.Any, ClientPort);

            while (true)
            {
                // Serverdən gələn məlumatı qəbul etmək üçün bloklayır
                byte[] receivedBytes = listener.Receive(ref groupEP);

                // Gələn bayt massivini UI thread-də göstər (Invoke UI-ı bloklamamaq üçün vacibdir)
                this.Invoke((MethodInvoker)delegate
                {
                    ShowImage(receivedBytes);
                });
            }
        }
        catch (SocketException ex) when (ex.ErrorCode == 10004)
        {
            // Tətbiq bağlanarkən normal bir xəta. Səssizcə keçirik.
        }
        catch (Exception ex)
        {
            // Dinləmə xətası
            MessageBox.Show($"Dinləmə xətası: {ex.Message}");
        }
        finally
        {
            listener?.Close();
        }
    }

    // ----------------------------------------------------------------------
    // --- 3. Şəkili UI-də Göstərmə Metodu ---
    // ----------------------------------------------------------------------
    private void ShowImage(byte[] imageBytes)
    {
        try
        {
            if (imageBytes != null && imageBytes.Length > 0)
            {
                // Byte massivini MemoryStream-ə yüklə
                using (var ms = new MemoryStream(imageBytes))
                {
                    // Şəkli yarat və PictureBox-da göstər
                    Image img = Image.FromStream(ms);

                    // Əvvəlki şəkli təmizlə (yaddaş sızmasının qarşısını alır)
                    if (PictureBox.Image != null)
                    {
                        PictureBox.Image.Dispose();
                    }

                    PictureBox.Image = img;
                    // Şəklin PictureBox-a uyğunlaşdırılması
                    PictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
            else
            {
                MessageBox.Show("Serverdən boş və ya xətalı şəkil məlumatı gəldi.", "Xəta");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Şəkil çevrilmə xətası: {ex.Message}", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}