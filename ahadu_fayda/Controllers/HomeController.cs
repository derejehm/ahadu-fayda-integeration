using ahadu_fayda.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using static System.Net.WebRequestMethods;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace ahadu_fayda.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
   

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
          
        }

        public async Task<ActionResult> Index()
        {
          //  getJwtToken()
            var result = await GetUrl();
           
            return Redirect(result["url"]!.ToString());       
        }


   


        [HttpGet]
        [Route("fayda-callback")]
        public async Task<ActionResult> Callback(string code, string state,string error_description)
        {
            if (string.IsNullOrEmpty(code))
            {
                return Content("Authorization code not found." + error_description);
            }

            // Exchange the code for tokens or user info
            var result = await ExchangeCodeForUserData(code, state);

            // Do something with the result (display or redirect)
            return View("userinfo", result); // Create a View to show user info
        }

        private async Task<JObject> GetUrl()
        {
            var tokenEndpoint = "http://10.20.1.22:7272/api/v1/esignet/get-auth-url?redirect_uri=https%3A%2F%2F10.20.1.22%3A8443%2Ffayda-callback"; // Replace with actual token endpoint


            using (var client = new HttpClient())
            {
                

                var response = await client.GetAsync(tokenEndpoint);
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception("Token exchange failed: " + await response.Content.ReadAsStringAsync());
                }

                var json = await response.Content.ReadAsStringAsync();
                var getUrl = JObject.Parse(json);

              
                return getUrl;
            }
        }
        private async Task<FaydaUserInfo> ExchangeCodeForUserData(string code,string status)
        {
            var tokenEndpoint = "http://10.20.1.22:7272/api/v1/esignet/token"; 
             var redirectUri = "https://10.20.1.22:8443/fayda-callback";

            using (var client = new HttpClient())
            {
                var data = new Dictionary<string, string>
            {
                { "grant_type", "authorization_code" },
                { "code", code },
                { "redirect_uri", redirectUri },
                { "state",status },
        
            };

                string payload = JsonConvert.SerializeObject(data);
                var content = new StringContent(payload, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(tokenEndpoint, content);
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception("Token exchange failed: " + await response.Content.ReadAsStringAsync());
                }

                var json = await response.Content.ReadAsStringAsync();
                var tokenData = JsonConvert.DeserializeObject<FaydaTokenResponse>(json);

                // Optionally: call the user info endpoint
                var userInfo = await FetchUserInfo(tokenData.AccessToken);
                return userInfo;
            }
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private async Task<FaydaUserInfo> FetchUserInfo(string accessToken)
        {
            var userInfoEndpoint = "http://10.20.1.22:7272/api/v1/esignet/userinfo"; 

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                var response = await client.GetAsync(userInfoEndpoint);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception("Failed to fetch user info.");
                }

                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<FaydaUserInfo>(json);
            }
        }




    }

    // Replace with real response structure
    public class FaydaTokenResponse
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }
        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }
        [JsonProperty("token_type")]
        public string TokenType { get; set; }
        // Add others as needed
    }

  
}
