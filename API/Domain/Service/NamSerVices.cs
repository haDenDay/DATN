using API.Domain.DTOs;
using API.Domain.Service.IService;
using DAL_Empty.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.Service
{
    public class NamSerVices : INamSerVices
    {
        private readonly DbContextApp _context;

        public NamSerVices(DbContextApp context)
        {
            _context = context;
        }
        public async Task<List<ProductDetailLiteDto>> GetAllAo()
        {
            var list = await _context.ProductDetails
                  .Include(p => p.Product)
                  .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Áo")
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

        public async Task<List<ProductDetailLiteDto>> GetAllAoDaiTay()
        {
            var list = await _context.ProductDetails
                   .Include(p => p.Product)
                   .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Áo Dài Tay")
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

        public async Task<List<ProductDetailLiteDto>> GetAllAoLongVu()
        {
            var list = await _context.ProductDetails
                  .Include(p => p.Product)
                  .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Áo Lông Vũ")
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

        public async Task<List<ProductDetailLiteDto>> GetAllBoQuanAo()
        {
            var list = await _context.ProductDetails
                   .Include(p => p.Product)
                   .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Bộ Quần Áo")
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

        public async Task<List<ProductDetailLiteDto>> GetAllBoQuanAoBongRo()
        {
            var list = await _context.ProductDetails
                  .Include(p => p.Product)
                  .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Bộ Quần Áo Bóng Đá")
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

        public async Task<List<ProductDetailLiteDto>> GetAllGiay()
        {
            var list = await _context.ProductDetails
                  .Include(p => p.Product)
                  .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Giày")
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

        public async Task<List<ProductDetailLiteDto>> GetAllGiayBongDa()
        {
            var list = await _context.ProductDetails
                  .Include(p => p.Product)
                  .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Giày Bóng Đá")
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

        public async Task<List<ProductDetailLiteDto>> GetALLGiayBongRo()
        {
            var list = await _context.ProductDetails
              .Include(p => p.Product)
              .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Giày Bóng Rổ")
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

        public async Task<List<ProductDetailLiteDto>> GetAllGiayCauLong()
        {
            var list = await _context.ProductDetails
              .Include(p => p.Product)
              .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Giày Cầu Lông")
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

        public async Task<List<ProductDetailLiteDto>> GetAllGiayChayBo()
        {
            var list = await _context.ProductDetails
               .Include(p => p.Product)
               .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Giày Chạy Bộ")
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

        public async Task<List<ProductDetailLiteDto>> GetAllGiayThoiTrang()
        {
            var list = await _context.ProductDetails
              .Include(p => p.Product)
              .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Giày Thởi Trang")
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

        public async Task<List<ProductDetailLiteDto>> GetAllGio()
        {
            var list = await _context.ProductDetails
              .Include(p => p.Product)
              .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Áo Gió")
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

        public async Task<List<ProductDetailLiteDto>> GetAllNi()
        {
            var list = await _context.ProductDetails
               .Include(p => p.Product)
               .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Áo Nỉ")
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
        public async Task<List<ProductDetailLiteDto>> GetTShirt()
        {
            var list = await _context.ProductDetails
               .Include(p => p.Product)
               .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Áo T-Shirt")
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

        public async Task<List<ProductDetailLiteDto>> GetAllPolo()
        {
            var list = await _context.ProductDetails
              .Include(p => p.Product)
              .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Áo Polo")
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

        public async Task<List<ProductDetailLiteDto>> GetAllQuan()
        {
            var list = await _context.ProductDetails
               .Include(p => p.Product)
               .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Quần")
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

        public async Task<List<ProductDetailLiteDto>> GetAllQuanGio()
        {
            var list = await _context.ProductDetails
                .Include(p => p.Product)
                .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Quần Gió")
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

        public async Task<List<ProductDetailLiteDto>> GetAllQuanNi()
        {
            var list = await _context.ProductDetails
               .Include(p => p.Product)
               .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Quần Nỉ")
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

        public async Task<List<ProductDetailLiteDto>> GetALLQuanShort()
        {
            var list = await _context.ProductDetails
               .Include(p => p.Product)
               .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Quần Short")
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

        public async Task<List<ProductDetailLiteDto>> GetBoQuanAoCauLong()
        {
            var list = await _context.ProductDetails
                .Include(p => p.Product)
                .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Bộ Quần Áo Cầu Lông")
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
