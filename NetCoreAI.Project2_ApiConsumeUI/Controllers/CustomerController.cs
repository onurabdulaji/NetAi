using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;
using NetCoreAI.Project2_ApiConsumeUI.Dtos;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace NetCoreAI.Project2_ApiConsumeUI.Controllers;

public class CustomerController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public CustomerController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> CustomerList()
    {
        var client = _httpClientFactory.CreateClient();
        var responseMessage = await client.GetAsync("https://localhost:7085/api/Customers");
        if (responseMessage.IsSuccessStatusCode)
        {
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<ResultCustomerDto>>(jsonData);
            return View(values);
        }
        return View();
    }

    [HttpGet]
    public IActionResult CreateCustomer()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateCustomer(CreateCustomerDto createCustomerDto)
    {
        var client = _httpClientFactory.CreateClient();
        var jsonData = JsonConvert.SerializeObject(createCustomerDto);
        var stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
        var responseMessage = await client.PostAsync("https://localhost:7085/api/Customers", stringContent);

        if(responseMessage.IsSuccessStatusCode)
        {
            return RedirectToAction("CustomerList");
        }

        return View();
    }

    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var client = _httpClientFactory.CreateClient();
        var responseMessage = await client.DeleteAsync("https://localhost:7085/api/Customers?id=" + id);
        if (responseMessage.IsSuccessStatusCode)
        {
            return RedirectToAction("CustomerList");
        }
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> UpdateCustomer(int id)
    {
        var client = _httpClientFactory.CreateClient();
        var responseMessage = await client.GetAsync("https://localhost:7085/api/Customers/GetCustomer?id=" + id);
        if (responseMessage.IsSuccessStatusCode)
        {
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<UpdateCustomerDto>(jsonData);
            return View(values);
        }
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> UpdateCustomer(UpdateCustomerDto updateCustomerDto)
    {
        var client = _httpClientFactory.CreateClient();
        var jsonData = JsonConvert.SerializeObject(updateCustomerDto);
        var stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
        var responseMessage = await client.PutAsync("https://localhost:7085/api/Customers", stringContent);
        if (responseMessage.IsSuccessStatusCode)
        {
            return RedirectToAction("CustomerList");
        }
        return View();
    }
}
