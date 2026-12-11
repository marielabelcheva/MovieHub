using Microsoft.AspNetCore.Http;
using MovieHub.Infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Contracts
{
    public interface IImageService
    {
        public Task<Image> UploadImageAsync(IFormFile? imageFile, string folderName, Guid? movieId);
        public Task<string?> UploadImageAsync(IFormFile? imageFile, string folderName, User user);
        public Task<string?> UploadImageAsync(IFormFile? imageFile, string folderName, Crew crew);
    }
}
