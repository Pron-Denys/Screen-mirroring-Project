namespace Screen_mirroring__Server_
{
    using System.Net;
    using System.Net.Sockets;
    using System.Runtime.Serialization.Json;

    public partial class Form1 : Form
    {
        SynchronizationContext uiContext;
        public Form1()
        {
            InitializeComponent();
            uiContext = SynchronizationContext.Current!;
            Accent();
        }

        private async void Accent()
        {
            await Task.Run(() =>
            {
                try
                {
                    IPEndPoint end_point = new IPEndPoint(IPAddress.Any, 49153);
                    Socket sPassive = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    sPassive.Bind(end_point);
                    sPassive.Listen(10);
                    while (true)
                    {
                        Socket sActive = sPassive.Accept();
                        MessageBox.Show("Клієнт успішно з'єднався", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Receive(sActive);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            });
        }

        private async void Receive(Socket sActive)
        {
            await Task.Run(() =>
            {
                try
                {
                    while (true)
                    {
                        byte[] buf_bytes = new byte[4000000];
                        int count_bytes = sActive.Receive(buf_bytes);
                        if (count_bytes == 0)
                        {
                            MessageBox.Show("Сеанс завершено", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            sActive.Shutdown(SocketShutdown.Both);
                            sActive.Close();
                            break;
                        }
                        byte[] bytes = new byte[count_bytes];
                        for (int i = 0; i < count_bytes; i++)
                            bytes[i] = buf_bytes[i];
                        FileStream file = new FileStream("Screen.jpg", FileMode.Create);
                        BinaryWriter writer = new BinaryWriter(file);
                        writer.Write(bytes);
                        file.Close();
                        writer.Close();
                        file = new FileStream("Screen.jpg", FileMode.Open);
                        Bitmap bmp = new Bitmap(file);
                        uiContext.Send((parametr) => pictureBox1.Image = bmp, null);
                        file.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            });
        }
    }
}
