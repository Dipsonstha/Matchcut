using System;
using System.Collections.Generic;
using System.Text;

namespace DapperCrud.Logs
{
    public interface ILoggerSetting
    {
        bool AllowLogging { get; set; }
    }
}
