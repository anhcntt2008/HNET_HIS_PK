using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Management;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace VMS.Key
{
    public partial class FrmKey_Demo : Form
    {
        public class HardwareController
        {
            public static string GetCombinedKey()
            {
                return GetCPUId() + "-" + GetMotherBoardID() + "-" + GetHDDSerial();
            }

            public static string GetHDDSerial()
            {
                try
                {
                    var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMedia");

                    foreach (ManagementObject wmi_HD in searcher.Get())
                    {
                        // get the hardware serial no.
                        if (wmi_HD["SerialNumber"] != null)
                            return wmi_HD["SerialNumber"].ToString().Trim().Replace('-', '#');
                    }

                    return "SRLNBR";
                }
                catch
                {
                    return "SRLNBR";
                }
            }

            public static string GetMotherBoardID()
            {
                string mbInfo = String.Empty;
                var scope = new ManagementScope("\\\\" + Environment.MachineName + "\\root\\cimv2");
                scope.Connect();
                var wmiClass = new ManagementObject(scope, new ManagementPath("Win32_BaseBoard.Tag=\"Base Board\""),
                    new ObjectGetOptions());

                foreach (PropertyData propData in wmiClass.Properties)
                {
                    if (propData.Name == "SerialNumber")
                        mbInfo = String.Format("{0}", Convert.ToString(propData.Value).Trim()).Replace('-', '#');
                    ;
                }

                return mbInfo;
            }

            public static String GetCPUId()
            {
                String processorID = "";

                var searcher = new ManagementObjectSearcher(
                    "Select * FROM WIN32_Processor");

                ManagementObjectCollection mObject = searcher.Get();

                foreach (ManagementObject obj in mObject)
                {
                    processorID = obj["ProcessorId"].ToString().Trim().Replace('-', '#');
                    ;
                }

                return processorID;
            }
        }

        /// <summary>
        ///     Generates a 16 byte Unique Identification code of a computer
        ///     Example: 4876-8DB5-EE85-69D3-FE52-8CF7-395D-2EA9
        /// </summary>
        public class HardWare
        {
            private static string fingerPrint = string.Empty;

            public static string Value(string AppName)
            {
                fingerPrint = string.Empty;
                if (string.IsNullOrEmpty(fingerPrint))
                {
                    string _cpuIdVal = cpuId();
                    string _biosIdVal = biosId();
                    string _baseIdVal = baseId();
                    string _combineVal = AppName + ">>AppName" + "\nCPU >> " + _cpuIdVal + "\nBIOS >> " + _biosIdVal +
                                         "\nBASE >> " + _baseIdVal;
                    fingerPrint = GetHash(_combineVal
                        //+"\nDISK >> "+ diskId() + "\nVIDEO >> " + videoId() +"\nMAC >> "+ macId()
                        );
                }
                return fingerPrint.Replace("-", "");
            }

            public static string GetKey(string Value)
            {
                string reval = "YOURHARDKEY:" + Value;
                return GetHash(reval);
            }

            private static string GetHash(string s)
            {
                MD5 sec = new MD5CryptoServiceProvider();
                var enc = new ASCIIEncoding();
                byte[] bt = enc.GetBytes(s);
                return GetHexString(sec.ComputeHash(bt));
            }

            private static string GetHexString(byte[] bt)
            {
                string s = string.Empty;
                for (int i = 0; i < bt.Length; i++)
                {
                    byte b = bt[i];
                    int n, n1, n2;
                    n = b;
                    n1 = n & 15;
                    n2 = (n >> 4) & 15;
                    if (n2 > 9)
                        s += ((char)(n2 - 10 + 'A')).ToString();
                    else
                        s += n2.ToString();
                    if (n1 > 9)
                        s += ((char)(n1 - 10 + 'A')).ToString();
                    else
                        s += n1.ToString();
                    if ((i + 1) != bt.Length && (i + 1) % 2 == 0) s += "-";
                }
                return s;
            }

            #region Original Device ID Getting Code

            //Return a hardware identifier
            private static string identifier(string wmiClass, string wmiProperty, string wmiMustBeTrue)
            {
                string result = "";
                var mc = new ManagementClass(wmiClass);
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {
                    if (mo[wmiMustBeTrue].ToString() == "True")
                    {
                        //Only get the first one
                        if (result == "")
                        {
                            try
                            {
                                result = mo[wmiProperty].ToString();
                                break;
                            }
                            catch
                            {
                            }
                        }
                    }
                }
                return result;
            }

            //Return a hardware identifier
            private static string identifier(string wmiClass, string wmiProperty)
            {
                string result = "";
                var mc = new ManagementClass(wmiClass);
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {
                    //Only get the first one
                    if (result == "")
                    {
                        try
                        {
                            result = mo[wmiProperty].ToString();
                            break;
                        }
                        catch
                        {
                        }
                    }
                }
                return result;
            }

            private static string cpuId()
            {
                //Uses first CPU identifier available in order of preference
                //Don't get all identifiers, as very time consuming
                string retVal = identifier("Win32_Processor", "UniqueId");
                if (retVal == "") //If no UniqueID, use ProcessorID
                {
                    retVal = identifier("Win32_Processor", "ProcessorId");
                    if (retVal == "") //If no ProcessorId, use Name
                    {
                        retVal = identifier("Win32_Processor", "Name");
                        if (retVal == "") //If no Name, use Manufacturer
                        {
                            retVal = identifier("Win32_Processor", "Manufacturer");
                        }
                        //Add clock speed for extra security
                        retVal += identifier("Win32_Processor", "MaxClockSpeed");
                    }
                }
                return retVal;
            }

            //BIOS Identifier
            private static string biosId()
            {
                return identifier("Win32_BIOS", "Manufacturer")
                       + identifier("Win32_BIOS", "SMBIOSBIOSVersion")
                       + identifier("Win32_BIOS", "IdentificationCode")
                       + identifier("Win32_BIOS", "SerialNumber")
                       + identifier("Win32_BIOS", "ReleaseDate")
                       + identifier("Win32_BIOS", "Version");
            }

            //Main physical hard drive ID
            private static string diskId()
            {
                return identifier("Win32_DiskDrive", "Model")
                       + identifier("Win32_DiskDrive", "Manufacturer")
                       + identifier("Win32_DiskDrive", "Signature")
                       + identifier("Win32_DiskDrive", "TotalHeads");
            }

            //Motherboard ID
            private static string baseId()
            {
                return identifier("Win32_BaseBoard", "Model")
                       + identifier("Win32_BaseBoard", "Manufacturer")
                       + identifier("Win32_BaseBoard", "Name")
                       + identifier("Win32_BaseBoard", "SerialNumber");
            }

            //Primary video controller ID
            private static string videoId()
            {
                return identifier("Win32_VideoController", "DriverVersion")
                       + identifier("Win32_VideoController", "Name");
            }

            //First enabled network card ID
            private static string macId()
            {
                return identifier("Win32_NetworkAdapterConfiguration", "MACAddress", "IPEnabled");
            }

            #endregion
        }
        public enum AppMode { Demo = 0, Month = 1, Year = 2, Enterprise = 3 };

        private string _licensetype = "";
        public class ConfigProperties
        {
            public ConfigProperties()
            {
                HisHardLicenseType = AppMode.Demo;
            }

            [Browsable(true), ReadOnly(false), Category("License Type"),
             Description("License Type"),
             DisplayName(@"License Type Mode")]
            public AppMode HisHardLicenseType { get; set; }
        }
        private string _stringMacAddress = "";
        public FrmKey_Demo()
        {
            InitializeComponent();
        }

        public  string GetMacAddress()
        {
            try
            {
                if (string.IsNullOrEmpty(_stringMacAddress))
                {
                    NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
                    String sMacAddress = string.Empty;
                    foreach (NetworkInterface adapter in nics)
                    {
                        if (sMacAddress == String.Empty)// only return MAC Address from first card  
                        {
                            IPInterfaceProperties properties = adapter.GetIPProperties();
                            sMacAddress = adapter.GetPhysicalAddress().ToString();
                            _stringMacAddress = sMacAddress;
                        }
                    }
                }
                return _stringMacAddress;
            }
            catch
            { return "NO-NAME"; }
        }
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void cmdGenerate_Click(object sender, EventArgs e)
        {
            _stringMacAddress = GetMacAddress();
            string  licensetype = "";
            if (cboLicenseType.SelectedIndex == 0)
            {
                licensetype = DateTime.Now.AddMonths(1).ToString("ddMMyyyy");
            }
            else if (cboLicenseType.SelectedIndex == 1)
            {
                licensetype = DateTime.Now.AddMonths(1).ToString("ddMMyyyy");
            }
            else if (cboLicenseType.SelectedIndex == 2)
            {
                licensetype = DateTime.Now.AddMonths(3).ToString("ddMMyyyy");
            }
            else if (cboLicenseType.SelectedIndex == 3)
            {
                licensetype = DateTime.Now.AddYears(1).ToString("ddMMyyyy");
            }
            else if (cboLicenseType.SelectedIndex == 4)
            {
                licensetype = DateTime.Now.AddYears(10).ToString("ddMMyyyy");
            }
            _licensetype = licensetype;
            txtKey.Text = string.Format("{0}", HardWare.Value("XFW")); 
            lblMessage.Visible = !string.IsNullOrEmpty(txtKey.Text);
            lblMessage.Text =   string.IsNullOrEmpty(txtKey.Text) ? @"Create key fail" : @"Create key success";
        }
        public static string ConvertStringToSecureCode(string input1)
        {
            MD5 secu1 = MD5.Create();
            byte[] data1 = secu1.ComputeHash(Encoding.Default.GetBytes(input1));
            var sbd = new StringBuilder();
            for (int i = 0; i <= data1.Length - 1; i++)
            {
                sbd.Append(data1[i].ToString("x2"));
            }
            return sbd.ToString();
        }
        public static string GetRequestLicenseCode()
        {
            string hd1 = HardDiskSeriesNumber();
            string code1 = ConvertStringToSecureCode(hd1);
            string code2 = code1.Substring(24).ToUpper();
           // string s5 = FormatLicenseCode(Code2);
            return code2;
        }
        private static string HardDiskSeriesNumber()
        {
            string output = ExecuteCommandSync("vol");
            string aa = output.Split('.')[output.Split('.').Length - 1];
            string bb = aa.Split(' ')[aa.Split(' ').Length - 1];
            return bb.ToUpper();
        }
        public static string ExecuteCommandSync(object command)
        {
            try
            {
                // create the ProcessStartInfo using "cmd" as the program to be run,
                // and "/c " as the parameters.
                // Incidentally, /c tells cmd that we want it to execute the command that follows,
                // and then exit.
                var procStartInfo = new System.Diagnostics.ProcessStartInfo("cmd", "/c " + command);

                // The following commands are needed to redirect the standard output.
                // This means that it will be redirected to the Process.StandardOutput StreamReader.
                procStartInfo.RedirectStandardOutput = true;
                procStartInfo.UseShellExecute = false;
                // Do not create the black window.
                procStartInfo.CreateNoWindow = true;
                // Now we create a process, assign its ProcessStartInfo and start it
                var proc = new System.Diagnostics.Process();
                proc.StartInfo = procStartInfo;
                proc.Start();
                // Get the output into a string
                string result = proc.StandardOutput.ReadToEnd();
                // Display the command output.
                return result;
            }
            catch (Exception)
            {
                // Log the exception
                return null;
            }
        }
        public static string GetApplicationStartupPathEndedWithDirectorySeparatorChar()
        {
            string startupPath = AppDomain.CurrentDomain.BaseDirectory.Trim();
            if (startupPath.EndsWith(@"\")) startupPath = startupPath.Substring(0, startupPath.Length - 1);
            return startupPath + @"\";
        }
        public static void WrittenLicense(string content)
        {
            try
            {
                string actionLog = GetApplicationStartupPathEndedWithDirectorySeparatorChar() + @"license" + ".lic";
                string path = Path.GetDirectoryName(actionLog);
                if (File.Exists(actionLog)) File.Delete(actionLog);
                if (path != null && !Directory.Exists(path)) Directory.CreateDirectory(path);
                bool isAppend = File.Exists(actionLog);
                using (StreamWriter writer = new StreamWriter(actionLog, isAppend))
                {
                    writer.WriteLine(content);
                    writer.Flush();
                    writer.Close();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(@"Error:" + ex.Message, @"Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        public static void WrittenLicenseType(string content)
        {
            try
            {
                string actionLog = GetApplicationStartupPathEndedWithDirectorySeparatorChar() + @"deadline" + ".lic";
                string path = Path.GetDirectoryName(actionLog);
                if (File.Exists(actionLog)) File.Delete(actionLog);
                if (path != null && !Directory.Exists(path)) Directory.CreateDirectory(path);
                bool isAppend = File.Exists(actionLog);
                using (StreamWriter writer = new StreamWriter(actionLog, isAppend))
                {
                    writer.WriteLine(content);
                    writer.Flush();
                    writer.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(@"Error:" + ex.Message, @"Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        public static byte[] EncryptData(string data)
        {
            var md5Hasher = new MD5CryptoServiceProvider();
            var encoder = new UTF8Encoding();
            byte[] hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(data));
            return hashedBytes;
        }
        public static string Md5(string data)
        {
            return BitConverter.ToString(EncryptData(data)).Replace("-", "").ToLower();
        }
        private void cmdCapNhap_Click(object sender, EventArgs e)
        {
            string key = txtKey.Text.Trim();
            string content = HardWare.GetKey(key);
            WrittenLicense(content);
            string content2 = DecodeBase64(_licensetype);
            //MessageBox.Show(_licensetype);
            //MessageBox.Show(content2);
            WrittenLicenseType(content2);
        }

        private string DecodeBase64(string _string)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(_string);
            string base64 = Convert.ToBase64String(bytes);
            return base64;
        }
        private void FrmKey_Demo_Load(object sender, EventArgs e)
        {
            cboLicenseType.SelectedIndex = 0;
        }
    }
}
