using API.Domain.DTOs;
using DAL_Empty.Models;

namespace API.Domain.Service.IService
{
    public interface ITheThaoServices
    {
        Task<List<ProductDetailLiteDto>> GetALLPICKLEBALL();
        Task<List<ProductDetailLiteDto>> GetAllChayBo();
        Task<List<ProductDetailLiteDto>> GetAllTapLuyen();
        Task<List<ProductDetailLiteDto>> GetAllBongRo();
        Task<List<ProductDetailLiteDto>> GetAllCauLong();
        Task<List<ProductDetailLiteDto>> GetAllBongDa();
        Task<List<ProductDetailLiteDto>> GetAllGolf();
        Task<ProductDetailDto> GetId(Guid id);
    }
}
