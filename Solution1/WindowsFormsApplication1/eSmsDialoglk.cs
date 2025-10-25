using System;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using WindowsFormsApplication1;
using static System.Net.Mime.MediaTypeNames;

namespace GYMSY_SMSSender
{
    public class eSmsDialoglk
    {

        private String user_key = System.Configuration.ConfigurationManager.AppSettings.Get("user_key").ToString(); //USER API KEY
        private String sender_id = System.Configuration.ConfigurationManager.AppSettings.Get("sender_id").ToString(); //USER SENDER KEY AND DEFAULT WebSMS
        protected String url = System.Configuration.ConfigurationManager.AppSettings.Get("url_API").ToString(); // ALWAYS USE THIS LINK TO CALL API SERVICE
        protected String urlBal = System.Configuration.ConfigurationManager.AppSettings.Get("url_API_Balance").ToString(); // ALWAYS USE THIS LINK TO CALL API SERVICE
        protected String maskName = System.Configuration.ConfigurationManager.AppSettings.Get("Mask_Name").ToString();

        public async Task<string> SendMessageAsync(String Mobile, String Text)
        {
            if (this.sender_id != "" && this.user_key != "" && this.url != "")
            {
                if (!String.IsNullOrEmpty(Mobile) && !String.IsNullOrEmpty(Text))
                {
                    String param;
                    if (maskName == "")
                    {
                        param = "esmsqk=" + this.user_key + "&list=" + Mobile + "&message=" + Text;
                    }
                    else
                    {
                        param = "esmsqk=" + this.user_key + "&list=" + Mobile + "&source_address=" + maskName + "&message=" + Text;
                        
                    }

                    using (HttpClient client = new HttpClient())
                    {
                        // Ensure the client follows redirects
                        client.DefaultRequestHeaders.ExpectContinue = false;

                        try
                        {
                            // Send GET request
                            HttpResponseMessage response = await client.GetAsync(url + param);

                            // Ensure successful response
                            response.EnsureSuccessStatusCode();

                            // Read response content
                            string responseBody = await response.Content.ReadAsStringAsync();
                            return responseBody;
                        }
                        catch (HttpRequestException e)
                        {
                            return e.Message;
                        }
                    }
                }
                else
                {
                    return "Mobile or Msg is empty";
                }
            }
            else
            {
                return "url,key or id is empty ";
            }

        }

        public async Task<string> CheckBalance()
        {
            if (this.sender_id != "" && this.user_key != "" && this.urlBal != "")
            {
                    String param = "esmsqk=" + this.user_key;

                    using (HttpClient client = new HttpClient())
                    {
                        // Ensure the client follows redirects
                        client.DefaultRequestHeaders.ExpectContinue = false;

                        try
                        {
                            // Send GET request
                            HttpResponseMessage response = await client.GetAsync(urlBal + param);

                            // Ensure successful response
                            response.EnsureSuccessStatusCode();

                            // Read response content
                            string responseBody = await response.Content.ReadAsStringAsync();
                            return GetBalance(responseBody).ToString();
                        }
                        catch (HttpRequestException e)
                        {
                            return e.Message;
                        }
                    }
            }
            else
            {
                return "url,key or id is empty ";
            }

        }
       
        private Double GetBalance(String balanceJSON)
        {
            double returnValue = 0;
            try
            {
                string cleanString = balanceJSON.Replace("/", "");
                cleanString = balanceJSON.Replace('"', ':');
                string[] subs = cleanString.Split('|');
                if (subs[0].ToString() == "1")
                {
                    returnValue = double.Parse(subs[1].ToString());
                }
            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }

            return returnValue;

        }
    }

    public class BalanceResponse
    {        public decimal Balance { get; set; }
    }

}
