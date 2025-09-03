using System.Text;
using System.Text.Json;
using ShiftLoggerUI.DTO;

namespace ShiftLoggerUI.Controllers;

public class ShiftsController
{
    private readonly string _url = DotNetEnv.Env.GetString("API_URL") ?? string.Empty;

    public async Task<HttpResponseMessage> LogNewShift(ShiftCreateRecord shift)
    {

        using (var client = new HttpClient())
        {
            var content = new StringContent(JsonSerializer.Serialize(shift), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(_url + "/shifts", content);
            response.EnsureSuccessStatusCode();
            return response;
        }
    }
    
    public async Task<List<ShiftRecord>?> GetAllShifts()
    {
        using (var client = new HttpClient())
        {
            Stream stream = await client.GetStreamAsync(_url + "/shifts");
            var res = await JsonSerializer.DeserializeAsync<List<ShiftRecord>>(stream);
            return res?.ToList();
        }
    }
    
    public async Task<HttpResponseMessage> DeleteShifts(Guid shiftId)
    {
        using (var client = new HttpClient())
        {
            var res = await client.DeleteAsync(_url + "/shifts/" + shiftId);
            res.EnsureSuccessStatusCode();
            return res;
        }
    }
}