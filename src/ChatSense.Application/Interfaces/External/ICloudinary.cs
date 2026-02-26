using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChatSense.Application.Interfaces.External
{
    public interface ICloudinaryInterface
    {
        Task<(string Url, string Id)> UploadAsync(Stream file, string FileName, string Content, string Folder);
        Task<bool> DeleteMediaAsync(string publicId, string resourceType = "image");
    }
}