using ContentStorageService.CommonMethods;
using ContentStorageService.CommonModels;
using ContentStorageService.CommonModels.URLs;
using ContentStorageService.DbContext;
using ContentStorageService.DBModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using HttpMethods = ContentStorageService.Service.HttpMethods;

namespace ContentStorageService.Repository
{
    public class DataSourceRepository : IDataSourceService
    {
        private readonly AppDBContext _context;
        private readonly ICommonMethodsService _commonMethodsService;
        private readonly ILabelGeneratorService _labelGeneratorService;
        private readonly IPDFGeneratorService _pdfGeneratorService;
        private readonly IQRCodeGeneratorService _qrCodeGeneratorService;
        string token;
        TransResults tr;

        public DataSourceRepository(
            AppDBContext context, 
            ICommonMethodsService commonMethodsService,
            ILabelGeneratorService labelGeneratorService,
            IPDFGeneratorService pdfGeneratorService, IHttpContextAccessor httpContextAccessor, IQRCodeGeneratorService qrCodeGeneratorService)
        {
            _context = context;
            _commonMethodsService = commonMethodsService;
            _labelGeneratorService = labelGeneratorService;
            _pdfGeneratorService = pdfGeneratorService;
            token = httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
            tr = JWTTokenUtility.GetUserDetails(httpContextAccessor);
            _qrCodeGeneratorService = qrCodeGeneratorService;
        }

