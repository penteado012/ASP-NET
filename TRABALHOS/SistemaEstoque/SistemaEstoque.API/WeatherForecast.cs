namespace SistemaEstoque.API
{
    //Matheus Penteado - CB3031501
    //Davi Leite Coelho - CB303142x
    public class WeatherForecast
    {
        public DateOnly Date { get; set; }

        public int TemperatureC { get; set; }

        public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);

        public string? Summary { get; set; }
    }
}
