using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CalculadoraMVC.Models;

namespace CalculadoraMVC.Controllers
{
    public class HomeController : Controller
    {
        private const string SessionKeyHistorial = "HistorialCalculadora";

        [HttpGet]
        public IActionResult Index()
        {
            var modelo = new Calculadora
            {
                Historial = ObtenerHistorial()
            };
            return View(modelo);
        }

        [HttpPost]
        public IActionResult Index(Calculadora modelo, string accion)
        {
            // Botón AC (All Clear): limpia campos y borra historial completo
            if (accion == "AC")
            {
                HttpContext.Session.Remove(SessionKeyHistorial);
                ModelState.Clear();
                return View(new Calculadora
                {
                    Numero1 = 0,
                    Numero2 = 0,    
                    Resultado = null,
                    MensajeError = null,
                    Historial = new List<string>()
                });
            }

            modelo.Historial = ObtenerHistorial();

            if (accion == "Calcular")
            {
                try
                {
                    double resultado = 0;
                    string simbolo = "";

                    switch (modelo.Operacion)
                    {
                        case "Sumar":
                            resultado = modelo.Sumar();
                            simbolo = "+";
                            break;
                        case "Restar":
                            resultado = modelo.Restar();
                            simbolo = "-";
                            break;
                        case "Multiplicar":
                            resultado = modelo.Multiplicar();
                            simbolo = "x";
                            break;
                        case "Dividir":
                            resultado = modelo.Dividir();
                            simbolo = "/";
                            break;
                    }

                    modelo.Resultado = resultado;

                    // Formato solicitado: 19:08:50 -> 4 x 3 = 12
                    string hora = DateTime.Now.ToString("HH:mm:ss");
                    string registro = $"{hora} -> {modelo.Numero1} {simbolo} {modelo.Numero2} = {resultado}";

                    modelo.Historial.Add(registro);
                    GuardarHistorial(modelo.Historial);
                }
                catch (DivideByZeroException ex)
                {
                    modelo.Resultado = null;
                    modelo.MensajeError = ex.Message; // "No se puede dividir entre cero."
                }
            }

            return View(modelo);
        }

        [HttpPost]
        public IActionResult ExportarCsv()
        {
            var historial = ObtenerHistorial();
            var sb = new StringBuilder();

            // Encabezado del CSV
            sb.AppendLine("Hora,Operacion");

            foreach (var item in historial)
            {
                var partes = item.Split(" -> ");
                if (partes.Length == 2)
                {
                    sb.AppendLine($"{partes[0]},\"{partes[1]}\"");
                }
                else
                {
                    sb.AppendLine($"\"\",\"{item}\"");
                }
            }

            byte[] archivoBytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return File(archivoBytes, "text/csv", "historial_calculadora.csv");
        }

        private List<string> ObtenerHistorial()
        {
            var json = HttpContext.Session.GetString(SessionKeyHistorial);
            if (string.IsNullOrEmpty(json))
            {
                return new List<string>();
            }
            return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
        }

        private void GuardarHistorial(List<string> historial)
        {
            var json = JsonSerializer.Serialize(historial);
            HttpContext.Session.SetString(SessionKeyHistorial, json);
        }
    }
}