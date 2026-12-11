using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using MovieHub.Core.Contracts;
using MovieHub.Infrastructure.Data;
using MovieHub.Infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Services
{
    public class ImageService(Cloudinary cloudinary, ApplicationDbContext dbContext) : IImageService
    {
        private readonly Cloudinary cloudinary = cloudinary;
        private readonly ApplicationDbContext dbContext = dbContext;

        public async Task<Image> UploadImageAsync(IFormFile? imageFile, string folderName, Guid? movieId)
        {
            using var stream = imageFile?.OpenReadStream();

            Image image = new() { Id = Guid.NewGuid() };

            var uploadParams = new ImageUploadParams() { File = new FileDescription(image.Id.ToString(), stream), Folder = folderName };
            var uploadResult = await this.cloudinary.UploadAsync(uploadParams);

            if (uploadResult.Error != null)
            {
                throw new InvalidOperationException(uploadResult.Error.Message);
            }

            image.URL = uploadResult?.SecureUrl.ToString();
            image.MovieId = movieId;

            await this.dbContext.Images.AddAsync(image);
            await this.dbContext.SaveChangesAsync();

            return image;
        }

        public async Task<string?> UploadImageAsync(IFormFile? imageFile, string folderName, User user)
        {
            using var stream = imageFile?.OpenReadStream();

            var uploadParams = new ImageUploadParams() { File = new FileDescription(user.Id, stream), Folder = folderName };
            var uploadResult = await this.cloudinary.UploadAsync(uploadParams);

            if (uploadResult.Error != null)
            {
                throw new InvalidOperationException(uploadResult.Error.Message);
            }

            user.ProfilePictureUrl = uploadResult?.SecureUrl.ToString();

            await this.dbContext.SaveChangesAsync();

            return user.ProfilePictureUrl;
        }

        public async Task<string?> UploadImageAsync(IFormFile? imageFile, string folderName, Crew crew)
        {
            using var stream = imageFile?.OpenReadStream();

            var uploadParams = new ImageUploadParams() { File = new FileDescription(crew.Id.ToString(), stream), Folder = folderName };
            var uploadResult = await this.cloudinary.UploadAsync(uploadParams);

            if (uploadResult.Error != null)
            {
                throw new InvalidOperationException(uploadResult.Error.Message);
            }

            crew.ImageUrl = uploadResult?.SecureUrl.ToString();

            await this.dbContext.SaveChangesAsync();

            return crew.ImageUrl;
        }
    }
}
