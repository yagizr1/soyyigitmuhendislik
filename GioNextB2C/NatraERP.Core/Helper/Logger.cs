using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using NatraERP.Core.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace NatraERP.Core.Helper
{
    /// <summary>
    /// Logger class
    /// </summary>
    public class Logger
    {
        private readonly MySqlConnection _mySqlConnection = null;

        /// <summary>
        /// Cntor
        /// </summary>
        /// <param name="mySqlConnection"></param>
        public Logger(MySqlConnection mySqlConnection)
        {
            this._mySqlConnection = mySqlConnection;
        }

        /// <summary>
        /// Insert Log
        /// </summary>
        /// <param name="message"></param>
        /// <param name="logType">Default param is Info</param>
        public void Log(string message, LogType logType = LogType.Info)
        {
            try
            {
                string query = "INSERT INTO api_log (Message, LogType, CreateDate) VALUES('{0}', '{1}', '{2}')";
                query = string.Format(query, message, logType.ToString(), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                using (MySqlCommand cmd = new MySqlCommand(query, _mySqlConnection))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// Insert log
        /// </summary>
        /// <param name="message"></param>
        /// <param name="guid"></param>
        /// <param name="logType">Default param is Info</param>
        public void Log(string message, string guid, LogType logType = LogType.Info)
        {
            try
            {
                string query = "INSERT INTO api_log (Message, LogType, CreateDate) VALUES('{0}', '{1}', '{2}')";
                query = string.Format(query, message, logType.ToString(), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                InsertLog(query);
            }
            catch (Exception ex)
            {

            }
        }

        /// <summary>
        /// Insert exception log
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="guid"></param>
        public void LogException(string message, Exception exception, string guid)
        {
            try
            {
                string query = "INSERT INTO api_log (Message, LogType, CreateDate) VALUES('{0}', '{1}', '{2}')";
                query = string.Format(query, message + "Exception=" + exception.ToString(), LogType.Error.ToString(), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                InsertLog(query);
            }
            catch (Exception ex)
            {

            }
        }

        private void InsertLog(string query)
        {
            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, _mySqlConnection))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception exception)
            {
            }
        }
    }
}
