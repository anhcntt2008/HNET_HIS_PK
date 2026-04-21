using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using newLib;
using Newtonsoft.Json;
using VNS.Libs;
using VNS.Properties;

namespace VMS.HandyTools
{
 

    public class SqlUtility
    {
        public static string SqlConnectionString;
        private static string urlLink = "";
        static SqlUtility()
        {
            string connectionString = "";
            try
            {
                if (VNS.Libs.Utility.DoTrim(PropertyLib._ConfigProperties.WSURL) == string.Empty)
                    urlLink = "http://localhost:8055";
                else
                    urlLink = PropertyLib._ConfigProperties.WSURL;
            }
            catch (Exception exWs)
            {
                VNS.Libs.Utility.ShowMsg("Lỗi khởi tạo" + exWs.Message);
            }
            if (PropertyLib._ConfigProperties.RunUnderWS)
            {
                string apiLink = urlLink + "api/ConnectionSql/GetConnectString";
                string result = CreateRequest.WebRequest(apiLink, "", "", "GET", "application/json");
                if (!string.IsNullOrEmpty(result))
                {
                    var objThongtinKetnoi = JsonConvert.DeserializeObject<thongtin_ketnoi2>(result);
                    if (objThongtinKetnoi != null)
                    {
                        SqlConnectionString = Decrypt(objThongtinKetnoi.stringconnectSQL);
                        //globalVariables.MA_COSO = Utility.sDbnull(objThongtinKetnoi.cosolamviec, "");
                    }
                }
            }
            else
            {
                PropertyLib._ConfigProperties = PropertyLib.GetConfigProperties();
                globalVariables.ServerName = PropertyLib._ConfigProperties.DataBaseServer;
                globalVariables.sUName = PropertyLib._ConfigProperties.UID;
                globalVariables.sPwd = PropertyLib._ConfigProperties.PWD;
                globalVariables.sDbName = PropertyLib._ConfigProperties.DataBaseName;
                globalVariables.sMenuStyle = "DOCKING"; // Utility.sDbnull(dsConfigXML.Tables[0].Rows[0]["INTERFACEDISPLAY"], "MENU").ToUpper();
                globalVariables.MA_KHOA_THIEN = PropertyLib._ConfigProperties.MaKhoa;
                globalVariables.MA_PHONG_THIEN = PropertyLib._ConfigProperties.Maphong;
                globalVariables.SOMAYLE = PropertyLib._ConfigProperties.Somayle;
                globalVariables.MIN_STT = PropertyLib._ConfigProperties.Min;
                globalVariables.MAX_STT = PropertyLib._ConfigProperties.Max;
                //globalVariables.MA_COSO = PropertyLib._ConfigProperties.ma_coso;
                SqlConnectionString = string.Format(
                  "workstation id={0};packet size=4096;data source={0};persist security info=False;initial catalog={1};uid={2};pwd={3}",
                  globalVariables.ServerName, globalVariables.sDbName, globalVariables.sUName, globalVariables.sPwd);
            }

            //string SERVERADDRESS = Utility.ReadXMLtoString("config.xml", "Config", "SERVERADDRESS");
            //string DATABASE_ID = Utility.ReadXMLtoString("config.xml", "Config", "DATABASE_ID");
            //string USERNAME = Utility.ReadXMLtoString("config.xml", "Config", "USERNAME");
            //string PASSWORD = Utility.ReadXMLtoString("config.xml", "Config", "PASSWORD");
            //SqlConnectionString =  string.Format("Data Source = {0};Initial Catalog= {1};User Id = {2};Password= {3};Pooling=false", SERVERADDRESS, DATABASE_ID, USERNAME, PASSWORD);
        }
        private static string Decrypt(string toDecrypt)
        {
            string key = "anhcntt2008@gmail.com";
            bool useHashing = true;
            byte[] keyArray;
            byte[] toEncryptArray = Convert.FromBase64String(toDecrypt);

            if (useHashing)
            {
                MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
            }
            else
                keyArray = UTF8Encoding.UTF8.GetBytes(key);

            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
            tdes.Key = keyArray;
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.PKCS7;

            ICryptoTransform cTransform = tdes.CreateDecryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

            return UTF8Encoding.UTF8.GetString(resultArray);
        }
     
