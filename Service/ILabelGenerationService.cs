using ContentStorageService.CommonModels;
using ContentStorageService.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ContentStorageService.Service
{
    public interface ILabelGenerationService
    {
        Task<List<BaseDropdownBO>> GetLabelCodesByModuleId(string moduleId);

        public Task<List<OtherAppsBaseBO>> GetReferenceNumberListByModuleCode(string appCode, string ModuleCode);

        public Task<List<QRCSPacksInfo>> GetLabelGenerationDetailsInfo(QRCSPacksRequestBO request);
        
        /// <summary>
        /// Manages the label generation request by creating a new entry in the LabelGenerationRequest table
        /// </summary>
        /// <param name="input">Label generation request data</param>
        /// <returns>A response containing the result status and generated ID</returns>
        Task<ResponseBo> ManageLabelGenerationRequest(LabelGenerationRequestBO input);
        
        /// <summary>
        /// Updates an existing label generation request
        /// </summary>
        /// <param name="input">Label generation request data with ID</param>
        /// <returns>A response containing the result status</returns>
        Task<ResponseBo> UpdateLabelGenerationRequest(LabelGenerationRequestBO input);
        
        /// <summary>
        /// Gets label generation request information by basicInfoId
        /// </summary>
        /// <param name="basicInfoId">The ID of the basic info record</param>
        /// <returns>Label generation request information</returns>
        Task<LabelGenerationRequestBO> GetLabelGenerationRequestInfo(int basicInfoId);

        /// <summary>
        /// Manages the label generation request items by saving them to the database
        /// </summary>
        /// <param name="input">Contains GenerationRequestId and a list of RequestedLineItemIds</param>
        /// <returns>A response containing the result status</returns>
        Task<ResponseBo> ManageLabelGenerationRequestItems(LabelGenerationRequestItemBO input);

        

        public Task<ResponseBo> ManageAutoLabelGeneration(LabelGenerateBO request);

        Task<SearchResults<SearchLabelGenerationRequestResult>> SearchLabelGenerationRequest(SearchLabelGenerationRequestFilter filter);
    }
}
