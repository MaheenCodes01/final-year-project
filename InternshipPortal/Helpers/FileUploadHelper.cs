using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace InternshipPortal.Helpers
{
    public static class FileUploadHelper
    {
        // Allowed file extensions
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".jfif" };
        private static readonly string[] AllowedDocumentExtensions = { ".pdf", ".doc", ".docx" };

        public static async Task<string> UploadFileAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
                return null;

            // Validate file extension
            string fileExtension = Path.GetExtension(file.FileName).ToLower();

            if (folder == "profiles" || folder == "cnic" || folder == "logos")
            {
                if (!AllowedImageExtensions.Contains(fileExtension))
                {
                    throw new InvalidOperationException($"Only image files ({string.Join(", ", AllowedImageExtensions)}) are allowed for {folder}.");
                }
            }
            else if (folder == "resumes" || folder == "documents")
            {
                if (!AllowedDocumentExtensions.Contains(fileExtension))
                {
                    throw new InvalidOperationException($"Only document files ({string.Join(", ", AllowedDocumentExtensions)}) are allowed for {folder}.");
                }
            }

            // Validate file size (5MB max)
            if (file.Length > 5 * 1024 * 1024)
            {
                throw new InvalidOperationException("File size cannot exceed 5MB.");
            }

            // Generate unique filename
            string fileName = Guid.NewGuid().ToString() + fileExtension;
            string uploadPath = Path.Combine("wwwroot", "uploads", folder);

            // Create directory if it doesn't exist
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            string filePath = Path.Combine(uploadPath, fileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/{folder}/{fileName}";
        }

        public static void DeleteFile(string filePath)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                string fullPath = Path.Combine("wwwroot", filePath.TrimStart('/'));
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
        }

        public static string GetFileExtension(string filePath)
        {
            return Path.GetExtension(filePath);
        }

        public static bool IsImageFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return false;

            string extension = GetFileExtension(filePath).ToLower();
            return AllowedImageExtensions.Contains(extension);
        }

        public static bool IsDocumentFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return false;

            string extension = GetFileExtension(filePath).ToLower();
            return AllowedDocumentExtensions.Contains(extension);

        }
    }
}
