using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Model
{
    public class History
    {

        public History(string otherPerson, DateTime date, string path)
        {
            this.otherPerson = otherPerson;
            this.date = date;
            this.path = path;
        }

        public string otherPerson { get; set; } = "";
        public DateTime date { get; set; }
        public string path { get; set; } = "";

        public string displayName =>
            $"{otherPerson} - {date:yyyy-MM-dd HH:mm}";
    }
}
