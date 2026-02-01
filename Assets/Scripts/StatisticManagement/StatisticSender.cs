using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace StatisticManagement
{
    public class StatisticSender
    {
        private static string _url =
            "https://script.google.com/macros/s/AKfycbwCqiwdVL6m7oQ75_6wwmP5A4Cg0ea7xUYt0UkbyKXeh2AcXd8ULlV8-vMv3nu-j10k/exec";

        public static async Task SendStatistic(Statistic statistic)
        {
            string json = JsonConvert.SerializeObject(statistic);
            using (var request = new UnityWebRequest(_url, "POST"))
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
                request.uploadHandler =  new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                
                var operation = request.SendWebRequest();
                while (!operation.isDone)
                    await Task.Yield();
                
                if(request.result == UnityWebRequest.Result.Success)
                    Debug.Log("Статистика успешно отправлена!");
                else
                    Debug.Log("НЕЕЕЕЕЕТ!!!!!!!");
            }
        }
        
    }
}
