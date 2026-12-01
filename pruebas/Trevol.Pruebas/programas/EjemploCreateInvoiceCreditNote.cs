// Generado por sdks/herramientas/fragmentos.mjs: el fragmento de la documentación, apuntando a Prism. No editar.
using System;
using System.Threading.Tasks;
using Trevol;
using Trevol.Generado.Model;

namespace Trevol.Pruebas.Programas { public static class EjemploCreateInvoiceCreditNote
{
    public static async Task Ejecutar()
    {
        var trevol = new TrevolClient(Environment.GetEnvironmentVariable("TREVOL_API_KEY"), new TrevolClientOptions { BaseUrl = Environment.GetEnvironmentVariable("TREVOL_PRISM_URL")!, MaxRetries = 0 }); // tvl_test_… → trevol.Environment == TrevolEnvironment.Test

        var entrada = TrevolJson.Deserialize<InvoiceCreditNoteInput>("""
            {
              "external_id": "DEV-2026-000045",
              "lines": [
                {
                  "line": 1,
                  "quantity": "1"
                }
              ],
              "description": "Una unidad llegó dañada"
            }
            """);
        var resultado = await trevol.Invoices.CreateInvoiceCreditNoteAsync(
            id: "inv_3f0c1a2b3f0c1a2b3f0c1a2b3f0c1a2b",
            invoiceCreditNoteInput: entrada
            // , idempotencyKey: "VENTA-2026-000123" // opcional: si falta, el SDK pone una y la repite en los reintentos
        );
        Console.WriteLine(TrevolJson.Serialize(resultado));
    }
} }
