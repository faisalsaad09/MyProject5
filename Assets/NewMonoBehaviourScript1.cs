using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public class EyeInputReceiver : MonoBehaviour
{
    public string udpIP = "127.0.0.1";
    public int udpPort = 5005;

    private UdpClient client;
    private Thread receiveThread;
    [HideInInspector]
    public string latestMessage = "";

    void Start()
    {
        client = new UdpClient(udpPort);
        receiveThread = new Thread(new ThreadStart(ReceiveData));
        receiveThread.IsBackground = true;
        receiveThread.Start();
    }

    private void ReceiveData()
    {
        IPEndPoint anyIP = new IPEndPoint(IPAddress.Any, udpPort);
        while (true)
        {
            try
            {
                byte[] data = client.Receive(ref anyIP);
                latestMessage = Encoding.UTF8.GetString(data);
            }
            catch { }
        }
    }

    void OnApplicationQuit()
    {
        if (receiveThread != null) receiveThread.Abort();
        client.Close();
    }
}
