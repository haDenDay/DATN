using API.Domain.DTOs;
using API.Domain.Service.IService;
using DAL_Empty.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace API.Domain.Service
{
    public class ThoiTrangServices : IThoiTrangSerVices
    {
        private readonly DbContextApp _context;

        public ThoiTrangServices(DbContextApp context)
        {
            _context = context;
        }

        public async Task<List<ProductDetailLiteDto>> GetAllBADFIVE()
        {
            var list = await _context.ProductDetails
                 .Include(p => p.Product)
                 .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "BADFIVE")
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

        public async Task<List<ProductDetailLiteDto>> GetAllBeGai()
        {
            var list = await _context.ProductDetails
                 .Include(p => p.Product)
                 .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Bé Gái")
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

        public async Task<List<ProductDetailLiteDto>> GetAllBeTrai()
        {
            var list = await _context.ProductDetails
                 .Include(p => p.Product)
                 .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "Bé Trai")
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

        public async Task<List<ProductDetailLiteDto>> GetAllISAAC()
        {
            var list = await _context.ProductDetails
                 .Include(p => p.Product)
                 .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "ISAAC")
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

        public async Task<List<ProductDetailLiteDto>> GetAllLIFESTYLE()
        {
            var list = await _context.ProductDetails
                 .Include(p => p.Product)
                 .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "LIFESTYLE")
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

        public async Task<List<ProductDetailLiteDto>> GetAllOUTLETPICKLEBALL()
        {
            var list = await _context.ProductDetails
                  .Include(p => p.Product)
                  .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "OUTLETPICKLEBALL")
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

        public async Task<List<ProductDetailLiteDto>> GetALLWADE()
        {
            var list = await _context.ProductDetails
                 .Include(p => p.Product)
                 .Include(p => p.Images).Where(p => p.Product != null && p.Product.Name == "WADE")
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