        public static string SetValueText(string Value)
        {
            return "N'" + Value.Replace("'","''") + "'";
        }

        //myConnection.InfoMessage += new SqlInfoMessageEventHandler(myConnection_InfoMessage);

        //private static void myConnection_InfoMessage(object sender, SqlInfoMessageEventArgs e)
        //{
        //    sSqlQueryInfoMessage += e.Message;
        //}

        public static DataSet GetDataSet(string Query)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(SqlConnectionString))
            using (SqlCommand command = new SqlCommand(Query, conn))
            using (SqlDataAdapter dataAdapter = new SqlDataAdapter(command))
                dataAdapter.Fill(ds);
            return ds;
        }

        //private static string sSqlQueryInfoMessage = string.Empty;
        public static void ExecuteQuery(string Query)
        {
            using (var conn = new SqlConnection(SqlConnectionString))
            using (var cmd = conn.CreateCommand())
            {
                //conn.InfoMessage += myConnection_InfoMessage;
                conn.Open();
                cmd.CommandText = Query;
                cmd.ExecuteNonQuery();
            }
        }



        public static object ExecuteScalar(string Query)
        {
            object id ;
            using (var conn = new SqlConnection(SqlConnectionString))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                cmd.CommandText = Query;
                id = cmd.ExecuteScalar();
            }
            return id;
        }

        public static object InsertScopeIdentity(string TableName, List<SqlData> SqlData)
        {
            string sColumn = string.Join(",", (from data in SqlData select data.ColName).ToArray());
            string sValue = string.Join(",", (from data in SqlData select data.Value).ToArray());
            string sQuery = string.Format("insert into {0} ({1}) values ({2}) select SCOPE_IDENTITY()", TableName,sColumn, sValue);
            return ExecuteScalar(sQuery);
        }

        public static void InsertNoId(string TableName, List<SqlData> SqlData)
        {
            string sColumn = string.Join(",", (from data in SqlData select data.ColName).ToArray());
            string sValue = string.Join(",", (from data in SqlData select data.Value).ToArray());
            string sQuery = string.Format("insert into {0} ({1}) values ({2})", TableName, sColumn, sValue);
            ExecuteQuery(sQuery);
        }

        public static void Update(string TableName, List<SqlData> SqlData, string StrWhere)
        {
            string s = string.Join(",", (from data in SqlData select data.ColName + " = " + data.Value).ToArray());
            string sQuery = string.Format("update {0} set {1} where {2}", TableName, s,StrWhere);
            ExecuteQuery(sQuery);
        }

        public static void Delete(string TableName, string StrWhere)
        {
            string sQuery = string.Format("delete from {0} where {1}", TableName, StrWhere);
            ExecuteQuery(sQuery);
        }

        public static string GetVerifiedDbColNameString(string ColName)
        {
            try
            {
                return new string(ColName.Where(c => char.IsLetter(c) || char.IsDigit(c) || c == '_' || c == ' ' || c == ','
                     || c == '#' || c == '(' || c == ')' || c == '@' || c == '[' || c == ']'
                     || c == '$' || c == '%' || c == '/' || c == ':' || c == '-' || c == ';').ToArray());
            }
            catch (Exception)
            {
                return ColName;
            }
        }
    }
    public class SqlData
    {
        public string ColName { get; set; }
        public string Value { get; set; }


        public SqlData(string sColName, string sValue)
        {
            ColName = sColName;
            Value = sValue;
        }
    }
    public class thongtin_ketnoi2
    {
        public string stringconnectSQL { get; set; }
        public string cosolamviec { get; set; }
    }
}
