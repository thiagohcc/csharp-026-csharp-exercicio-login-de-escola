using System.Text;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using SchoolLogin.Constants;
using SchoolLogin.Models;
using SchoolLogin.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;
using System;
using System.Threading.Tasks;

namespace SchoolLogin.Test;

public class TestHomeController : IClassFixture<WebApplicationFactory<Program>>
{   
    private readonly WebApplicationFactory<Program> _factory;
    
    public TestHomeController(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Theory(DisplayName = "Teste de endpoint que requer autorização com sucesso")]
    [InlineData("tulio.olivieri@betrybe.com", "Tulio123")]
    [InlineData("marina.novais@betrybe.com", "Marina123")]
    [InlineData("jaqueline.milsted@betrybe.com", "Jack123")]
    [InlineData("arthur.procopio@betrybe.com", "Arthur123")]
    public async Task TestHomePrivateSuccess(string email, string password)
    {
        throw new NotImplementedException();
    }

    [Theory(DisplayName = "Teste de endpoint que requer autorização com sucesso")]
    [InlineData("tulio.olivieri@betrybe.com", "tulio123")]
    [InlineData("marina.novais@betrybe.co", "Marina123")]
    [InlineData("jaqueline.milsted@betrybe.com", "Jack12")]
    [InlineData("arthurprocopio@betrybe.com", "Arhur123")]
    [InlineData("", "tulio123")]
    [InlineData("marina.novais@betrybe.co", "")]
    [InlineData("", "")]
    public async Task TestHomePrivateUnauthorizedFail(string email, string password)
    {
        throw new NotImplementedException();
    }

}
