using System;
using System.Net.Http;
using System.Text;

namespace Api.Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var httpClient = new HttpClient();
            var rutaEspecies = "api/Especies";

            httpClient.BaseAddress = new Uri("https://localhost:7071/");

            // Lectura de datos
            var response = httpClient.GetAsync(rutaEspecies).Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var especies = Newtonsoft.Json.JsonConvert.DeserializeObject<
                ZooLOgico.Modelo.ApiResult<List<ZooLOgico.Modelo.Especie>>>(json);

            Console.WriteLine("Listado inicial de especies:");
            Console.WriteLine(json);


            // Inserción de datos
            var nuevaEspecie = new ZooLOgico.Modelo.Especie()
            {
                Id = 0,
                NombreComun = "Lobo Gris"
            };

            var especieJson = Newtonsoft.Json.JsonConvert.SerializeObject(nuevaEspecie);
            var content = new StringContent(especieJson, Encoding.UTF8, "application/json");

            response = httpClient.PostAsync(rutaEspecies, content).Result;
            json = response.Content.ReadAsStringAsync().Result;

            var especieCreada = Newtonsoft.Json.JsonConvert.DeserializeObject<
                ZooLOgico.Modelo.ApiResult<ZooLOgico.Modelo.Especie>>(json);

            Console.WriteLine("Especie creada:");
            Console.WriteLine(json);


            // Actualización
            especieCreada.Data.NombreComun = "Lobo Gris Actualizado";
            especieJson = Newtonsoft.Json.JsonConvert.SerializeObject(especieCreada.Data);
            content = new StringContent(especieJson, Encoding.UTF8, "application/json");

            response = httpClient.PutAsync($"{rutaEspecies}/{especieCreada.Data.Id}", content).Result;
            json = response.Content.ReadAsStringAsync().Result;

            var especieActualizada = Newtonsoft.Json.JsonConvert.DeserializeObject<
                ZooLOgico.Modelo.ApiResult<ZooLOgico.Modelo.Especie>>(json);

            Console.WriteLine("Especie actualizada:");
            Console.WriteLine(json);


            // Eliminación
            response = httpClient.DeleteAsync($"{rutaEspecies}/{especieCreada.Data.Id}").Result;
            json = response.Content.ReadAsStringAsync().Result;

            var especieEliminada = Newtonsoft.Json.JsonConvert.DeserializeObject<
                ZooLOgico.Modelo.ApiResult<ZooLOgico.Modelo.Especie>>(json);

            Console.WriteLine("Especie eliminada:");
            Console.WriteLine(json);

            Console.ReadLine();
        }
    }
}