        public async Task<IEnumerable<BaseDropdownBO>> GetDataSourceApplications()
        {
            return await _context.DataSourceApplications
                .Select(a => new BaseDropdownBO
                {
                    ItemID = a.Id,
                    ItemCode = a.AppCode,
                    Item = a.ApplicationName
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<BaseDropdownBO>> GetDataSourceModulesByAppCode(string appCode)
        {
            return await _context.DataSourceModules
                .Where(m => m.AppCode == appCode)
                .Select(a => new BaseDropdownBO
                {
                    ItemID = a.Id,
                    ItemCode = a.ModuleCode,
                    Item = a.ModuleName
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<BaseDropdownBO>> GetDataSourceInputs(string appCode, string moduleCode)
        {
            return await _context.TableDataSources
                .Where(t => t.AppCode == appCode && t.ModuleCode == moduleCode)
                .Select(a => new BaseDropdownBO
                {
                    ItemID = a.Id,
                    ItemCode = a.PlaceHolder,
                    Item = a.PropertyName
                })
                .ToListAsync();
        }

        // Existing Implementation (Commented for reference)
        /*public async Task<List<LabelMetaDataResponseBO>> GenerateLabel_Old(LabelGenerateBO input)
        {
            var result = new List<LabelMetaDataResponseBO>();

            // 1. Get LabelDetails Id by labelCode
            var labelDetails = await _context.LabelDetails
                .FirstOrDefaultAsync(ld => ld.LabelCode == input.LabelCode);
            if (labelDetails == null)
                return result;

            int labelId = labelDetails.Id;

            string labelSize = await _context.CategoryItems.Where(x => x.CatItemID == labelDetails.Size).Select(x => x.CatItem).FirstOrDefaultAsync();

            // 2. Get LabelMetaData by labelId
            var labelMetaDataList = await _context.LabelMetaData
                .Where(lm => lm.RequestId == labelId)
                .OrderBy(lm => lm.Ycoordinate)
                .ThenBy(lm => lm.Xcoordinate)
                .ToListAsync();

            foreach (var meta in labelMetaDataList)
            {
                var response = new LabelMetaDataResponseBO
                {
                    Id = meta.Id,
                    RequestId = meta.RequestId,
                    Xcoordinate = meta.Xcoordinate,
                    Ycoordinate = meta.Ycoordinate,
                    Height = meta.Height,
                    Width = meta.Width,
                    IsStatic = meta.IsStatic,
                    StaticValue = meta.StaticValue,
                    LabelSize = labelSize,
                };

                if (meta.IsStatic)
                {
                    response.DataItem = new BaseDropdownBO
                    {
                        ItemID = meta.DataSourceInputId,
                        ItemCode = meta.StaticValue,
                        Item = meta.StaticValue
                    };
                }
                else if (meta.DataSourceInputId != null)
                {
                    var tds = await _context.TableDataSources
                        .FirstOrDefaultAsync(t => t.Id == meta.DataSourceInputId);
                    
                    if (tds != null && !string.IsNullOrEmpty(tds.DynamicQuery) && tds.DynamicQuery.Contains("{ReferenceID}"))
                    {
                        tds.DynamicQuery = tds.DynamicQuery.Replace("{ReferenceID}", input.RequestID.ToString());

                        DynamicQueryDto dto = new DynamicQueryDto()
                        {
                            DynamicQuery = tds.DynamicQuery,
                        };

                        var queryResponse = await HttpMethods.PostApiConnectionData<DynamicQueryResponseBO>(InvApiUrls.ManageDynamicQuery, dto, AppSettingKeys.InvApiUrl);
                        
                        if (queryResponse?.QueryResult != null)
                        {
                            response.DataItem = new BaseDropdownBO
                            {
                                ItemID = tds.Id,
                                Item = queryResponse.QueryResult,
                                ItemCode = queryResponse.QueryResult
                            };
                        }
                    }
                }

                result.Add(response);
            }

            return result;
        }*/

        // New Implementation with Multiple Label Generation Support
        private async Task<UploadDocsResponseBo> UploadPDFsToTargetApplication(List<byte[]> pdfs, string labelCode, string requestId)
        {
            UploadDocsResponseBo uploadResponse = new UploadDocsResponseBo();

            try
            {
                foreach (var pdfContent in pdfs)
                {
                    // Create query parameters
                    var queryParams = new Dictionary<string, string>
                    {
                        ["labelCode"] = labelCode,
                        ["requestId"] = requestId.ToString(),
                        ["contentType"] = "application/pdf",
                        ["fileName"] = $"Label_{labelCode}_{DateTime.Now:yyyyMMddHHmmss}.pdf"
                    };

                    // Create multipart form content
                    using var memoryStream = new MemoryStream(pdfContent);
                    var fileContent = new StreamContent(memoryStream);
                    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf");

                    using var formData = new MultipartFormDataContent();
                    formData.Add(fileContent, "file", queryParams["fileName"]);

                    // Construct URL with query parameters
                    var queryString = string.Join("&", queryParams.Select(x => $"{x.Key}={Uri.EscapeDataString(x.Value)}"));
                    //var url = $"{UtilApiUrls.UploadFiles}?{queryString}";
                    var url = string.Format(
                                        UtilApiUrls.UploadFiles, "QRCS", "LABEL_DESIGN", "LABEL_GENERATION","Test", " ", queryParams["fileName"].ToString(), "Label Design", " ", 0, " ", 0);

                    using (var client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Add("authorization", token);

                        //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                        var baseUrl = AppSettingKeys.UtilApiUrl;
                        client.BaseAddress = new Uri(baseUrl);

                        HttpResponseMessage resp = await client.PostAsync(url, formData);

                        var result = HttpMethods.ChangeObjectType<ResponseBo>(resp);
                        if (result != null)
                            uploadResponse.DMSIds.Add(Convert.ToInt32(result.ReferenceID));


                        //response.EnsureSuccessStatusCode();
                        
                        //var jsonString = await response.Content.ReadAsStringAsync();
                        //var result = System.Text.Json.JsonSerializer.Deserialize<ResponseBo>(jsonString);
                        
                    }

                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error uploading PDFs: {ex.Message}", ex);
            }

            return uploadResponse;
        }

        private async Task<ResponseBo> RegisterLabelGeneration(LabelGenerateBO input, int labelDetailsId, int maxResultCount)
        {
            try
            {
                // Get label details to retrieve plant information
                var labelDetails = await _context.LabelDetails.FindAsync(labelDetailsId);
                
                // Create new label generation register entry
                var labelGenerationRegister = new LabelGenerationRegister
                {
                    LabelId = labelDetailsId,
                    PlantId = labelDetails?.PlantID,
                    ReferenceNumber = input.RequestCode,
                    GeneratedOn = DateTime.UtcNow,
                    GeneratedByLogin = "System", // You can get this from HttpContext or token
                    NoOfLabels = maxResultCount,
                    GeneratedApplication = "QRCS",
                    SourceApplication = input.AppCode, // Based on your upload URL
                    Module = input.ModuleCode,
                    ModuleReferenceId = input.RequestID// Based on your upload URL
                };

                // Add to database
                _context.LabelGenerationRegisters.Add(labelGenerationRegister);
                await _context.SaveChangesAsync();

                // Return response with the new record's ID as reference
                return new ResponseBo
                {
                    ResultFlag = ReturnCodesConstants.Success,
                    ReferenceID = labelGenerationRegister.LabelGenerationId.ToString(),
                    ID = labelGenerationRegister.LabelGenerationId
                };
            }
            catch (Exception ex)
            {
                return new ResponseBo
                {
                    ResultFlag = $"Error registering label generation: {ex.Message}",
                    ReferenceID = null
                };
            }
        }

        private async Task<string> GenerateQRRequestCode(string appCode, string moduleCode, int year)
        {
            try
            {
                // Get plant code from user details
                string plantCode = tr?.UnitCode ?? "DEFAULT";
                
                // Query existing request number format records
                var existingRecord = await _context.RequestNumberFormats
                    .Where(r => r.AppCode == appCode && 
                               r.PlantCode == plantCode && 
                               r.ModuleCode == moduleCode && 
                               r.Year == year)
                    .OrderByDescending(r => r.SrNo)
                    .FirstOrDefaultAsync();

                int nextSrNo;
                if (existingRecord != null)
                {
                    // If record exists, increment the Sno by 1
                    nextSrNo = existingRecord.SrNo + 1;
                }
                else
                {
                    // If no record exists, start with Sno = 1
                    nextSrNo = 1;
                }

                // Generate the request code format: PlantCode + ModuleCode + Sr
                string requestCode = $"{plantCode}{moduleCode}{nextSrNo:D4}"; // D4 formats as 4-digit number with leading zeros

                // Save the new request number format record
                var newRequestFormat = new RequestNumberFormat
                {
                    RequestNumber = requestCode,
                    AppCode = appCode,
                    PlantCode = plantCode,
                    ModuleCode = moduleCode,
                    Year = year,
                    SrNo = nextSrNo
                };

                _context.RequestNumberFormats.Add(newRequestFormat);
                await _context.SaveChangesAsync();

                return requestCode;
            }
            catch (Exception ex)
            {
                // Return a fallback request code in case of error
                return $"{tr?.UnitCode ?? "DEFAULT"}{moduleCode}{DateTime.Now:yyyyMMddHHmmss}";
            }
        }

        // Previous implementation
        /*private async Task<ResponseBo> SaveLabelGenerationDetails_Old(int labelGenerationId, string appCode, string moduleCode, List<int> dmsIds, List<List<LabelMetaDataResponseBO>> labelInstances)
        {
            // Previous implementation code...
        }*/

        private async Task<ResponseBo> SaveLabelGenerationDetails(int labelGenerationId, string appCode, string moduleCode, List<int> dmsIds, List<List<LabelMetaDataResponseBO>> labelInstances, List<int> itemReferenceIds, int labelGenerationRequestID)
        {
            try
            {
                var generationDetails = new List<LabelGenerationDetails>();

                // Save each label instance with corresponding DMS ID and ItemReferenceID
                // We'll use the minimum count of all lists to ensure we have all required data
                var count = Math.Min(Math.Min(dmsIds.Count, labelInstances.Count), itemReferenceIds.Count);
                
                for (int i = 0; i < count; i++)
                {
                    var requestCode = await GenerateQRRequestCode(appCode, moduleCode, DateTime.Now.Year);

                    var detail = new LabelGenerationDetails
                    {
                        LabelRequestCode = requestCode,
                        LabelGenerationId = labelGenerationId,
                        DmsId = dmsIds[i],
                        LabelReferenceItemId = itemReferenceIds[i], // Associate with specific item
                        LabelJson = System.Text.Json.JsonSerializer.Serialize(labelInstances[i]), // Store individual label instance JSON
                        //GeneratedOn = DateTime.UtcNow,
                        //GeneratedBy = tr?.UserLogin ?? "System",
                        LabelGenerationRequestID = labelGenerationRequestID
                    };

                    generationDetails.Add(detail);
                }

                // Add all details to database
                _context.LabelGenerationDetails.AddRange(generationDetails);
                await _context.SaveChangesAsync();

                return new ResponseBo
                {
                    ResultFlag = ReturnCodesConstants.Success,
                    //ReferenceID = labelGenerationId.ToString(),
                    //ID = generationDetails.Count // Return count of saved details
                };
            }
            catch (Exception ex)
            {
                return new ResponseBo
                {
                    ResultFlag = $"Error saving label generation details: {ex.Message}",
                    ReferenceID = labelGenerationId.ToString()
                };
            }
        }

        // Previous implementation
        /*public async Task<LabelGenerationResponseBO> GenerateLabel_Old(LabelGenerateBO input)
        {
            // Previous implementation code...
        }*/

        public async Task<ResponseBo> GenerateLabel(LabelGenerateBO input)
        {
            ResponseBo result = new ResponseBo();
            string uniqueCode = string.Empty;

            var response = new LabelGenerationResponseBO
            {
                LabelCode = input.LabelCode
            };

            // Validate ItemReferenceIDs
            if (input.ItemReferenceIDs == null || !input.ItemReferenceIDs.Any())
            {
                result.ResultFlag= "No item reference IDs provided";
                return result;
            }

            // 1. Get LabelDetails Id by labelCode
            var labelDetails = await _context.LabelDetails
                .FirstOrDefaultAsync(ld => ld.LabelCode == input.LabelCode);
            if (labelDetails == null)
                return result;

            string labelSize = await _context.CategoryItems
                .Where(x => x.CatItemID == labelDetails.Size)
                .Select(x => x.CatItem)
                .FirstOrDefaultAsync();

            // 2. Get LabelMetaData template
            var labelMetaDataTemplate = await _context.LabelMetaData
                .Where(lm => lm.RequestId == labelDetails.Id)
                .OrderBy(lm => lm.Ycoordinate)
                .ThenBy(lm => lm.Xcoordinate)
                .ToListAsync();

            // 3. Execute all dynamic queries and store results
            var queryResults = new Dictionary<int, List<string>>();
            var maxResultCount = 1; // Default to 1 for static or single-value results

            #region previousImplementation

            // First, gather all dynamic query results
            //foreach (var meta in labelMetaDataTemplate.Where(m => !m.IsStatic && m.DataSourceInputId != null))
            //{
            //    var tds = await _context.TableDataSources
            //        .FirstOrDefaultAsync(t => t.Id == meta.DataSourceInputId);

            //    if (tds != null && !string.IsNullOrEmpty(tds.DynamicQuery))
            //    {
            //        var query = tds.DynamicQuery.Replace("{ReferenceID}", input.RequestID.ToString());
            //        var dto = new DynamicQueryDto { DynamicQuery = query };

            //        var invResponse = await HttpMethods.PostApiConnectionData<DynamicQueryResponseBO>(
            //            InvApiUrls.ManageDynamicQuery,
            //            dto,
            //            AppSettingKeys.InvApiUrl
            //        );

            //        if (invResponse?.Data != null && invResponse.Data is List<Dictionary<string, object>> dataList)
            //        {
            //            var values = new List<string>();

            //            foreach (var item in dataList)
            //            {
            //                // Match TableDataSource.PlaceHolder with dictionary key
            //                if (item.TryGetValue(tds.PlaceHolder, out var value))
            //                {
            //                    values.Add(value?.ToString() ?? string.Empty);
            //                }
            //            }

            //            if (values.Any())
            //            {
            //                queryResults[meta.DataSourceInputId.Value] = values;
            //                // If this field has multiple values, it will drive the number of labels needed
            //                if (values.Count > 1)
            //                {
            //                    maxResultCount = Math.Max(maxResultCount, values.Count);
            //                }
            //            }
            //        }
            //    }
            //}

            // 4. Generate labels based on the maximum number of results found
            //for (int i = 0; i < maxResultCount; i++)
            //{
            //    var labelInstance = new List<LabelMetaDataResponseBO>();

            //    foreach (var metaData in labelMetaDataTemplate)
            //    {
            //        var label = new LabelMetaDataResponseBO
            //        {
            //            Id = metaData.Id,
            //            RequestId = metaData.RequestId,
            //            Xcoordinate = metaData.Xcoordinate,
            //            Ycoordinate = metaData.Ycoordinate,
            //            Height = metaData.Height,
            //            Width = metaData.Width,
            //            IsStatic = metaData.IsStatic,
            //            StaticValue = metaData.StaticValue,
            //            //LabelSize = labelSize,
            //        };

            //        if (metaData.IsStatic)
            //        {
            //            label.DataItem = new BaseDropdownBO
            //            {
            //                ItemID = metaData.DataSourceInputId,
            //                ItemCode = metaData.StaticValue,
            //                Item = metaData.StaticValue
            //            };
            //        }
            //        else if (metaData.DataSourceInputId != null && queryResults.ContainsKey(metaData.DataSourceInputId.Value))
            //        {
            //            var tds = await _context.TableDataSources
            //                .FirstOrDefaultAsync(t => t.Id == metaData.DataSourceInputId);

            //            if (tds != null && queryResults.ContainsKey(metaData.DataSourceInputId.Value))
            //            {
            //                var values = queryResults[metaData.DataSourceInputId.Value];
            //                if (values.Any())
            //                {
            //                    string value;
            //                    if (values.Count > 1)
            //                    {
            //                        // For fields with multiple values, use index-based value
            //                        value = i < values.Count ? values[i] : values[values.Count - 1];
            //                    }
            //                    else
            //                    {
            //                        // For fields with single value, use that value consistently
            //                        value = values[0];
            //                    }

            //                    label.DataItem = new BaseDropdownBO
            //                    {
            //                        ItemID = metaData.DataSourceInputId.Value,
            //                        Item = value,
            //                        ItemCode = tds.PlaceHolder
            //                    };
            //                }
            //            }
            //        }

            //        labelInstance.Add(label);
            //    }

            //    response.Labels.Add(labelInstance);
            //}
            #endregion
            response.LabelSize = labelSize;

            // Process each item reference ID
            var allHtmlContents = new List<string>();
            var itemReferenceMapping = new List<int>(); // Keep track of which label corresponds to which item

            foreach (var itemRefId in input.ItemReferenceIDs)
            {
                // Create a single label instance for this item

                var dict = new Dictionary<string, string>();

                var labelInstance = new List<LabelMetaDataResponseBO>();
                
                foreach (var metaData in labelMetaDataTemplate)
                {

                    var label = new LabelMetaDataResponseBO
                    {
                        Id = metaData.Id,
                        RequestId = metaData.RequestId,
                        Xcoordinate = metaData.Xcoordinate,
                        Ycoordinate = metaData.Ycoordinate,
                        Height = metaData.Height,
                        Width = metaData.Width,
                        IsStatic = metaData.IsStatic,
                        StaticValue = metaData.StaticValue,
                        IsQRCode = metaData.IsQRCode,
                    };

                    if (metaData.IsStatic)
                    {
                        label.DataItem = new BaseDropdownBO
                        {
                            ItemID = metaData.DataSourceInputId,
                            ItemCode = metaData.StaticValue,
                            Item = metaData.StaticValue
                        };
                    }
                    else if (metaData.DataSourceInputId != null && metaData.IsQRCode != null &&(bool)!metaData.IsQRCode)
                    {
                        var tds = await _context.TableDataSources
                            .FirstOrDefaultAsync(t => t.Id == metaData.DataSourceInputId);

                        if (tds != null && !string.IsNullOrEmpty(tds.DynamicQuery))
                        {
                            var query = tds.DynamicQuery;
                    
                            // Replace {ReferenceID} if present
                            if (query.Contains("{ReferenceID}"))
                            {
                                query = query.Replace("{ReferenceID}", input.RequestID.ToString());
                            }
                            
                            // Replace {ItemReferenceID} if present
                            if (query.Contains("{ItemReferenceID}"))
                            {
                                query = query.Replace("{ItemReferenceID}", itemRefId.ToString());
                            }

                            var dto = new DynamicQueryDto { DynamicQuery = query };

                            var queryResponse = new DynamicQueryResponseBO();

                            if (tds.TargetAppCode == "INV")
                            {
                               
                                queryResponse = await HttpMethods.PostApiConnectionData<DynamicQueryResponseBO>(
                                    InvApiUrls.ManageDynamicQuery,
                                    dto,
                                    AppSettingKeys.InvApiUrl
                                );
                            }
                            else if(tds.TargetAppCode == "MMIC")
                            {


                                queryResponse = await HttpMethods.PostApiConnectionData<DynamicQueryResponseBO>(
                                    MmicApiUrls.ExecuteDynamicQueryServiceFromQRCS,
                                    dto,
                                    AppSettingKeys.MMICApiUrl
                                );
                            }

                            if (queryResponse?.Data != null && queryResponse.Data is List<Dictionary<string, object>> dataList 
                                && dataList.Any())
                            {
                                var item = dataList.First(); // Take first result for each item
                                if (item.TryGetValue(tds.PlaceHolder, out var value))
                                {
                                    dict.Add(tds.PropertyName, value?.ToString());

                                    label.DataItem = new BaseDropdownBO
                                    {
                                        ItemID = metaData.DataSourceInputId,
                                        Item = value?.ToString() ?? string.Empty,
                                        ItemCode = tds.PropertyName
                                    };
                                }
                            }
                        }
                    }

                    // If this is a QR code field, generate the QR code
                    if (metaData.IsQRCode != null &&(bool)metaData.IsQRCode)
                    {
                        //var jsonData = System.Text.Json.JsonSerializer.Serialize(dict);

                        // Create QR code content using label data
                        var qrCodeContent = new Dictionary<string, string>
                        {
                            { "LabelCode", input.LabelCode },
                            { "RequestID", input.RequestID },
                            { "ItemReferenceID", itemRefId.ToString() },
                            { "GeneratedOn", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss") },
                            //{"jsonData", jsonData }
                        };

                        // Add any dynamic data from other fields in this label instance
                        foreach (var otherField in labelInstance.Where(x=>x.IsStatic == false))
                        {
                            if (otherField.DataItem != null && !string.IsNullOrEmpty(otherField.DataItem.Item))
                            {
                                qrCodeContent[otherField.DataItem.ItemCode] = otherField.DataItem.Item;
                            }
                        }


                        // ssConvert dictionary to JSON string for QR code content
                        var qrContent = System.Text.Json.JsonSerializer.Serialize(qrCodeContent);

                        uniqueCode = await GenerateUniqueCode(input.AppCode, input.ModuleCode,input.LabelCode,input.RequestID,itemRefId.ToString());

                        // Generate QR code as base64 image using the field's dimensions
                        var qrCodeBase64 = await _qrCodeGeneratorService.GenerateQRCodeAsBase64(
                            uniqueCode,
                            (int)metaData.Width,
                            (int)metaData.Height
                        );

                        // Set the QR code as the field's value
                        label.DataItem = new BaseDropdownBO
                        {
                            ItemID = metaData.DataSourceInputId,
                            ItemCode = "QRCode",
                            Item = qrCodeBase64
                        };
                    }

                    labelInstance.Add(label);
                }

                response.Labels.Add(labelInstance);
                itemReferenceMapping.Add(itemRefId);

                // Generate HTML for this label
                var labelResponse = new LabelGenerationResponseBO
                {
                    LabelCode = input.LabelCode,
                    Labels = new List<List<LabelMetaDataResponseBO>> { labelInstance },
                    LabelSize = labelSize
                };

                var htmlContent = _labelGeneratorService.GenerateLabelsHtml(labelResponse, uniqueCode).FirstOrDefault();
                if (!string.IsNullOrEmpty(htmlContent))
                {
                    allHtmlContents.Add(htmlContent);
                }
            }

            try
            {
                // Generate PDFs for all labels
                var pdfs = await _pdfGeneratorService.GeneratePDFsFromHtml(allHtmlContents, labelSize);

                // Upload PDFs to target application
                var uploadResults = await UploadPDFsToTargetApplication(pdfs, input.LabelCode, input.RequestID);

                // Register the label generation in database
                var registrationResult = await RegisterLabelGeneration(input, labelDetails.Id, input.ItemReferenceIDs.Count);

                // Save generation details for each DMS ID if registration was successful
                if (registrationResult.ResultFlag == ReturnCodesConstants.Success && uploadResults.DMSIds.Any())
                {
                    var labelGenerationId = Convert.ToInt32(registrationResult.ReferenceID);
                    var detailsResult = await SaveLabelGenerationDetails(
                        labelGenerationId,
                        input.AppCode,
                        input.ModuleCode,
                        uploadResults.DMSIds,
                        response.Labels,
                        itemReferenceMapping,// Pass the item reference IDs in the same order as labels
                        (int)input.LebelGenerationRequestID

                    );
                }

                // Set the registration reference ID in response
                response.RegistrationReferenceId = registrationResult.ReferenceID;
                response.RegistrationSuccess = registrationResult.ResultFlag == ReturnCodesConstants.Success;
                response.RegistrationMessage = registrationResult.ResultFlag;
 
            }
            catch (Exception ex)
            {
                // Handle any errors during PDF generation or upload
            }

            return result;
        }

        private  async Task<string> GenerateUniqueCode(string appCode, string moduleCode, string labelCode,string targetReferenceId,string itemReferenceId)
        {
            int srNo = await _context.LabelGenerationQrCodeMapping.CountAsync();

            if (srNo == 0)
                srNo = 1;
            else
                srNo = srNo + 1;

            string alphanumericCode = $"{appCode}{moduleCode}{srNo.ToString("D4")}";

            var qrCodeMappings = new LabelGenerationQrCodeMapping()
            {
                LabelCode = labelCode,
                LabelQrCode = alphanumericCode,
                TargetReferenceId = targetReferenceId,
                ItemReferenceId = itemReferenceId
            };

            await _context.AddAsync(qrCodeMappings);
            await _context.SaveChangesAsync();

            return alphanumericCode;
        }

        /// <summary>
        /// Retrieves label information based on a QR code
        /// </summary>
        /// <param name="labelQRCode">The QR code identifier to look up</param>
        /// <returns>Label information with dynamic values</returns>
        public async Task<LabelQRResponseBO> GetLabelInfoByLabelQRCode(string labelQRCode)
        {
            var response = new LabelQRResponseBO
            {
                Success = ReturnCodeConstants.Success,
                Message = "Label information retrieved successfully",
                LabelCode = string.Empty,
                TargetReferenceId = string.Empty,
                ItemReferenceId = string.Empty,
                LabelValues = new Dictionary<string, string>()
            };

            try
            {
                // Find QR code mapping - use FirstOrDefaultAsync to avoid exceptions if no record found
                if (string.IsNullOrEmpty(labelQRCode))
                {
                    response.Success = ReturnCodeConstants.Failed;
                    response.Message = "QR code value cannot be empty";
                    return response;
                }

                var qrMapping = await _context.LabelGenerationQrCodeMapping
                    .FirstOrDefaultAsync(m => m.LabelQrCode == labelQRCode);

                if (qrMapping == null)
                {
                    response.Success = ReturnCodeConstants.Failed;
                    response.Message = $"No QR code found with identifier: {labelQRCode}";
                    return response;
                }

                // Update response with mapping data
                response.LabelCode = qrMapping.LabelCode ?? string.Empty;
                response.TargetReferenceId = qrMapping.TargetReferenceId ?? string.Empty;
                response.ItemReferenceId = qrMapping.ItemReferenceId ?? string.Empty;

                // Get label details based on the label code
                var labelDetails = await _context.LabelDetails
                    .FirstOrDefaultAsync(ld => ld.LabelCode == qrMapping.LabelCode);

                if (labelDetails == null)
                {
                    response.Success = ReturnCodeConstants.Failed;
                    response.Message = $"Label details not found for label code: {qrMapping.LabelCode}";
                    return response;
                }

                var labelGenerationId = await _context.LabelGenerationRegisters.Where(x=>x.LabelId == labelDetails.Id && x.ModuleReferenceId == qrMapping.TargetReferenceId).Select(x=>x.LabelGenerationId).FirstOrDefaultAsync();

                response.LabelGenerationDetailId = await _context.LabelGenerationDetails.Where(x => x.LabelGenerationId == labelGenerationId && x.LabelReferenceItemId == Convert.ToInt32(qrMapping.ItemReferenceId)).Select(x => x.LabelGenerationId).FirstOrDefaultAsync();

                // Get dynamic label metadata
                var labelMetaDataList = await _context.LabelMetaData
                    .Where(lm => lm.RequestId == labelDetails.Id && lm.IsStatic == false)
                    .OrderBy(lm => lm.Ycoordinate)
                    .ThenBy(lm => lm.Xcoordinate)
                    .ToListAsync();

                if (labelMetaDataList == null || !labelMetaDataList.Any())
                {
                    // We found the label, just no dynamic data
                    // This is not an error condition, so keep Success = true
                    response.Message = "Label found but has no dynamic data fields";
                    return response;
                }

                // Process each dynamic field
                foreach (var metaData in labelMetaDataList)
                {
                    // Skip items without datasource
                    if (metaData.DataSourceInputId == null || metaData.DataSourceInputId <= 0)
                        continue;

                    // Get the table data source
                    var tds = await _context.TableDataSources
                        .FirstOrDefaultAsync(t => t.Id == metaData.DataSourceInputId);

                    if (tds != null && !string.IsNullOrEmpty(tds.DynamicQuery))
                    {
                        var query = tds.DynamicQuery;

                        // Replace {ReferenceID} if present
                        if (query.Contains("{ReferenceID}"))
                        {
                            query = query.Replace("{ReferenceID}", qrMapping.TargetReferenceId ?? string.Empty);
                        }

                        // Replace {ItemReferenceID} if present
                        if (query.Contains("{ItemReferenceID}"))
                        {
                            query = query.Replace("{ItemReferenceID}", qrMapping.ItemReferenceId ?? string.Empty);
                        }

                        var dto = new DynamicQueryDto { DynamicQuery = query };
                        var queryResponse = new DynamicQueryResponseBO();

                        try
                        {
                            if (tds.TargetAppCode == "INV")
                            {
                                // Call the INV API
                                queryResponse = await HttpMethods.PostApiConnectionData<DynamicQueryResponseBO>(
                                    InvApiUrls.ManageDynamicQuery,
                                    dto,
                                    AppSettingKeys.InvApiUrl
                                );
                            }
                            else if (tds.TargetAppCode == "MMIC")
                            {
                                // Call the MMIC API
                                queryResponse = await HttpMethods.PostApiConnectionData<DynamicQueryResponseBO>(
                                    MmicApiUrls.ExecuteDynamicQueryServiceFromQRCS,
                                    dto,
                                    AppSettingKeys.MMICApiUrl
                                );
                            }

                            // Process the response if we got data back
                            if (queryResponse?.Data != null)
                            {
                                // Check if the data is a List<Dictionary<string, object>>
                                if (queryResponse.Data is List<Dictionary<string, object>> dataList && dataList.Any())
                                {
                                    var item = dataList.First(); // Take first result for each item
                                    if (item.TryGetValue(tds.PlaceHolder, out var value))
                                    {
                                        // Add to the label values dictionary - using PropertyName as the key
                                        response.LabelValues[tds.PropertyName] = value?.ToString() ?? string.Empty;
                                    }
                                }
                            }
                        }
                        catch (Exception apiEx)
                        {
                            // Log the error but continue processing other fields
                            Console.WriteLine($"Error calling API for field {tds.PropertyName}: {apiEx.Message}");
                            
                            // Optionally record the error in the response
                            response.LabelValues[$"{tds.PropertyName}_Error"] = apiEx.Message;
                        }
                    }
                }

                return response;
            }
            catch (Exception ex)
            {
                response.Success = ReturnCodeConstants.Failed;
                response.Message = $"Error retrieving label information: {ex.Message}";
                return response;
            }
        }
    }
}
