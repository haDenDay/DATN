using API.Domain.DTOs;
using API.Domain.Service.IService;
using DAL_Empty.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.Service
{
    public class TheThaoServices : ITheThaoServices
    {
        private readonly DbContextApp _context;

        public TheThaoServices(DbContextApp context)
        {
            _context = context;
        }

        public async Task<List<ProductDetailLiteDto>> GetAllBongDa()
        {
            var list = await _context.ProductDetails
                 .Include(p => p.Product)
                 .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Bóng Đá")
                 .ToListAsync();

            var result = list.Select(p => new ProductDetailLiteDto
            {
                ProductDetailName = p.Name,
                ProductName = p.Product?.Name ?? string.Empty,
                Price = p.Price,
                ImageUrls = p.Images?.Select(i => i.Url).ToList() ?? new List<string>()
            }).ToList();

            return result;

        }

        public async Task<List<ProductDetailLiteDto>> GetAllBongRo()
        {
            var list = await _context.ProductDetails
                 .Include(p => p.Product)
                 .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Bóng Rổ")
                 .ToListAsync();

            var result = list.Select(p => new ProductDetailLiteDto
            {
                ProductDetailName = p.Name,
                ProductName = p.Product?.Name ?? string.Empty,
                Price = p.Price,
                ImageUrls = p.Images?.Select(i => i.Url).ToList() ?? new List<string>()
            }).ToList();

            return result;
        }

        public async Task<List<ProductDetailLiteDto>> GetAllCauLong()
        {
            var list = await _context.ProductDetails
                 .Include(p => p.Product)
                 .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Cầu Lông")
                 .ToListAsync();

            var result = list.Select(p => new ProductDetailLiteDto
            {
                ProductDetailName = p.Name,
                ProductName = p.Product?.Name ?? string.Empty,
                Price = p.Price,
                ImageUrls = p.Images?.Select(i => i.Url).ToList() ?? new List<string>()
            }).ToList();

            return result;
        }

        public async Task<List<ProductDetailLiteDto>> GetAllChayBo()
        {
            var list = await _context.ProductDetails
                 .Include(p => p.Product)
                 .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Chạy Bộ")
                 .ToListAsync();

            var result = list.Select(p => new ProductDetailLiteDto
            {
                ProductDetailName = p.Name,
                ProductName = p.Product?.Name ?? string.Empty,
                Price = p.Price,
                ImageUrls = p.Images?.Select(i => i.Url).ToList() ?? new List<string>()
            }).ToList();

            return result;
        }

        public async Task<List<ProductDetailLiteDto>> GetAllGolf()
        {
            var list = await _context.ProductDetails
                 .Include(p => p.Product)
                 .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Golf")
                 .ToListAsync();

            var result = list.Select(p => new ProductDetailLiteDto
            {
                ProductDetailName = p.Name,
                ProductName = p.Product?.Name ?? string.Empty,
                Price = p.Price,
                ImageUrls = p.Images?.Select(i => i.Url).ToList() ?? new List<string>()
            }).ToList();

            return result;
        }

        public async Task<List<ProductDetailLiteDto>> GetALLPICKLEBALL()
        {
            var list = await _context.ProductDetails
                .Include(p => p.Product)
                .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "PICKLEBALL")
                .ToListAsync();

            var result = list.Select(p => new ProductDetailLiteDto
            {
                ProductDetailName = p.Name,
                ProductName = p.Product?.Name ?? string.Empty,
                Price = p.Price,
                ImageUrls = p.Images?.Select(i => i.Url).ToList() ?? new List<string>()
            }).ToList();

            return result;
        }

        public async Task<List<ProductDetailLiteDto>> GetAllTapLuyen()
        {
            var list = await _context.ProductDetails
                .Include(p => p.Product)
                .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Tập Luyện")
                .ToListAsync();

            var result = list.Select(p => new ProductDetailLiteDto
            {
                ProductDetailName = p.Name,
                ProductName = p.Product?.Name ?? string.Empty,
                Price = p.Price,
                ImageUrls = p.Images?.Select(i => i.Url).ToList() ?? new List<string>()
            }).ToList();

            return result;
        }

        public async Task<ProductDetailDto> GetId(Guid id)
        {
            var detail = await _context.ProductDetails
                 .Include(p => p.Brand)
                 .Include(p => p.Color)
                 .Include(p => p.Size)
                 .Include(p => p.Material)
                 .Include(p => p.Category)
                 .Include(p => p.Origin)
                 .Include(p => p.Supplier)
                 .FirstOrDefaultAsync(p => p.Id == id);
           var result = detail?.ToDto();
                 return result;
        }
    }
}
