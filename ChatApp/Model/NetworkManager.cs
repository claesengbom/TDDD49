using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Xml;
using System.Xml.Linq;
using System.Media;

namespace ChatApp.Model
{
    internal class NetworkManager : INotifyPropertyChanged
    {
        private NetworkStream? networkStream;
        private StreamWriter? streamWriter;
        private StreamReader? streamReader;
        private TcpListener? tcpListener;
        private TcpClient? tcpClient;

        public event PropertyChangedEventHandler? PropertyChanged;
        private Data? latestData;
        public string? errorData = ""; 
        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        public Data? LatestData
        {
            get => latestData;
            set
            {
                latestData = value;
                OnPropertyChanged();
            }
        }

        public string ErrorData
        {
            get => errorData;
            set
            {
                errorData = value;
                OnPropertyChanged();
            }
        }

        public bool Host(string Name, string Port, string IP)
        {
            Task.Factory.StartNew(() =>
            {
                try
                {
                    var ipEndPoint = new IPEndPoint(IPAddress.Parse(IP), int.Parse(Port));
                    tcpListener = new TcpListener(ipEndPoint);
                    tcpListener.Start();
                    TcpClient endPoint = tcpListener.AcceptTcpClient();
                    SetupStream(endPoint);
                    ReceiveData(networkStream);
                }
                catch
                {
                    ErrorData = "Hosting failed or connection closed.";
                }
            });
            return false;
        }

        public bool Connect(string Name, string Port, string IP)
        {
            Task.Factory.StartNew(() =>
            {
                try
                {
                    var ipEndPoint = new IPEndPoint(IPAddress.Parse(IP), int.Parse(Port));
                    TcpClient endPoint = new TcpClient();
                    endPoint.Connect(ipEndPoint);
                    SetupStream(endPoint);
                    SendData("Handshake", Name, Port, IP);
                    ReceiveData(networkStream);
                }
                catch
                {
                    ErrorData = "Connecting failed or connection closed.";
                }
            });
            return false;
        }

        private void SetupStream(TcpClient client)
        {
            networkStream = client.GetStream();
            streamReader = new StreamReader(networkStream);
            streamWriter = new StreamWriter(networkStream);
        }

        private void CloseConnection()
        {
            streamWriter?.Dispose();
            streamReader?.Dispose();
            networkStream?.Dispose();
            tcpClient?.Close();
            tcpListener?.Stop();
            streamWriter = null;
            streamReader = null;
            networkStream = null;
            tcpClient = null;
            tcpListener = null;
        }

        public void AcceptConnection(string Name, string Port, string IP)
        {
            SendData("AcceptHandshake", Name, Port, IP);
        }

        public void DeclineConnection(string Name, string Port, string IP)
        {
            SendData("Disconnect", Name, Port, IP);
            CloseConnection();
        }

        public bool Disconnect(string Name, string Port, string IP)
        {
            SendData("Disconnect", Name, Port, IP);
            CloseConnection();
            return false;
        }

        public void SendMessage(string Name, string Port, string IP, string Message)
        {
            SendData("Message", Name, Port, IP, Message);
        }
        public void SendBuzz(string Name, string Port, string IP, string Message)
        {
            SendData("Buzz", Name, Port, IP, Message);
        }

        public void SendData(string Type, string Name, string Port, string IP, string? Message = "")
        {
            streamWriter.WriteLine(JsonSerializer.Serialize(new Data(Type, Name, Port, IP, Message)));
            streamWriter.Flush();
        }

        public void ReceiveData(NetworkStream networkStream)
        {   
            while (true)
            {
                string? jsonData;
                jsonData = streamReader.ReadLine();
                Data? data = JsonSerializer.Deserialize<Data>(jsonData);
                LatestData = data;
                if (data.connectionType == "Disconnect")
                {
                    CloseConnection();
                    break;
                }
            }
        }   
    }
}
