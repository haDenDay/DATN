using API.Domain.DTOs;
using DAL_Empty.Models;
using System.Runtime.CompilerServices;

namespace API.Domain.Extentions
{
    public static class ProductDetailLiteExtension
    {
        public static ProductDetailLiteDto ToDto(this ProductDetail productDetail)
        {
            return new ProductDetailLiteDto
            {
                ProductDetailName = productDetail.Name,
                Price = productDetail.Price,
                ProductId = productDetail.ProductId,
                ProductName = productDetail.Product?.Name ?? string.Empty,
                ImageUrls = productDetail.Images?.Select(u => u.Url).ToList()?? new List<string>(),
            };
        }
    }
}
