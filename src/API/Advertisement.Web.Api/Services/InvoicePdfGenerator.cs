using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Features.Purchases.Dto;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;

namespace Advertisement.Web.Api.Services
{
    public static class InvoicePdf
    {
        public static PdfDocument GenerateInvoice(string filePath, OrderDetailsResponse result)
        {
            // Company info
            var companyAddress = "123 Main Street, City";
            var companyPhone = "+92 3399991033";
            var companyEmail = "support@trivx.com";
            var companyWebsite = "www.trivx.co";

            var invoiceNumber = result.Number;
            var invoiceDate = result.CreationTime.ToString("dd MMM yyyy");
            var invoiceIssueDate = result.CreationTime.ToString("dd MMM yyyy");

            var items = result.Items;

            var document = new PdfDocument();
            var page = document.AddPage();
            var gfx = XGraphics.FromPdfPage(page);

            var fontTitle = new XFont("Arial", 20, XFontStyle.Bold);
            var fontSubtitle = new XFont("Arial", 14, XFontStyle.Bold);
            var fontRegular = new XFont("Arial", 11, XFontStyle.Regular);
            var fontBold = new XFont("Arial", 11, XFontStyle.Bold);
            var fontSmall = new XFont("Arial", 9, XFontStyle.Regular);

            double margin = 40;
            double yPoint = margin;

            var primaryColor = XColor.FromArgb(0xD6, 0x4D, 0x1F);
            var primaryBrush = new XSolidBrush(primaryColor);

            double leftX = margin;
            double rightX = page.Width / 2;
            rightX = rightX + (rightX / 2);

            // Table Headers
            double tableWidth = page.Width - margin * 2;
            double descWidth = 220;
            double qtyWidth = 60;
            double unitPriceWidth = 100;
            double totalWidth = 100;

            string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "logo.png");
            XImage logo = XImage.FromFile(imagePath);

            double logoWidth = 100;
            double logoHeight = logo.PixelHeight * logoWidth / logo.PixelWidth;

            // Adjust to fit page if needed
            if (yPoint + logoHeight > page.Height - margin)
            {
                logoHeight = page.Height - margin - yPoint;
                logoWidth = logo.PixelWidth * logoHeight / logo.PixelHeight;
            }

            // Draw
            gfx.DrawImage(logo, leftX, yPoint, logoWidth, logoHeight);
            gfx.DrawString("INVOICE", new XFont("Arial", 20, XFontStyle.Bold), primaryBrush, new XRect(rightX + 20, yPoint, page.Width - margin * 2, 0), XStringFormats.TopLeft);
            // Update yPoint
            yPoint += 30;


            gfx.DrawString(companyAddress, fontRegular, XBrushes.Black, new XRect(leftX, yPoint, page.Width - margin * 2, 0), XStringFormats.TopLeft);
            gfx.DrawString($"Invoice #: {invoiceNumber}", fontBold, XBrushes.Black, new XRect(rightX, yPoint, page.Width - rightX - margin, 0), XStringFormats.TopRight);
            yPoint += 15;

            gfx.DrawString($"Phone: {companyPhone}", fontRegular, XBrushes.Black, new XRect(leftX, yPoint, page.Width - margin * 2, 0), XStringFormats.TopLeft);
            gfx.DrawString($"Date: {invoiceIssueDate}", fontRegular, XBrushes.Black, new XRect(rightX, yPoint, page.Width - rightX - margin, 0), XStringFormats.TopRight);
            yPoint += 15;
            gfx.DrawString($"Email: {companyEmail} | {companyWebsite}", fontRegular, XBrushes.Black, new XRect(leftX, yPoint, page.Width - margin * 2, 0), XStringFormats.TopLeft);
            gfx.DrawString($"Due Date: {invoiceDate}", fontRegular, XBrushes.Black, new XRect(rightX, yPoint, page.Width - rightX - margin, 0), XStringFormats.TopRight);
            yPoint += 30;

