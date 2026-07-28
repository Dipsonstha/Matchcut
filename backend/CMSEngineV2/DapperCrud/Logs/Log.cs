using System;
using System.Collections.Generic;
using System.Text;

namespace DapperCrud.Logs
{
    public class Log
    {
        public string LogId { get; set; }
        public string Status { get; set; }
        public string DateTime { get; set; }
        public int LogType { get; set; }
        public string Error { get; set; }
    }
}
