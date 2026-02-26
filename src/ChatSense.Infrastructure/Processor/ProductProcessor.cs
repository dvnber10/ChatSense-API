using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces.External;
using ChatSense.Application.Interfaces.IProcessor;
using ChatSense.Infrastructure.DTOs.Product;
using Microsoft.VisualBasic;

namespace ChatSense.Infrastructure.Processor
{
    public class ProductProcessor : IPreProcessor<ProductCreateDTO>
    {
        public readonly ICloudinaryInterface _cloudinary;
        public ProductProcessor(ICloudinaryInterface cloudinary)
        {
            _cloudinary = cloudinary;
        }
        public async Task<ProductCreateDTO> Process(ProductCreateDTO request)
        {
            if (request.Image != null)
            {
                (var url, var id) = await _cloudinary.UploadAsync(request.Image, request.Name, "image/", "product");
                request.ImageUrl = url;
                request.IdImage = id;
                return request;
            }
            return request;
        }
    }
}