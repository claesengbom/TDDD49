using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ChatApp.Model
{
    internal class Data 
    {

        public Data(string ConnectionType, string Name, string Port, string Ip, string? Message = "")
        {
            connectionType = ConnectionType;
            name = Name;
            port = Port;
            ip = Ip;
            message = Message;
        }


        public string connectionType { get; set; } = "";
        public string name { get; set; } = "";
        public string ip { get; set; } = "";
        public string port { get; set; } = "";
        public string? message { get; set; } = "";
    }
}
