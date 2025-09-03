using System.Text;
using System.Text.Json;
using ShiftLoggerUI.DTO;
using DotNetEnv;
namespace ShiftLoggerUI.Controllers;

public class WorkersController
{
    private readonly string _url = DotNetEnv.Env.GetString("API_URL") ?? string.Empty;
    public async Task<List<WorkerRecord>?> GetWorkers()
    {
        using (HttpClient client = new HttpClient())
        {
            Stream stream = await client.GetStreamAsync(_url + "/workers");
            var res = await JsonSerializer.DeserializeAsync<List<WorkerRecord>>(stream);
            return res?.ToList();
        }
    }
    
    public async Task<List<ShiftRecord>?> GetWorkersShiftRecords(Guid workerId)
    {
        using (HttpClient client = new HttpClient())
        {
            Stream stream = await client.GetStreamAsync(_url + "/workers/" + workerId + "/shifts");
            var res = await JsonSerializer.DeserializeAsync<List<ShiftRecord>>(stream);
            return res?.ToList();
        }
    }

    public async Task<WorkerRecord?> GetWorkerRecord(Guid workerId)
    {
        using (HttpClient client = new HttpClient())
        {
            Stream stream = await client.GetStreamAsync(_url + "/workers/" + workerId);
            var res = await JsonSerializer.DeserializeAsync<WorkerRecord>(stream);
            return res;
        }
    }
    

    public async Task<HttpResponseMessage> SaveWorkerRecord(WorkerRecord record)
    {
        using (HttpClient client = new HttpClient())
        {
            var content = new StringContent(JsonSerializer.Serialize(record), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(_url + "/workers", content);
            return response;
        }
    }
    
    public async Task<HttpResponseMessage> DeleteWorker(Guid workerId)
    {
        using (var client = new HttpClient())
        {
            var res = await client.DeleteAsync(_url + "/workers/" + workerId);
            res.EnsureSuccessStatusCode();
            return res;
        }
    }
}