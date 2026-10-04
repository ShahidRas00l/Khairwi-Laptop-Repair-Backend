using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Application.Features.Products.Dto;
using Advertisement.Application.Features.Transactions.Dto;
using Advertisement.Infrastructure.Persistence;
using ClosedXML.Excel;

namespace Advertisement.Web.Api.Services;

public static class ExcelGenerator
{
    public static MemoryStream GenerateSupplierInvoicesExcel(List<TransactionResponse> invoices, ApplicationDbContext dbContext)
    {
        var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Supplier Invoices");

        int row = 1;

        // Get all suppliers sorted by SortNumber
        var allSuppliers = dbContext.Suppliers
            .Where(s => s.DeletedTime == null)
            .OrderBy(s => s.SortNumber)
            .ToList();

        // Group transactions by supplier name
        var groupedTransactions = invoices
            .GroupBy(i => i.SupplierName)
            .ToDictionary(g => g.Key, g => g.ToList());

        // Keep track of total cells for summary
        var supplierTotals = new List<(string SupplierName, int SortNumber, string TotalCellAddress)>();

        // -----------------------------
        // LEFT SIDE: Detailed Invoices
        // -----------------------------
        foreach (var supplier in allSuppliers)
        {
            // Supplier name
            ws.Cell(row, 1).Value = supplier.Name;
            ws.Cell(row, 1).Style.Font.Bold = true;
            ws.Cell(row, 1).Style.Font.FontSize = 14;
            row++;

            // Headers
            ws.Cell(row, 1).Value = "Date";
            ws.Cell(row, 2).Value = "Invoice Number";
            ws.Cell(row, 3).Value = "Type";
            ws.Cell(row, 4).Value = "Amount(£)";

            ws.Range(row, 1, row, 4).Style.Font.Bold = true;
            ws.Range(row, 1, row, 4).Style.Fill.BackgroundColor = XLColor.YellowProcess;
            ws.Range(row, 1, row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            row++;

            int firstInvoiceRow = row;

            // Data - check if supplier has transactions
            if (groupedTransactions.TryGetValue(supplier.Name, out var transactions))
            {
                foreach (var invoice in transactions)
                {
                    ws.Cell(row, 1).Value = invoice.Date.ToString("dd/MM/yyyy");
                    ws.Cell(row, 2).Value = invoice.ReferenceNumber;
                    ws.Cell(row, 3).Value = invoice.Type.ToString(); // Display Expense or Refund
                    ws.Cell(row, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    // Apply color coding for type
                    if (invoice.Type == Advertisement.Domain.Enums.TransactionType.Refund)
                    {
                        ws.Cell(row, 3).Style.Font.FontColor = XLColor.Red;
                        // Make refund amounts negative so they subtract from total
                        ws.Cell(row, 4).Value = -invoice.Amount;
                    }
                    else
                    {
                        ws.Cell(row, 3).Style.Font.FontColor = XLColor.Green;
                        ws.Cell(row, 4).Value = invoice.Amount;
                    }

                    ws.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00";
                    row++;
                }
            }

            row += 12;

            int lastInvoiceRow = row - 1;

            // Total row
            ws.Cell(row, 3).Value = "Total Purchase";
            ws.Cell(row, 3).Style.Font.Bold = true;

            // ✅ Use SUM formula for supplier total
            ws.Cell(row, 4).FormulaA1 = $"=SUM(D{firstInvoiceRow}:D{lastInvoiceRow})";
            ws.Cell(row, 4).Style.Font.Bold = true;
            ws.Cell(row, 4).Style.NumberFormat.Format = "£#,##0.00";
            ws.Range(row, 1, row, 4).Style.Fill.BackgroundColor = XLColor.YellowProcess;

            // Save total cell address for summary
            supplierTotals.Add((supplier.Name, supplier.SortNumber, ws.Cell(row, 4).Address.ToString()));

            row += 2; // Space before next supplier
        }

        // -----------------------------
        // RIGHT SIDE: Summary
        // -----------------------------
        int summaryCol = 6; // start summary at column F (moved right by one column)
        int summaryRow = 1;

        // Title Row
        ws.Cell(summaryRow, summaryCol).Value = $"Full Summary of {allSuppliers.Count}";
        ws.Range(summaryRow, summaryCol, summaryRow, summaryCol + 2).Merge();
        ws.Cell(summaryRow, summaryCol).Style.Font.Bold = true;
        ws.Cell(summaryRow, summaryCol).Style.Font.FontSize = 14;
        ws.Cell(summaryRow, summaryCol).Style.Fill.BackgroundColor = XLColor.Orange;
        ws.Cell(summaryRow, summaryCol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        summaryRow++;

        // Header Row
        ws.Cell(summaryRow, summaryCol).Value = "NO";
        ws.Cell(summaryRow, summaryCol + 1).Value = "Supplier's Name";
        ws.Cell(summaryRow, summaryCol + 2).Value = "Amount(£)";
        ws.Range(summaryRow, summaryCol, summaryRow, summaryCol + 2).Style.Font.Bold = true;
        ws.Range(summaryRow, summaryCol, summaryRow, summaryCol + 2).Style.Fill.BackgroundColor = XLColor.Orange;
        ws.Range(summaryRow, summaryCol, summaryRow, summaryCol + 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        summaryRow++;

        // Data Rows (link to left-side totals)
        int counter = 1;
        foreach (var total in supplierTotals.OrderBy(t => t.SortNumber))
        {
            ws.Cell(summaryRow, summaryCol).Value = counter;
            ws.Cell(summaryRow, summaryCol + 1).Value = total.SupplierName;

            // ✅ Link summary total to left-side total cell
            ws.Cell(summaryRow, summaryCol + 2).FormulaA1 = $"={total.TotalCellAddress}";
            ws.Cell(summaryRow, summaryCol + 2).Style.NumberFormat.Format = "#,##0.00";

            summaryRow++;
            counter++;
        }

        summaryRow += 12;
        // Grand Total
        ws.Cell(summaryRow, summaryCol + 1).Value = "Grand Total";
        ws.Cell(summaryRow, summaryCol + 1).Style.Font.Bold = true;
        ws.Cell(summaryRow, summaryCol + 1).Style.Font.FontColor = XLColor.Red;

        // ✅ Formula to sum supplier totals (summary side)
        ws.Cell(summaryRow, summaryCol + 2).FormulaA1 =
            $"=SUM({ws.Cell(3, summaryCol + 2).Address}:{ws.Cell(summaryRow - 1, summaryCol + 2).Address})";
        ws.Cell(summaryRow, summaryCol + 2).Style.Font.Bold = true;
        ws.Cell(summaryRow, summaryCol + 2).Style.NumberFormat.Format = "£#,##0.00";
        ws.Cell(summaryRow, summaryCol + 2).Style.Font.FontColor = XLColor.Red;

        ws.Range(summaryRow, summaryCol, summaryRow, summaryCol + 2).Style.Fill.BackgroundColor = XLColor.LightGray;

        // Adjust column widths
        ws.Columns().AdjustToContents();

        var stream = new MemoryStream();
        wb.SaveAs(stream);
        stream.Position = 0;
        return stream;
    }

    public static MemoryStream GenerateProductsExcel(List<ProductResponse> products)
    {
        var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Products");

        int row = 1;

        // Title Row
        ws.Cell(row, 1).Value = "Products List";
        ws.Range(row, 1, row, 8).Merge(); // Merge first 8 columns for title
        ws.Cell(row, 1).Style.Font.Bold = true;
        ws.Cell(row, 1).Style.Font.FontSize = 16;
        ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell(row, 1).Style.Fill.BackgroundColor = XLColor.LightBlue;
        row += 2;

        // Header Row
        ws.Cell(row, 1).Value = "Sr.No";
        ws.Cell(row, 2).Value = "Name";
        ws.Cell(row, 3).Value = "Model Number";
        ws.Cell(row, 4).Value = "Description";
        ws.Cell(row, 5).Value = "Purchased Price";
        ws.Cell(row, 6).Value = "Selling Price";
        ws.Cell(row, 7).Value = "Profit";
        ws.Cell(row, 8).Value = "Discount";
        ws.Cell(row, 9).Value = "IMEI 1";
        ws.Cell(row, 10).Value = "IMEI 2";
        ws.Cell(row, 11).Value = "RAM";
        ws.Cell(row, 12).Value = "Storage Capacity";
        ws.Cell(row, 13).Value = "Warranty";
        ws.Cell(row, 14).Value = "Color";
        ws.Cell(row, 15).Value = "Status";
        ws.Cell(row, 16).Value = "Stock";
        ws.Cell(row, 17).Value = "Supplier Name";
        ws.Cell(row, 18).Value = "Brand Name";
        ws.Cell(row, 19).Value = "Category Name";
        ws.Cell(row, 20).Value = "Case Type";
        ws.Cell(row, 21).Value = "Case Series";

        ws.Range(row, 1, row, 21).Style.Font.Bold = true;
        ws.Range(row, 1, row, 21).Style.Fill.BackgroundColor = XLColor.YellowProcess;
        ws.Range(row, 1, row, 21).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        row++;

        // Data Rows
        int srNo = 1;
        foreach (var product in products)
        {
            ws.Cell(row, 1).Value = srNo;
            ws.Cell(row, 2).Value = product.Name;
            ws.Cell(row, 3).Value = product.ModelNumber;
            ws.Cell(row, 4).Value = product.Description;
            ws.Cell(row, 5).Value = product.PurchasedPrice;
            ws.Cell(row, 5).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(row, 6).Value = product.SellingPrice;
            ws.Cell(row, 6).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(row, 7).Value = product.Profit;
            ws.Cell(row, 7).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(row, 8).Value = product.Discount;
            ws.Cell(row, 8).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(row, 9).Value = product.Imei1;
            ws.Cell(row, 10).Value = product.Imei2;
            ws.Cell(row, 11).Value = product.Ram;
            ws.Cell(row, 12).Value = product.StorageCapacity;
            ws.Cell(row, 13).Value = product.Warranty;
            ws.Cell(row, 14).Value = product.Color;
            ws.Cell(row, 15).Value = product.Status == 1 ? "Active" : "Inactive";
            ws.Cell(row, 16).Value = product.Stock;
            ws.Cell(row, 17).Value = product.SupplierName;
            ws.Cell(row, 18).Value = product.BrandName;
            ws.Cell(row, 19).Value = product.CategoryName;
            ws.Cell(row, 20).Value = product.CaseTypeName;
            ws.Cell(row, 21).Value = product.CaseSeriesName;

            row++;
            srNo++;
        }

        // Adjust column widths
        ws.Columns().AdjustToContents();

        var stream = new MemoryStream();
        wb.SaveAs(stream);
        stream.Position = 0;
        return stream;
    }

    public static MemoryStream GenerateCustomerDevicesExcel(List<CustomerDeviceResponse> devices)
    {
        var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Customer Devices");

        int row = 1;

        // Title Row
        ws.Cell(row, 1).Value = "Customer Devices List";
        ws.Range(row, 1, row, 12).Merge();
        ws.Cell(row, 1).Style.Font.Bold = true;
        ws.Cell(row, 1).Style.Font.FontSize = 16;
        ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell(row, 1).Style.Fill.BackgroundColor = XLColor.LightBlue;
        row += 2;

        // Header Row
        ws.Cell(row, 1).Value = "Sr.No";
        ws.Cell(row, 2).Value = "Number";
        ws.Cell(row, 3).Value = "Device Name";
        ws.Cell(row, 4).Value = "Model";
        ws.Cell(row, 5).Value = "IMEI";
        ws.Cell(row, 6).Value = "Device Type";
        ws.Cell(row, 7).Value = "Status";
        ws.Cell(row, 8).Value = "Priority";
        ws.Cell(row, 9).Value = "Customer Name";
        ws.Cell(row, 10).Value = "Customer Phone";
        ws.Cell(row, 11).Value = "Quoted Price(£)";
        ws.Cell(row, 12).Value = "Lab Cost(£)";
        ws.Cell(row, 13).Value = "Discount(£)";
        ws.Cell(row, 14).Value = "Issue Description";
        ws.Cell(row, 15).Value = "Est. Completion Date";
        ws.Cell(row, 16).Value = "Created Date";

        ws.Range(row, 1, row, 16).Style.Font.Bold = true;
        ws.Range(row, 1, row, 16).Style.Fill.BackgroundColor = XLColor.YellowProcess;
        ws.Range(row, 1, row, 16).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        row++;

        // Data Rows
        int srNo = 1;
        foreach (var device in devices)
        {
            ws.Cell(row, 1).Value = srNo;
            ws.Cell(row, 2).Value = device.Number;
            ws.Cell(row, 3).Value = device.Name;
            ws.Cell(row, 4).Value = device.Model;
            ws.Cell(row, 5).Value = device.Imei;
            ws.Cell(row, 6).Value = device.DeviceTypeText;
            ws.Cell(row, 7).Value = device.StatusText;
            ws.Cell(row, 8).Value = device.PriorityText;
            ws.Cell(row, 9).Value = device.CustomerName;
            ws.Cell(row, 10).Value = device.CustomerPhone;
            ws.Cell(row, 11).Value = device.QuotedPrice;
            ws.Cell(row, 11).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(row, 12).Value = device.LabCost;
            ws.Cell(row, 12).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(row, 13).Value = device.Discount;
            ws.Cell(row, 13).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(row, 14).Value = device.IssueDescription;
            ws.Cell(row, 15).Value = device.EstimatedCompletionDate.HasValue
                ? device.EstimatedCompletionDate.Value.ToString("dd/MM/yyyy")
                : string.Empty;
            ws.Cell(row, 16).Value = device.CreatedTime.ToString("dd/MM/yyyy");

            row++;
            srNo++;
        }

        // Adjust column widths
        ws.Columns().AdjustToContents();

        var stream = new MemoryStream();
        wb.SaveAs(stream);
        stream.Position = 0;
        return stream;
    }
}