            gfx.DrawLine(XPens.Black, margin, yPoint, margin + tableWidth, yPoint);

            yPoint += 30;


            gfx.DrawRectangle(XPens.Transparent, new XSolidBrush(primaryColor), margin, yPoint, tableWidth, 25);
            gfx.DrawString("Description", fontBold, XBrushes.White, new XRect(margin + 5, yPoint + 5, descWidth, 0), XStringFormats.TopLeft);
            gfx.DrawString("Qty", fontBold, XBrushes.White, new XRect(margin + descWidth + 44, yPoint + 5, qtyWidth, 0), XStringFormats.TopLeft);
            gfx.DrawString("Unit Price", fontBold, XBrushes.White, new XRect(margin + descWidth + qtyWidth + 55, yPoint + 5, unitPriceWidth, 0), XStringFormats.TopLeft);
            gfx.DrawString("Total", fontBold, XBrushes.White, new XRect(margin + descWidth + qtyWidth + unitPriceWidth + 60, yPoint + 5, totalWidth, 0), XStringFormats.TopLeft);
            yPoint += 25;

            decimal grandTotal = 0;
            bool alternate = false;

            foreach (var item in items)
            {
                gfx.DrawString(item.Name, fontRegular, XBrushes.Black, new XRect(margin + 5, yPoint + 5, descWidth - 10, 0), XStringFormats.TopLeft);
                gfx.DrawString(item.Quantity.ToString(), fontRegular, XBrushes.Black, new XRect(margin + descWidth + 5, yPoint + 5, qtyWidth - 10, 0), XStringFormats.TopRight);
                gfx.DrawString($"${item.SellPrice:F2}", fontRegular, XBrushes.Black, new XRect(margin + descWidth + qtyWidth + 5, yPoint + 5, unitPriceWidth - 10, 0), XStringFormats.TopRight);
                gfx.DrawString($"${item.TotalPrice:F2}", fontRegular, XBrushes.Black, new XRect(margin + descWidth + qtyWidth + unitPriceWidth + 5, yPoint + 5, totalWidth - 10, 0), XStringFormats.TopRight);

                grandTotal += item.TotalPrice;
                yPoint += 25;
                alternate = !alternate;
            }

            gfx.DrawLine(XPens.Black, margin, yPoint, margin + tableWidth, yPoint);

            // Grand Total Row
            yPoint += 5;
            gfx.DrawString("Grand Total:", fontBold, XBrushes.Black, new XRect(margin + descWidth + qtyWidth + 5, yPoint, unitPriceWidth - 10, 0), XStringFormats.TopRight);
            gfx.DrawString($"${grandTotal:F2}", fontBold, primaryBrush, new XRect(margin + descWidth + qtyWidth + unitPriceWidth + 5, yPoint, totalWidth - 10, 0), XStringFormats.TopRight);
            yPoint += 40;

            // Terms & Notes Title
            gfx.DrawString("NOTES & TERMS:", fontBold, XBrushes.Black, new XRect(margin, yPoint, tableWidth, 0), XStringFormats.TopLeft);
            yPoint += 20;

            var terms = new[]
            {
                "• Payment terms: 50% upfront, 50% upon completion",
                "• Project timeline may vary based on client feedback cycles",
                "• Additional features beyond scope will be quoted separately",
                "• All source code and designs will be delivered upon final payment"
            };

            foreach (var term in terms)
            {
                gfx.DrawString(term, fontRegular, XBrushes.Black, new XRect(margin, yPoint, tableWidth, 0), XStringFormats.TopLeft);
                yPoint += 15;
            }

            yPoint += 30;

            // Thank You Note
            gfx.DrawRectangle(XPens.Gray, XBrushes.LightGray, margin, yPoint, tableWidth, 40);
            gfx.DrawString("Thank you for your business!", fontBold, XBrushes.Black, new XRect(margin + 5, yPoint + 10, tableWidth - 10, 0), XStringFormats.TopLeft);

