using API.Domain.DTOs;
using DAL_Empty.Models;

namespace API.Domain.Service.IService
{
    public interface IThoiTrangSerVices
    {
        Task<List<ProductDetailLiteDto>> GetALLWADE();
        Task<List<ProductDetailLiteDto>> GetAllBADFIVE();
        Task<List<ProductDetailLiteDto>> GetAllLIFESTYLE();
        Task<List<ProductDetailLiteDto>> GetAllISAAC();
        Task<List<ProductDetailLiteDto>> GetAllBeTrai();
        Task<List<ProductDetailLiteDto>> GetAllBeGai();
        Task<List<ProductDetailLiteDto>> GetAllOUTLETPICKLEBALL();
        Task<ProductDetailDto> GetId(Guid id);

    }
}
