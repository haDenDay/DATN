using API.Domain.DTOs;

namespace API.Domain.Service.IService
{
    public interface INamSerVices
    {
        Task<List<ProductDetailLiteDto>> GetAllAo();
        Task<List<ProductDetailLiteDto>> GetTShirt();
        Task<List<ProductDetailLiteDto>> GetAllPolo();
        Task<List<ProductDetailLiteDto>> GetAllGio();
        Task<List<ProductDetailLiteDto>> GetAllNi();
        Task<List<ProductDetailLiteDto>> GetAllAoDaiTay();
        Task<List<ProductDetailLiteDto>> GetAllAoLongVu();


        Task<List<ProductDetailLiteDto>> GetAllQuan();
        Task<List<ProductDetailLiteDto>> GetALLQuanShort();
        Task<List<ProductDetailLiteDto>> GetAllQuanNi();
        Task<List<ProductDetailLiteDto>> GetAllQuanGio();


        Task<List<ProductDetailLiteDto>> GetAllGiay();
        Task<List<ProductDetailLiteDto>> GetAllGiayThoiTrang();
        Task<List<ProductDetailLiteDto>> GetAllGiayChayBo();
        Task<List<ProductDetailLiteDto>> GetAllGiayCauLong();
        Task<List<ProductDetailLiteDto>> GetALLGiayBongRo();
        Task<List<ProductDetailLiteDto>> GetAllGiayBongDa();


        Task<List<ProductDetailLiteDto>> GetAllBoQuanAo();
        Task<List<ProductDetailLiteDto>> GetAllBoQuanAoBongRo();
        Task<List<ProductDetailLiteDto>> GetBoQuanAoCauLong();

        Task<ProductDetailDto> GetId(Guid id);


    }
}