            // Footer
            gfx.DrawString($"Generated on {DateTime.Now:dd MMM yyyy HH:mm}", fontSmall, XBrushes.Gray, new XRect(margin, page.Height - margin + 10, tableWidth, 0), XStringFormats.TopLeft);

            // Save
            using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                document.Save(stream);
            }

            return document;
        }
        public static PdfDocument GetPurchasePdf(string filePath, PurchaseListResponse result)
        {
            var document = new PdfDocument();
            var page = document.AddPage();
            var gfx = XGraphics.FromPdfPage(page);

            // Keep one simple font for everything
            var font = new XFont("Arial", 10, XFontStyle.Regular);
            var fontBold = new XFont("Arial", 10, XFontStyle.Bold);

            double margin = 40;
            double yPoint = margin;
            double pageWidth = page.Width - margin * 2;

            // Header
            gfx.DrawString("SELL & REPAIR", fontBold, XBrushes.Black,
                new XRect(0, yPoint, page.Width, 0), XStringFormats.TopCenter);
            yPoint += 20;
            gfx.DrawString("45 Montague Street, Worthing, BN11 3BN", font, XBrushes.Black,
                new XRect(0, yPoint, page.Width, 0), XStringFormats.TopCenter);
            yPoint += 30;

            // Seller Information
            gfx.DrawString("Seller Information", fontBold, XBrushes.Black,
                new XRect(margin, yPoint, pageWidth, 0), XStringFormats.TopLeft);
            yPoint += 20;

            gfx.DrawString($"Seller's Name: {result.SellerName}", font, XBrushes.Black, new XRect(margin, yPoint, pageWidth, 0), XStringFormats.TopLeft);
            gfx.DrawString($"Date of Birth: {result.DateOfBirth:yyyy-MM-dd}", font, XBrushes.Black, new XRect(margin + 300, yPoint, pageWidth, 0), XStringFormats.TopLeft);
            yPoint += 15;
            gfx.DrawString($"Address: {result.Address}", font, XBrushes.Black, new XRect(margin, yPoint, pageWidth, 0), XStringFormats.TopLeft);
            yPoint += 15;
            gfx.DrawString($"Postcode: {result.Postcode}", font, XBrushes.Black, new XRect(margin, yPoint, pageWidth, 0), XStringFormats.TopLeft);
            gfx.DrawString($"Contact Number 1: {result.ContactNumber1}", font, XBrushes.Black, new XRect(margin + 200, yPoint, pageWidth, 0), XStringFormats.TopLeft);
            gfx.DrawString($"Contact Number 2: {result.ContactNumber2}", font, XBrushes.Black, new XRect(margin + 400, yPoint, pageWidth, 0), XStringFormats.TopLeft);
            yPoint += 30;

            // Declaration
            gfx.DrawRectangle(XPens.Gray, XBrushes.WhiteSmoke, margin, yPoint, pageWidth, 40);
            gfx.DrawString("The items listed below are my property. Duties and taxes have been paid on them. I have full right to dispose of them. I understand that if I make a false declaration, I could be liable to prosecution under the Fraud Act 2006.",
                font, XBrushes.Black, new XRect(margin + 5, yPoint + 5, pageWidth - 10, 30), XStringFormats.TopLeft);
            yPoint += 50;

            // Item Details
            gfx.DrawString("Item Details", fontBold, XBrushes.Black, new XRect(margin, yPoint, pageWidth, 0), XStringFormats.TopLeft);
            yPoint += 20;

            gfx.DrawString($"Make: {result.ItemMake}", font, XBrushes.Black, new XRect(margin, yPoint, 150, 0), XStringFormats.TopLeft);
            gfx.DrawString($"Model: {result.ItemModel}", font, XBrushes.Black, new XRect(margin + 150, yPoint, 150, 0), XStringFormats.TopLeft);
            gfx.DrawString($"Colour: {result.ItemColour}", font, XBrushes.Black, new XRect(margin + 300, yPoint, 150, 0), XStringFormats.TopLeft);
            gfx.DrawString($"Network: {result.ItemNetwork}", font, XBrushes.Black, new XRect(margin + 450, yPoint, 150, 0), XStringFormats.TopLeft);
            yPoint += 15;
            gfx.DrawString($"IMEI or Serial: {result.ImeiOrSerial}", font, XBrushes.Black, new XRect(margin, yPoint, 200, 0), XStringFormats.TopLeft);
            gfx.DrawString($"Password: {result.Password}", font, XBrushes.Black, new XRect(margin + 250, yPoint, 150, 0), XStringFormats.TopLeft);
            yPoint += 15;
            gfx.DrawString($"Description: {result.ItemDescription}", font, XBrushes.Black, new XRect(margin, yPoint, pageWidth, 0), XStringFormats.TopLeft);
            yPoint += 30;

            // Transaction Details
            gfx.DrawString("Transaction Details", fontBold, XBrushes.Black, new XRect(margin, yPoint, pageWidth, 0), XStringFormats.TopLeft);
            yPoint += 20;

            gfx.DrawString($"Transaction Date: {result.TransactionDate:yyyy-MM-dd}", font, XBrushes.Black, new XRect(margin, yPoint, 250, 0), XStringFormats.TopLeft);
            gfx.DrawString($"Amount Paid (£): £ {result.AmountPaid}", font, XBrushes.Black, new XRect(margin + 250, yPoint, 250, 0), XStringFormats.TopLeft);
            yPoint += 15;

            gfx.DrawString($"Seller Signature:", font, XBrushes.Black, new XRect(margin, yPoint, 200, 0), XStringFormats.TopLeft);

            // Render Seller Signature as Image if present
            if (!string.IsNullOrEmpty(result.SellerSignature))
            {
                byte[] sellerSigBytes = Convert.FromBase64String(result.SellerSignature);
                using (var ms = new MemoryStream(sellerSigBytes))
                {
                    XImage sellerSignature = XImage.FromStream(() => new MemoryStream(sellerSigBytes));
                    gfx.DrawImage(sellerSignature, margin + 100, yPoint - 10, 100, 40);
                }
            }


            gfx.DrawString($"Date: {result.TransactionDate:yyyy-MM-dd}", font, XBrushes.Black, new XRect(margin + 250, yPoint, 200, 0), XStringFormats.TopLeft);
            gfx.DrawString($"Time: {result.Time}", font, XBrushes.Black, new XRect(margin + 400, yPoint, 200, 0), XStringFormats.TopLeft);
            yPoint += 40;

            // Buyer Details
            gfx.DrawString("Buyer Details", fontBold, XBrushes.Black, new XRect(margin, yPoint, pageWidth, 0), XStringFormats.TopLeft);
            yPoint += 20;

            gfx.DrawString($"Served by: {result.ServedBy}", font, XBrushes.Black, new XRect(margin, yPoint, 250, 0), XStringFormats.TopLeft);
            gfx.DrawString("Buyer Signature:", font, XBrushes.Black, new XRect(margin + 250, yPoint, 250, 0), XStringFormats.TopLeft);

            // Render Buyer Signature as Image if present
            if (!string.IsNullOrEmpty(result.BuyerSignature))
            {
                byte[] buyerSigBytes = Convert.FromBase64String(result.BuyerSignature);
                using (var ms = new MemoryStream(buyerSigBytes))
                {
                    XImage buyerSignature = XImage.FromStream(() => new MemoryStream(buyerSigBytes));
                    gfx.DrawImage(buyerSignature, margin + 350, yPoint - 10, 100, 40);
                }
            }


            yPoint += 50;

            // Footer
            gfx.DrawString($"Generated on {DateTime.Now:dd MMM yyyy HH:mm}", new XFont("Arial", 8), XBrushes.Gray,
                new XRect(margin, page.Height - margin, pageWidth, 0), XStringFormats.TopLeft);

            // Save
            using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                document.Save(stream);
            }

            return document;
        }
    }
}
