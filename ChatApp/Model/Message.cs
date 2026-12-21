using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ChatApp.Model
{
    internal class Message
    {

        public Message(string NameSelf, string NameOther, string Date, string Message, bool IsSender)
        {
            nameSelf = NameSelf;
            nameOther = NameOther;
            date = Date;
            message = Message;
            isSender = IsSender;
        }


        public string nameSelf { get; set; } = "";
        public string nameOther { get; set; } = "";
        public string date { get; set; } = "";
        public string message { get; set; } = "";
        public bool isSender { get; set; } = false;
    }
}
