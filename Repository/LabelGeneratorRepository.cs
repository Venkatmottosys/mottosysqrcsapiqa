using ContentStorageService.Models;
using ContentStorageService.Service;
using System.Text;

namespace ContentStorageService.Repository
{
    public class LabelGeneratorRepository : ILabelGeneratorService
    {
        private const double FixedColWidth = 1.0;

        public List<string> GenerateLabelsHtml(LabelGenerationResponseBO labelData, string code)
        {
            var labelHtmlList = new List<string>();

            if (labelData?.Labels == null || !labelData.Labels.Any())
                return labelHtmlList;

            // Parse label size dimensions (assuming format like "100x150")
            var dimensions = ParseLabelSize(labelData.LabelSize);

            int labelIndex = 0;
            foreach (var label in labelData.Labels)
            {
                var htmlBuilder = new StringBuilder();

                // Start label container - no margin needed since each label is separate
                htmlBuilder.AppendLine($@"<div id=""label_{labelIndex}"" class=""label-container"" style=""height: {dimensions.Height}mm; width: {dimensions.Width}mm; position: relative;"">");

                // Generate items within the label using exact coordinates
                foreach (var field in label)
                {
                    var content = field.DataItem?.Item ?? field.StaticValue ?? string.Empty;

                    // Create style string with exact positioning and dimensions
                    var styles = new Dictionary<string, string>
                    {
                        ["position"] = "absolute",
                        ["top"] = $"{field.Ycoordinate * 10}px",
                        ["left"] = $"{field.Xcoordinate * 10}px",
                        ["width"] = $"{field.Width}px",
                        ["height"] = $"{field.Height}px",
                        ["font-size"] = "12px",
                        ["font-family"] = "Arial, sans-serif",
                        ["white-space"] = "normal",
                        ["font-weight"] = "bold"
                    };

                    var styleString = string.Join("; ", styles.Select(s => $"{s.Key}: {s.Value}"));

                    // Add the field with exact positioning
                    htmlBuilder.AppendLine($@"    <div class=""label-field"" style=""{styleString}"">");
                    
                    // Check if this is a QR code field
                    if (field.IsQRCode != null && (bool)field.IsQRCode)
                    {
                        // For QR code fields, always try to render as image
                        // Check if content already has the data:image prefix
                        string imageData = content;
                        if (!content.StartsWith("data:image"))
                        {
                            // If it doesn't have the prefix, generate a placeholder QR code
                            // This is a fallback in case the QR data isn't properly formatted
                            imageData = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAIQAAACECAYAAABRRIOnAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAJWSURBVHhe7dSxDcIwFEBB+u8J7AEVJTtkjGQFxAqMQMEClCxAAW7oAB0ueAfwS6+w1+JH2Nc5525Z8zSGYThuHs45p3VdjTG2zLZtTdPU1nU9TdO0ZUqIvu/NQlEIUEKAEgKUEKCEACUEKCFACQFKCFBCgBIClBCghAAlBCghQAkBSghQQoASApQQoIQAJQQoIUAJAUoIUEKAEgKUEKCEACUEKCFACQFKCFBCgBIClBCghAAlBCghQAkBSghQQoASApQQoIQAJQQoIUAJAUoIUEKAEgKUEKCEACUEKCFACQFKCFBCgBIClBCghAAlBCghQAkBSghQQoASApQQoIQAJQQoIUAJAUoIUEKAEgKUEKCEACUEKCFACQFKCFBCgBIClBCghAAlBCghQAkBSghQQoASApQQoIQAJQQoIUAJAUoIUEKAEgKUEKCEACUEKCFACQFKCFBCgBIClBCghAAlBCghQAkBSghQQoASApQQoIQAJQQoIUAJAUoIUEKAEgKUEKCEACUEKCFACQFKCFBCgBIClBCghAAlBCghQAkBSghQQoASApQQoIQAJQQoIUAJAUoIUEKAEgKUEKCEACUEKCFACQFKCFBCgBIClBCghAAlBCghQAkBSghQQoASApQQoIQAJQQoIUAJAUoIUEKAEgKUEKCEACUEKCFACQFKCFBCgBIClBCghAAlBCghQAkBSghQQoASApQQoIQAJQQoIUAJAUoIUEKAEgKUEKCEACUEKCH+2zl/CnFZFvNlnud9GOZ93/dyPnwAwBTz0Ixe/cgAAAAASUVORK5CYII=";
                        }
                        
                        // Ensure content is properly escaped for HTML attribute
                        string safeContent = imageData.Replace("\"", "&quot;");
                        
                        // Render as an image with the base64 content
                        htmlBuilder.AppendLine($@"        <img src=""{safeContent}"" width=""{field.Width}px"" height=""{field.Height}px"" style=""max-width:100%; max-height:100%;"" />");
                    }
                    else
                    {
                        // Regular text content
                        htmlBuilder.AppendLine($@"        <span>{content}</span>");
                    }
                    
                    htmlBuilder.AppendLine($@"    </div>");
                }

                // Close label container
                htmlBuilder.AppendLine("</div>");

                var finalHtml = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <style>
        body {{
            margin: 0;
            padding: 0;
            background-color: white;
            font-family: Arial, sans-serif;
        }}
        .label-container {{
            position: relative;
            background-color: white;
            box-sizing: border-box;
            margin: 0;
            padding: 0;
            width: 100%;
            height: 100%;
        }}
        .label-field {{
            position: absolute;
            margin: 0;
            padding: 0;
            box-sizing: border-box;
            font-family: Arial, sans-serif;
        }}
    </style>
</head>
<body>
    {htmlBuilder}
</body>
</html>";

                labelHtmlList.Add(finalHtml);
                labelIndex++;
            }

            return labelHtmlList;
        }

        private (double Width, double Height) ParseLabelSize(string labelSize)
        {
            double width = 100;
            double height = 150;

            if (!string.IsNullOrEmpty(labelSize))
            {
                var parts = labelSize.Split('x', 'X');
                if (parts.Length == 2)
                {
                    double.TryParse(parts[0], out width);
                    double.TryParse(parts[1], out height);
                }
            }

            return (Width: width, Height: height);
        }
    }
}
