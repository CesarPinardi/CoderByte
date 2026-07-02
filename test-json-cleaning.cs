using System; 
using System.IO; 
using System.Net.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Linq;

class MainClass {
  
  static async Task Main() {
    HttpClient client = new HttpClient();
    string response = await client.GetStringAsync("https://coderbyte.com/api/challenges/json/json-cleaning");
    Console.WriteLine(CleanJson(response));
  }

  static string CleanJson(string json)
  {
    JToken token = JToken.Parse(json);
    Clean(token);
    return token.ToString(Formatting.None);
  }

  static bool Clean(JToken token){
  
    if(token.Type == JTokenType.Object)
    {
      JObject obj = (JObject)token;
      foreach (JProperty prop in obj.Properties().ToList())
      {
        if(Clean(prop.Value))
          prop.Remove();
      }
      return false;
    }

    if(token.Type == JTokenType.Array)
    {
      JArray arr = (JArray)token;
      foreach(JToken item in arr.ToList())
      {
        if(Clean(item))
          item.Remove();
      }
        return false;
    }

    if(token.Type == JTokenType.String)
    {
      string value = token.Value<string>()?.Trim();
      return string.IsNullOrWhiteSpace(value)
      || value == "N/A"
      || value == ""
      || value == "-";
    }

    return false;
  }

}