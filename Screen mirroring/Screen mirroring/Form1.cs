namespace Screen_mirroring
{
    using System.Net;
    using System.Net.Sockets;
    public partial class Form1 : Form
    {
        string? ip_address;
        Socket? sock;
        bool EndConnectServer;
        public Form1()
        {
            InitializeComponent();
            ip_address = null;
            sock = null;
            EndConnectServer = false;
        }

        private void Click_ConnectedServer(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                ip_address = textBox1.Text;
                ConnectedServer();
            }
            else
                MessageBox.Show("Заповніть поле", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private async void ConnectedServer()
        {
            await Task.Run(() =>
            {
                try
                {
                    IPAddress ip = IPAddress.Parse(ip_address!);
                    IPEndPoint end_point = new IPEndPoint(ip, 49153);
                    sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    sock.Connect(end_point);
                    MessageBox.Show("Ви успішно з'єдналися з сервером", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    while (true)
                    {
                        Bitmap bitmap = new(Screen.PrimaryScreen!.Bounds.Width, Screen.PrimaryScreen.Bounds.Height);
                        Graphics g = Graphics.FromImage(bitmap);
                        g.CopyFromScreen(0, 0, 0, 0, bitmap.Size);
                        bitmap.Save("Screen.jpg");
                        bitmap.Dispose();
                        g.Dispose();
                        FileStream file = new("Screen.jpg", FileMode.Open);
                        BinaryReader reader = new BinaryReader(file);
                        byte[] buf_bytes = new byte[4000000];
                        int count_bytes = reader.Read(buf_bytes);
                        byte[] bytes = new byte[count_bytes];
                        for (int i = 0; i < count_bytes; i++)
                            bytes[i] = buf_bytes[i];
                        file.Close();
                        reader.Close();
                        if (EndConnectServer)
                        {
                            MessageBox.Show("Сеанс завершено", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            sock.Shutdown(SocketShutdown.Both);
                            sock.Close();
                            break;
                        }
                        //Thread.Sleep(100);
                        sock.Send(bytes);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            });
        }

        private void Click_EndConnectServer(object sender, EventArgs e)
        {
            EndConnectServer = true;
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                if (!EndConnectServer)
                {
                    sock?.Shutdown(SocketShutdown.Both);
                    sock?.Close();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
