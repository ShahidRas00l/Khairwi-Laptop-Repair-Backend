using Advertisement.Application.Features.Orders.Queries.Get;
using Advertisement.Application.Features.Purchases.Queries.Get;
using Advertisement.Infrastructure.Persistence;
using Advertisement.Web.Api.Dtos;
using Advertisement.Web.Api.Services;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/Pdf")]
public class PdfController(ISender sender, ApplicationDbContext dbContext) : ControllerBase
{
    [HttpGet("Invoice")]
    public async Task<IActionResult> GenerateCalculatorPdf([FromQuery] string number)
    {
        var result = await sender.Send(new GetOrderQuery(number));
        // Generate your PdfDocument
        var pdfDocument = InvoicePdf.GenerateInvoice("Invoice.pdf", result.Result);

        // Create a memory stream
        using (var stream = new MemoryStream())
        {
            // Save PDF to stream
            pdfDocument.Save(stream, false); // 'false' = don't close the stream after saving

            // Reset stream position to beginning
            stream.Position = 0;

            // Return as file
            return File(stream.ToArray(), "application/pdf", $"Invoice_{result.Result.Number}.pdf");
        }
    }

    [HttpGet("Purchase/{id}")]
    public async Task<IActionResult> DownLoadPurchase(int id)
    {
        var result = await sender.Send(new GetPurchaseQuery(id));
        // Generate your PdfDocument
        var pdfDocument = InvoicePdf.GetPurchasePdf("Purchase.pdf", result.Result);

        // Create a memory stream
        using (var stream = new MemoryStream())
        {
            // Save PDF to stream
            pdfDocument.Save(stream, false); // 'false' = don't close the stream after saving

            // Reset stream position to beginning
            stream.Position = 0;

            // Return as file
            return File(stream.ToArray(), "application/pdf", $"purchase.pdf");
        }
    }

    [AllowAnonymous]
    [HttpPost("ImportJsonFile")]
    public async Task<IActionResult> ImportJsonFile([FromForm] IFormFile file, [FromForm] int storeId)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file uploaded.");
        }
        using (var stream = new MemoryStream())
        {
            await file.CopyToAsync(stream);
            stream.Position = 0;
            // Process the JSON file as needed
            // For example, you can read the content and deserialize it
            using (var reader = new StreamReader(stream))
            {
                var jsonContent = await reader.ReadToEndAsync();
                // Deserialize and process the JSON content here
                try
                {
                    // Deserialize JSON into a list of Product
                    var products = JsonSerializer.Deserialize<List<ProductImportDto>>(jsonContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (products == null || products.Count == 0)
                    {
                        return BadRequest("No products found in the uploaded file.");
                    }

                    await ImportDataService.ImoportProducts(products, dbContext, storeId);

                    return Ok(new
                    {
                        Message = "File imported successfully.",
                        ProductCount = products.Count
                    });
                }
                catch (JsonException ex)
                {
                    return BadRequest($"Invalid JSON format: {ex.Message}");
                }
            }
        }
    }
}

