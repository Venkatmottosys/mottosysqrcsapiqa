using ContentStorageService.Models;
using ContentStorageService.Service;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace ContentStorageService.Repository
{
    public class PDFGeneratorRepository : IPDFGeneratorService
    {
        private readonly ILogger<PDFGeneratorRepository> _logger;

        public PDFGeneratorRepository(ILogger<PDFGeneratorRepository> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<List<byte[]>> GeneratePDFsFromHtml(List<string> htmlContents, string labelSize)
        {
            var pdfContents = new List<byte[]>();

            try
            {
                // Download Chromium if not already downloaded
                //var browserFetcherOptions = new BrowserFetcherOptions
                //{
                //    Path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ChromiumCache"),
                //    Platform = Platform.Win64 // Make sure to set platform!
                //};

                //var browserFetcher = new BrowserFetcher(browserFetcherOptions);

                //// For PuppeteerSharp 6.0.0, we don't need to specify revision explicitly
                //Console.WriteLine("Downloading Chromium browser...");
                //await browserFetcher.DownloadAsync();
                //var executablePath = browserFetcher.GetExecutablePath();
                //Console.WriteLine($"Chromium downloaded to: {executablePath}");

                //// Launch browser with appropriate options for v6.0.0
                //var launchOptions = new LaunchOptions
                //{
                //    Headless = true,
                //    ExecutablePath = executablePath,
                //    Args = new[] { "--no-sandbox", "--disable-setuid-sandbox" }
                //};

                // Use simple approach without RevisionInfo or specific browser fetching
                //Console.WriteLine("Initializing browser...");

                //_logger.LogInformation("Launching Browser");
                //// Simple browser launch that works with PuppeteerSharp 6.0.0
                //using var browser = await Puppeteer.LaunchAsync(new LaunchOptions
                //{
                //    Headless = true,
                //    Args = new[] { "--no-sandbox", "--disable-setuid-sandbox" }
                //});

                //_logger.LogInformation("Browser launched successfully");

                //Console.WriteLine("Browser launched successfully");


                 using var browserFetcher = new BrowserFetcher();
                await browserFetcher.DownloadAsync();

                var launchOptions = new LaunchOptions
                {
                    Headless = true,
                    // `ExecutablePath` is no longer needed � PuppeteerSharp manages this internally
                    Args = new[] { "--no-sandbox", "--disable-setuid-sandbox" }
                };

                using var browser = await Puppeteer.LaunchAsync(launchOptions);

                //Console.WriteLine($"Launching browser from: {executablePath}");
                //using var browser = await Puppeteer.LaunchAsync(launchOptions);

                foreach (var htmlContent in htmlContents)
                {
                    // Ensure HTML content has proper structure
                    var formattedHtml = EnsureProperHtmlStructure(htmlContent);

                    using var page = await browser.NewPageAsync();

                    // Set content
                    await page.SetContentAsync(formattedHtml);

                    // Wait for content to be fully loaded
                    await Task.Delay(500);

                    // Configure PDF options for v6.0.0
                    var pdfOptions = new PdfOptions
                    {
                        Format = PaperFormat.A4,
                        PrintBackground = true,
                        MarginOptions = new MarginOptions
                        {
                            Top = "0mm",
                            Bottom = "0mm",
                            Left = "0mm",
                            Right = "0mm"
                        }
                    };

                    // Set custom paper size if specified
                    if (!string.IsNullOrEmpty(labelSize))
                    {
                                var dimensions = labelSize.Split(new[] {'x', 'X'}, StringSplitOptions.RemoveEmptyEntries);
                        if (dimensions.Length == 2 && 
                            float.TryParse(dimensions[0], out float width) && 
                            float.TryParse(dimensions[1], out float height))
                        {
                            // Use millimeters directly (PuppeteerSharp 6.0.0 supports mm units)
                            pdfOptions.Width = $"{width}mm";
                            pdfOptions.Height = $"{height}mm";
                            pdfOptions.Format = null; // Remove format when using custom size
                        }
                    }

                    try
                    {
                        // Generate PDF
                        var pdfBytes = await page.PdfDataAsync(pdfOptions);
                        pdfContents.Add(pdfBytes);

                        _logger.LogInformation("PDF generated successfully");
                    }
                    catch (Exception pdfEx)
                    {
                        Console.WriteLine($"PDF generation error for a specific page: {pdfEx.Message}");
                        Console.WriteLine($"PDF options used: Format={pdfOptions.Format}, Width={pdfOptions.Width}, Height={pdfOptions.Height}");
                        throw; // Re-throw to be caught by the outer try-catch
                    }
                }
            }
            catch (Exception ex)
            {
                // Add more detailed error information
                Console.WriteLine($"PDF generation error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                
                throw new Exception($"PDF generation failed: {ex.Message}. See application logs for details.", ex);
            }

            return pdfContents;
        }

        private string EnsureProperHtmlStructure(string html)
        {
            if (html == null)
            {
                throw new ArgumentNullException(nameof(html), "HTML content cannot be null");
            }
            
            if (!html.Contains("<!DOCTYPE html>", StringComparison.OrdinalIgnoreCase) && 
                !html.Contains("<html", StringComparison.OrdinalIgnoreCase))
            {
                return $@"<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ 
            margin: 0;
            padding: 0;
            width: 100%;
            display: inline-block;
        }}
        table {{ 
            width: 100%;
            border-collapse: collapse;
            margin: 0;
            padding: 0;
        }}
        td {{ 
            padding: 8px;
            vertical-align: middle;
        }}
        .material-label {{
            font-family: Arial, sans-serif;
            padding: 10px;
            width: 100%;
        }}
        .material-name {{
            font-size: 16px;
            font-weight: bold;
            margin-bottom: 5px;
        }}
    </style>
</head>
<body>
    {html}
</body>
</html>";
            }
            return html;
        }
    }
}
