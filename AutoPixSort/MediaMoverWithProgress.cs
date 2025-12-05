using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace AutoPixSort
{
    public class MediaMoverWithProgress
    {
        private static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp"];
        private static readonly string[] VideoExtensions = [".mp4", ".avi", ".mov", ".mkv", ".wmv"];

        private readonly HashSet<string> imageHashes = new();
        private readonly HashSet<string> videoHashes = new();

        public void MoveMediaWithETA(string sourceRoot, string imageTargetDir, string videoTargetDir,
            IProgress<(int percent, string currentFile, int index, int total, long processedBytes, long totalBytes)>? progress)
        {
            var allFiles = Directory.EnumerateFiles(sourceRoot, "*.*", SearchOption.AllDirectories).ToList();
            int total = allFiles.Count;
            int index = 0;

            Directory.CreateDirectory(imageTargetDir);
            Directory.CreateDirectory(videoTargetDir);

            long totalBytes = allFiles.Sum(f => new FileInfo(f).Length);
            long processedBytes = 0;

            foreach (var file in allFiles)
            {
                string ext = Path.GetExtension(file).ToLowerInvariant();
                string hash = ComputeFileHash(file);
                string? targetDir = null;
                HashSet<string>? hashSet = null;

                if (ImageExtensions.Contains(ext)) { targetDir = imageTargetDir; hashSet = imageHashes; }
                else if (VideoExtensions.Contains(ext)) { targetDir = videoTargetDir; hashSet = videoHashes; }

                long fileSize = new FileInfo(file).Length;

                if (targetDir != null && hashSet != null)
                {
                    try
                    {
                        if (hashSet.Contains(hash)) File.Delete(file);
                        else
                        {
                            string targetPath = Path.Combine(targetDir, Path.GetFileName(file));
                            if (File.Exists(targetPath)) File.Delete(targetPath);
                            File.Move(file, targetPath);
                            hashSet.Add(hash);
                        }
                    }
                    catch { }
                }

                processedBytes += fileSize;
                index++;
                int percent = (int)((double)index / total * 100);
                progress?.Report((percent, file, index, total, processedBytes, totalBytes));
            }
        }

        private string ComputeFileHash(string filePath)
        {
            using var sha256 = SHA256.Create();
            using var stream = File.OpenRead(filePath);
            byte[] hash = sha256.ComputeHash(stream);
            return Convert.ToHexString(hash);
        }
    }
}
