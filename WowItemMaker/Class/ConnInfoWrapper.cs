using System;
using WOWItemMaker.Models;

namespace WOWItemMaker
{
    /// <summary>
    /// Static wrapper for backward compatibility with legacy ConnInfo usage
    /// </summary>
    public static class ConnInfo
    {
        private static readonly ConnectionSettings _settings = new ConnectionSettings();

        public static string HostName
        {
            get => _settings.HostName;
            set => _settings.HostName = value;
        }

        public static uint Port => _settings.Port;

        public static string UserName
        {
            get => _settings.UserName;
            set => _settings.UserName = value;
        }

        public static string PassWord
        {
            get => _settings.PassWord;
            set => _settings.PassWord = value;
        }

        public static string DataBase
        {
            get => _settings.DataBase;
            set => _settings.DataBase = value;
        }

        public static bool Stat
        {
            get => _settings.IsConnected;
            set => _settings.IsConnected = value;
        }

        public static string Dbstruct
        {
            get => _settings.DbStruct;
            set => _settings.DbStruct = value;
        }

        public static bool SaveConnInfo
        {
            get => _settings.SaveConnectionInfo;
            set => _settings.SaveConnectionInfo = value;
        }

        public static bool SavePwd
        {
            get => _settings.SavePassword;
            set => _settings.SavePassword = value;
        }

        /// <summary>
        /// Get the underlying ConnectionSettings instance
        /// </summary>
        public static ConnectionSettings Settings => _settings;
    }
}
