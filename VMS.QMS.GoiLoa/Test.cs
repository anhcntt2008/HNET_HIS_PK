using System;
using System.IO;
using System.Net;
using System.Speech.Synthesis;
using System.Text;
using System.Windows.Forms;

namespace VMS.QMS.GoiLoa
{
    public partial class Test : Form
    {
        public Test()
        {
            InitializeComponent();
        }

        public string TranslateText(string input, string languagePair)
        {
            string url = String.Format("http://www.google.com/translate_t?hl=en&ie=UTF8&text={0}&langpair={1}", input,
                languagePair);


            var webClient = new WebClient();


            webClient.Encoding = Encoding.UTF8;


            string result = webClient.DownloadString(url);

            result = result.Substring(result.IndexOf("id=result_box") + 22, result.IndexOf("id=result_box") + 500);


            //result = result.Substring(0, result.IndexOf("</div"));


            return result;
        }


     

        private void cmdGoiSo_Click(object sender, EventArgs e)
        {
            var synthesizer = new SpeechSynthesizer();
            synthesizer.Volume = 100; // 0...100
            synthesizer.Rate = 1; // -10...10

            // Synchronous
            synthesizer.Speak("Nguyễn Quang Minh");

            // Asynchronous
            synthesizer.SpeakAsync("Hello World");
            //string ketqua = TranslateText("Nguyễn Quang Minh", "vi"); 

            //if (!string.IsNullOrEmpty(ketqua))
            // {

            // }
        }
    }
}