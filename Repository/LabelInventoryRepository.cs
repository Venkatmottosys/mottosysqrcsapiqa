using ContentStorageService.CommonModels;
using ContentStorageService.DbContext;
using ContentStorageService.DBModels;
using ContentStorageService.Service;
using ContentStorageService.CommonMethods;
using ContentStorageService.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ContentStorageService.Repository
{
    public class LabelInventoryRepository : ILabelInventoryService
    {
        private readonly AppDBContext _context;
        private readonly TransResults _tr;

        public LabelInventoryRepository(AppDBContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _tr = JWTTokenUtility.GetUserDetails(httpContextAccessor);
        }

        public async Task<ResponseBo> ManageInventoryLabels(AddLabelInventoryRequestBO request)
        {
            var response = new ResponseBo();
            
            try
            {
                if (request.Type.ToUpper() == "ADD")
                {
                    // ADD Operation - Add new inventory record
                    
                    // Get current balance for the label size
                    var existingInventory = await _context.LabelInventories
                        .Where(x => x.LabelSize == request.LabelSize)
                        .OrderByDescending(x => x.ActionDate)
                        .FirstOrDefaultAsync();

                    int openingBalance = existingInventory?.ClosingBalance ?? 0;
                    int closingBalance = openingBalance + request.NoOfLabels;

                    // Create new inventory record
                    var newInventory = new LabelInventory
                    {
                        LabelSize = request.LabelSize,
                        ApplicationModule = $"{request.Application}_{request.Module}",
                        ReferenceCode = request.ReferenceCode,
                        ReferenceId = request.ReferenceID,
                        NoOfLabels = request.NoOfLabels,
                        Comments = request.Remarks,
                        ActionUserLogin = _tr?.UserName ?? "System",
                        ActionDate = DateTime.Now,
                        ClosingBalance = closingBalance,
                        LabelBatchNumber = request.BatchNumber
                    };

                    _context.LabelInventories.Add(newInventory);
                    await _context.SaveChangesAsync();

                    // Create reconciliation register entry for ADD
                    var reconciliationRecord = new LabelPrintReconciliationRegister
                    {
                        LabelId = 0, // For additions, label_id is 0 or some default value
                        LabelInventoryId = newInventory.LabelInventoryId,
                        LabelSize = request.LabelSize,
                        LabelBatchNumber = request.BatchNumber,
                        LabelCode = null,
                        ActionDate = DateTime.Now,
                        ReferenceNumber = $"ADD_{newInventory.LabelInventoryId}",
                        OpeningBalance = openingBalance,
                        NoOfLabelsAdded = request.NoOfLabels,
                        NoOfLabelsPrinted = 0,
                        ClosingBalance = closingBalance,
                        RequestedByLogin = _tr?.UserName ?? "System",
                        RequestedOn = DateTime.Now,
                        UserDesignation = _tr?.Designation,
                        Plant = _tr?.UnitCode,
                        Department = _tr?.DeptCode,
                        Block = null,
                        LabelActivityId = null,
                        Remarks = request.Remarks,
                    };

                    _context.LabelPrintReconciliationRegisters.Add(reconciliationRecord);
                    await _context.SaveChangesAsync();

                    response.ResultFlag = ReturnCodesConstants.Success;
                    response.ResultType = "Label inventory added successfully";
                    response.ID = newInventory.LabelInventoryId;
                }
                else if (request.Type.ToUpper() == "DEDUCT")
                {
                    // DEDUCT Operation - Update existing inventory records using FIFO
                    
                    // Get all available label inventory records for the label size with available balance (FIFO order)
                    var availableInventories = await _context.LabelInventories
                        .Where(x => x.LabelSize == request.LabelSize && x.ClosingBalance > 0)
                        .OrderBy(x => x.ActionDate) // FIFO - First In, First Out
                        .ToListAsync();

                    // Calculate total available balance
                    int totalAvailable = availableInventories.Sum(x => x.ClosingBalance ?? 0);

                    // Check if sufficient balance available
                    if (totalAvailable < request.NoOfLabels)
                    {
                        response.ResultFlag = ReturnCodesConstants.Error;
                        response.ResultType = $"Insufficient balance. Available: {totalAvailable}, Requested: {request.NoOfLabels}";
                        return response;
                    }

                    int remainingToDeduct = request.NoOfLabels;
                    var reconciliationRecords = new List<LabelPrintReconciliationRegister>();

                    // Process each inventory record in FIFO order
                    foreach (var inventory in availableInventories)
                    {
                        if (remainingToDeduct <= 0) break;

                        int availableInThisRecord = inventory.ClosingBalance ?? 0;
                        int toDeductFromThisRecord = Math.Min(remainingToDeduct, availableInThisRecord);
                        
                        if (toDeductFromThisRecord > 0)
                        {
                            // Update the closing balance in the inventory record
                            inventory.ClosingBalance = availableInThisRecord - toDeductFromThisRecord;
                            
                            // Create reconciliation register entry for this partial/full deduction
                            var reconciliationRecord = new LabelPrintReconciliationRegister
                            {
                                LabelId = 0,
                                LabelInventoryId = inventory.LabelInventoryId,
                                LabelSize = request.LabelSize,
                                LabelBatchNumber = inventory.LabelBatchNumber,
                                LabelCode = null,
                                ActionDate = DateTime.Now,
                                ReferenceNumber = request.ReferenceCode,
                                OpeningBalance = availableInThisRecord,
                                NoOfLabelsAdded = 0,
                                NoOfLabelsPrinted = 0,
                                NoOflabelsDeducted = toDeductFromThisRecord,
                                ClosingBalance = inventory.ClosingBalance,
                                RequestedByLogin = _tr?.UserName ?? "System",
                                RequestedOn = DateTime.Now,
                                UserDesignation = _tr?.Designation,
                                Plant = _tr?.UnitCode,
                                Department = _tr?.DeptCode,
                                Block = null,
                                LabelActivityId = 0,
                                Remarks = request.Remarks,
                            };

                            reconciliationRecords.Add(reconciliationRecord);
                            remainingToDeduct -= toDeductFromThisRecord;
                        }
                    }

                    // Save all changes using execution strategy
                    var strategy = _context.Database.CreateExecutionStrategy();
                    await strategy.ExecuteAsync(async () =>
                    {
                        using (var transaction = await _context.Database.BeginTransactionAsync())
                        {
                            try
                            {
                                // Update inventory records
                                _context.LabelInventories.UpdateRange(availableInventories.Where(x => reconciliationRecords.Any(r => r.LabelInventoryId == x.LabelInventoryId)));
                                
                                // Add all reconciliation records
                                _context.LabelPrintReconciliationRegisters.AddRange(reconciliationRecords);
                                
                                await _context.SaveChangesAsync();
                                await transaction.CommitAsync();

                                response.ResultFlag = ReturnCodesConstants.Success;
                            }
                            catch (Exception)
                            {
                                await transaction.RollbackAsync();
                                throw;
                            }
                        }
                    });
                }
                else
                {
                    response.ResultFlag = ReturnCodesConstants.Error;
                    response.ResultType = "Invalid Type. Must be 'ADD' or 'DEDUCT'";
                }
            }
            catch (Exception ex)
            {
                response.ResultFlag = ReturnCodesConstants.Error;
                response.ResultType = $"Error processing label inventory: {ex.Message}";
            }

            return response;
        }

        public async Task<ResponseBo> PrintLabelInventory(PrintLabelInventoryRequestBO request)
        {
            var response = new ResponseBo();
            
            try
            {
                // Get all available label inventory records for the label size with available balance (FIFO order)
                var availableInventories = await _context.LabelInventories
                    .Where(x => x.LabelSize == request.LabelSize && x.ClosingBalance > 0)
                    .OrderBy(x => x.ActionDate) // FIFO - First In, First Out
                    .ToListAsync();

                // Calculate total available balance
                int totalAvailable = availableInventories.Select(x => (int)x.ClosingBalance).LastOrDefault();

                // Check if sufficient balance available
                if (totalAvailable < request.LabelsToPrint)
                {
                    response.ResultFlag = ReturnCodesConstants.Error;
                    response.ResultType = $"Insufficient balance. Available: {totalAvailable}, Requested: {request.LabelsToPrint}";
                    return response;
                }

                // Get label details for additional information
                var labelDetail = await _context.LabelDetails.FirstOrDefaultAsync(x => x.Id == request.LabelId);

                int remainingToPrint = request.LabelsToPrint;
                var reconciliationRecords = new List<LabelPrintReconciliationRegister>();

                // Process each inventory record in FIFO order
                foreach (var inventory in availableInventories)
                {
                    if (remainingToPrint <= 0) break;

                    int availableInThisRecord = inventory.ClosingBalance ?? 0;
                    int toPrintFromThisRecord = Math.Min(remainingToPrint, availableInThisRecord);
                    
                    if (toPrintFromThisRecord > 0)
                    {
                        // Update the closing balance in the inventory record
                        inventory.ClosingBalance = availableInThisRecord - toPrintFromThisRecord;
                        
                        // Create reconciliation register entry for this partial/full consumption
                        var reconciliationRecord = new LabelPrintReconciliationRegister
                        {
                            LabelId = request.LabelId,
                            LabelInventoryId = inventory.LabelInventoryId,
                            LabelSize = request.LabelSize,
                            LabelBatchNumber = inventory.LabelBatchNumber,
                            LabelCode = labelDetail?.LabelCode,
                            ActionDate = DateTime.Now,
                            ReferenceNumber = null,
                            OpeningBalance = availableInThisRecord,
                            NoOfLabelsAdded = 0,
                            NoOfLabelsPrinted = toPrintFromThisRecord,
                            ClosingBalance = inventory.ClosingBalance,
                            RequestedByLogin = _tr?.UserName ?? "System",
                            RequestedOn = DateTime.Now,
                            UserDesignation = _tr?.Designation,
                            Plant = _tr?.UnitCode,
                            Department = _tr?.DeptCode,
                            Block = null,
                            LabelActivityId = labelDetail?.Id
                        };

                        reconciliationRecords.Add(reconciliationRecord);
                        remainingToPrint -= toPrintFromThisRecord;
                    }
                }

                // Save all changes using execution strategy
                var strategy = _context.Database.CreateExecutionStrategy();
                await strategy.ExecuteAsync(async () =>
                {
                    using (var transaction = await _context.Database.BeginTransactionAsync())
                    {
                        try
                        {
                            // Update inventory records
                            _context.LabelInventories.UpdateRange(availableInventories.Where(x => reconciliationRecords.Any(r => r.LabelInventoryId == x.LabelInventoryId)));
                            
                            // Add all reconciliation records
                            _context.LabelPrintReconciliationRegisters.AddRange(reconciliationRecords);
                            
                            await _context.SaveChangesAsync();
                            await transaction.CommitAsync();

                            response.ResultFlag = ReturnCodesConstants.Success;
                        }
                        catch (Exception)
                        {
                            await transaction.RollbackAsync();
                            throw;
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                response.ResultFlag = ReturnCodesConstants.Error;
                response.ResultType = $"Error recording print transaction: {ex.Message}";
            }

            return response;
        }

        public async Task<List<LabelReconciliationListResponseBO>> GetLabelReconciliationHistory(LabelReconciliationHistoryRequestBO request)
        {
            var response = new List<LabelReconciliationListResponseBO>();
            
            try
            {
                // Get all reconciliation records based on the filters
                var reconciliationQuery = _context.LabelPrintReconciliationRegisters.AsQueryable();

                // Apply LabelId filter if provided
                if (request.LabelId.HasValue)
                {
                    reconciliationQuery = reconciliationQuery.Where(x => x.LabelId == request.LabelId.Value || x.LabelId == null || x.LabelId == 0);
                }

                // Get reconciliation records with inventory join for label size filtering
                var query = reconciliationQuery.Where(x=>x.LabelSize == request.LabelSize );

                // Execute query and get raw data
                var rawData = await query
                    .OrderBy(x => x.ActionDate)
                    .ToListAsync();

                // Process data to create the required format
                foreach (var item in rawData)
                {
                    var reconciliationItem = new LabelReconciliationListResponseBO
                    {
                        DateTime = (DateTime)item.ActionDate,
                        OpeningBalance = item.OpeningBalance ?? 0,
                        NoOfLabelsAdded = item.NoOfLabelsAdded ?? 0,
                        NoOfLabelsPrinted = item.NoOfLabelsPrinted ?? 0,
                        ClosingBalance = item.ClosingBalance ?? 0,
                        PerformedBy = item.RequestedByLogin ?? "System",
                        Size = item.LabelSize,
                        LabelCode = item.LabelCode,
                        NoOfLabelsDeducted = item.NoOflabelsDeducted ?? 0,
                    };
                    
                    response.Add(reconciliationItem);
                }
            }
            catch (Exception ex)
            {
            }

            return response;
        }

        public async Task<LabelReconciliationInfoResponseBO> GetLabelReconciliationInfo(LabelReconciliationInfoRequestBO request)
        {
            var response = new LabelReconciliationInfoResponseBO();
            
            try
            {
                // Get label details from LabelDetails table
                var labelDetail = await _context.LabelDetails
                    .FirstOrDefaultAsync(x => x.Id == request.LabelId);

                if (labelDetail == null)
                {
                    response.labelDetails.LabelRefNumberVersionNo = "Label not found";
                    response.labelDetails.NoOfLabelsAvailable = 0;
                    response.labelDetails.NoOfLabelsPrinted = 0;
                    response.LabelReconciliationList = new List<LabelReconciliationListResponseBO>();
                    return response;
                }

                // Calculate total available labels for the label size from LabelInventory
                var totalLabelsAvailable = await _context.LabelInventories
                    .Where(x => x.LabelSize == request.LabelSize)
                    .SumAsync(x => x.ClosingBalance ?? 0);

                var totalLabelsAdded = await _context.LabelInventories
                    .Where(x => x.LabelSize == request.LabelSize)
                    .SumAsync(x => x.NoOfLabels ?? 0);

                var totalLabelsPrinted = await _context.LabelPrintReconciliationRegisters.Where(x=>x.LabelSize == request.LabelSize && x.LabelId == request.LabelId).SumAsync(x=>x.NoOfLabelsPrinted);

                response.labelDetails = new LabelreconInfo()
                {
                    NoOfLabelsAdded = totalLabelsAdded,
                    LabelRefNumberVersionNo = $"{labelDetail.RequestCode}/{labelDetail.VersionNumber}",
                    NoOfLabelsAvailable = totalLabelsAvailable,
                    NoOfLabelsPrinted = (int)totalLabelsPrinted
                };

                //response.labelDetails.LabelRefNumberVersionNo = $"{labelDetail.RequestCode}/{labelDetail.VersionNumber}";
                //response.labelDetails.NoOfLabelsAvailable = totalLabelsAvailable;
                //response.labelDetails.NoOfLabelsPrinted = (int)totalLabelsPrinted;
                //response.labelDetails.NoOfLabelsAdded = totalLabelsAdded;


                // Get reconciliation history for this label ID and label size by calling existing method
                var reconciliationHistoryRequest = new LabelReconciliationHistoryRequestBO
                {
                    LabelId = request.LabelId,
                    LabelSize = request.LabelSize
                };

                var reconciliationHistory = await GetLabelReconciliationHistory(reconciliationHistoryRequest);
                response.LabelReconciliationList = reconciliationHistory ?? new List<LabelReconciliationListResponseBO>();
            }
            catch (Exception ex)
            {
               
            }

            return response;
        }

        public async Task<SearchResults<SearchLabelInventoryResult>> SearchLabelInventory(SearchLabelInventoryFilter filter)
        {
            var searchResults = new SearchResults<SearchLabelInventoryResult>();

            try
            {
                // Start with base query from LabelInventory table
                var query = _context.LabelInventories.AsQueryable();

                // Apply BatchNumber filter
                if (!string.IsNullOrEmpty(filter.BatchNumber))
                {
                    query = query.Where(li => li.LabelBatchNumber != null && li.LabelBatchNumber.Contains(filter.BatchNumber));
                }

                // Apply LabelMaterial filter (assuming LabelSize represents material type)
                if (!string.IsNullOrEmpty(filter.LabelMaterial))
                {
                    query = query.Where(li => li.LabelSize != null && li.LabelSize.Contains(filter.LabelMaterial));
                }

                // Apply advance search across multiple fields
                if (!string.IsNullOrEmpty(filter.AdvanceSearch))
                {
                    query = query.Where(li => 
                        (li.LabelBatchNumber != null && li.LabelBatchNumber.Contains(filter.AdvanceSearch)) ||
                        (li.LabelSize != null && li.LabelSize.Contains(filter.AdvanceSearch)) ||
                        (li.ReferenceCode != null && li.ReferenceCode.Contains(filter.AdvanceSearch)) ||
                        (li.Comments != null && li.Comments.Contains(filter.AdvanceSearch)));
                }

                //// Group by batch and label material to get aggregated data
                //var groupedQuery = query
                //    .Select(g => new
                //    {
                //        BatchNumber = g.LabelBatchNumber,
                //        LabelMaterial = g.LabelSize,
                //        TotalQuantity = g.NoOfLabels,
                //        AvailableQuantity = g.ClosingBalance,
                //        InvDate = g.ActionDate, // First inventory date for this batch
                //        ReferenceNumber = g.ReferenceCode ?? ""
                //    });

                // Get total count before pagination
                //var totalCount = await groupedQuery.CountAsync();

                // Apply ordering and pagination
                var searchResult = await query
                    .OrderByDescending(x => x.ActionDate)
                    .Skip(filter.PageIndex * filter.PageSize)
                    .Take(filter.PageSize)
                    .Select(x => new SearchLabelInventoryResult
                    {
                        BatchNumber = x.LabelBatchNumber ?? "",
                        LabelMaterial = x.LabelSize ?? "",
                        TotalQuantity = x.NoOfLabels ?? 0,
                        AvailableQuantity = x.ClosingBalance ?? 0,
                        InvDate = (DateTime)x.ActionDate,
                        ReferenceNumber = x.ReferenceCode
                    })
                    .ToListAsync();

                searchResults.SearchList = searchResult;
                searchResults.TotalNumberOfRows = searchResult.Count(); ;
                searchResults.PageIndex = filter.PageIndex;
                searchResults.PageSize = filter.PageSize;
            }
            catch (Exception ex)
            {
                searchResults.SearchList = new List<SearchLabelInventoryResult>();
                searchResults.TotalNumberOfRows = 0;
                // You might want to log the exception here
            }

            return searchResults;
        }
    }
}
