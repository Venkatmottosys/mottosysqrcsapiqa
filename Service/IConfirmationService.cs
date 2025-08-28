using ContentStorageService.CommonModels;

namespace ContentStorageService.Service
{
    public interface IConfirmationService
    {
        public Task<ResponseBo> ConfirmLabelGenerationModule(int basicInfoId, int requestID);

        public Task<ResponseBo> UpdateLabelGenerationRequestStatus(UpdateRequestStatusBO obj);
    }
}
