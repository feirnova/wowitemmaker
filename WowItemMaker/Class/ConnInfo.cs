using System;

namespace WOWItemMaker.Models
{
    /// <summary>
    /// Database connection information model
    /// </summary>
    public class ConnectionSettings
    {
        private string _hostName = "LocalHost";
        private string _userName;
        private string _passWord;
        private string _dataBase;
        private bool _stat;
        private string _dbstruct;
        private bool _saveConnInfo;
        private bool _savePwd;

        public string HostName
        {
            get
            {
                int pos = _hostName.LastIndexOf(':');
                return pos > -1 ? _hostName.Substring(0, pos) : _hostName;
            }
            set => _hostName = value;
        }

        public string FullHostName => _hostName;

        public uint Port
        {
            get
            {
                uint port = 3306;
                int pos = _hostName.LastIndexOf(':');
                if (pos > -1)
                {
                    try
                    {
                        port = uint.Parse(_hostName.Substring(pos + 1));
                    }
                    catch { }
                }
                return port;
            }
        }

        public string UserName
        {
            get => _userName;
            set => _userName = value;
        }

        public string PassWord
        {
            get => _passWord;
            set => _passWord = value;
        }

        public string DataBase
        {
            get => _dataBase;
            set => _dataBase = value;
        }

        public bool IsConnected
        {
            get => _stat;
            set => _stat = value;
        }

        public string DbStruct
        {
            get => _dbstruct;
            set => _dbstruct = value;
        }

        public bool SaveConnectionInfo
        {
            get => _saveConnInfo;
            set => _saveConnInfo = value;
        }

        public bool SavePassword
        {
            get => _savePwd;
            set => _savePwd = value;
        }
    }
}
