using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms; 

public class UdpServer
{
    private const int ServerPort = 12000;
    private const int ClientPort = 12000;
    private readonly IPAddress ClientIP = IPAddress.Parse("127.0.0.1");

    public static void Main(string[] args)
    {
        new UdpServer().StartListening();
    }

    public void StartListening()
    {
        UdpClient listener = new UdpClient(ServerPort);
        IPEndPoint clientEP = new IPEndPoint(IPAddress.Any, ServerPort);

        Console.WriteLine($"Server {ServerPort} portunda dinləyir...");

        try
        {
            while (true)
            {
                byte[] receivedBytes = listener.Receive(ref clientEP);
                string receivedMessage = Encoding.ASCII.GetString(receivedBytes);

                Console.WriteLine($"Clientdən mesaj qəbul edildi: {receivedMessage} ({clientEP})");

                if (receivedMessage.Trim().ToUpper() == "GET_SCREENSHOT")
                {
                    Console.WriteLine("Ekran görüntüsü çəkilir və geri göndərilir...");

                    byte[] screenshotBytes = CaptureScreen();

                    IPEndPoint clientSendEP = new IPEndPoint(ClientIP, ClientPort);

                    if (screenshotBytes != null)
                    {
                        listener.Send(screenshotBytes, screenshotBytes.Length, clientSendEP);
                        Console.WriteLine($"Ekran görüntüsü ({screenshotBytes.Length} bayt) Clientə göndərildi.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Xəta: {ex.Message}");
        }
        finally
        {
            listener.Close();
        }
    }

    
    private byte[] CaptureScreen()
    {
        try
        {
            Rectangle bounds = Screen.PrimaryScreen.Bounds;

            using (Bitmap bitmap = new Bitmap(bounds.Width, bounds.Height))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.CopyFromScreen(System.Drawing.Point.Empty, System.Drawing.Point.Empty, bounds.Size);
                }

                using (var ms = new MemoryStream())
                {
                    bitmap.Save(ms, ImageFormat.Jpeg);
                    return ms.ToArray();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ekran görüntüsü çəkmə xətası: {ex.Message}");
            return null;
        }
    }
}