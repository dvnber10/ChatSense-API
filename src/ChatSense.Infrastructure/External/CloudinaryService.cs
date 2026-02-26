using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces.External;
using ChatSense.Infrastructure.Settings;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;

namespace ChatSense.Infrastructure.External
{
    public class CloudinaryService : ICloudinaryInterface
    {
        public Cloudinary _cloudinary;
        public CloudinaryService(IOptions<CloudinarySettings> settings)
        {

            _cloudinary = new Cloudinary(settings.Value.Url);
            _cloudinary.Api.Secure = true;
        }

        public async Task<bool> DeleteMediaAsync(string publicId, string resourceType = "image")
        {
            var deleteParams = new DeletionParams(publicId)
            {
                ResourceType = resourceType == "video" ? ResourceType.Video : ResourceType.Image
            };
            var result = await _cloudinary.DestroyAsync(deleteParams);
            return result.Result == "ok";
        }

        public async Task<(string Url, string Id)> UploadAsync(Stream file, string FileName, string contentType, string folder)
        {
            if (file == null || file.Length == 0) return new("", "");

            UploadResult uploadResult;

            if (contentType.StartsWith("video/"))
            {
                var videoParams = new VideoUploadParams
                {
                    File = new FileDescription(FileName, file),
                    Folder = folder,
                    UseFilename = true,
                    Overwrite = true
                };
                uploadResult = await _cloudinary.UploadAsync(videoParams);
            }
            else if (contentType.StartsWith("image/"))
            {
                var imageParams = new ImageUploadParams
                {
                    File = new FileDescription(FileName, file),
                    Folder = folder,
                    UseFilename = true,
                    Overwrite = true
                };
                uploadResult = await _cloudinary.UploadAsync(imageParams);
            }
            else throw new Exception("Formato no permitido");
            if (uploadResult.SecureUrl == null) throw new Exception(uploadResult.Error.Message);

            return (uploadResult.SecureUrl.ToString(), uploadResult.PublicId);
        }
    }
}