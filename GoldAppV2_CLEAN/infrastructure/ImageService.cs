namespace GoldAppV2.Infrastructure
{
    /// <summary>
    /// Saves Base64 images from browser to disk.
    /// Folder: wwwroot/uploads/buyrecords/{recordId_no_dashes}/
    ///
    /// FIX: SaveSingleBuyImage now strips dashes from recordId to match
    ///      the same folder convention used by SaveBuyImages, so Create
    ///      and Edit always read/write to the same physical folder.
    /// </summary>
    public class ImageService
    {
        private readonly IWebHostEnvironment _env;

        public ImageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        /// <summary>
        /// Normalises a RecordId to a safe folder name by stripping dashes and
        /// slashes.  e.g. "G-BUY-0001" → "GBUY0001"
        /// Used consistently by both SaveBuyImages and SaveSingleBuyImage.
        /// </summary>
        private static string ToFolderName(string recordId) =>
            recordId.Replace("-", "").Replace("/", "");

        // ─────────────────────────────────────────────────────────────────────
        /// <summary>
        /// Saves all six document images for a new buy record.
        /// Returns paths relative to wwwroot for storing in the DB.
        /// </summary>
        public BuyImagePaths SaveBuyImages(
            string recordId,
            string? photoBase64,
            string? aadhaarBase64,
            string? jewelryBase64,
            string? sigPhotoBase64,
            string? signatureBase64,
            string? othersBase64)
        {
            var folderName = ToFolderName(recordId);
            var relFolder = Path.Combine("uploads", "buyrecords", folderName);
            var absFolder = Path.Combine(_env.WebRootPath, relFolder);

            if (!Directory.Exists(absFolder))
                Directory.CreateDirectory(absFolder);

            return new BuyImagePaths
            {
                PhotoPath = SaveImage(photoBase64, absFolder, relFolder, "photo", "jpg"),
                AadhaarPath = SaveImage(aadhaarBase64, absFolder, relFolder, "aadhaar", "jpg"),
                JewelryPath = SaveImage(jewelryBase64, absFolder, relFolder, "jewelry", "jpg"),
                SigPhotoPath = SaveImage(sigPhotoBase64, absFolder, relFolder, "sigphoto", "jpg"),
                SignaturePath = SaveImage(signatureBase64, absFolder, relFolder, "signature", "png"),
                OthersPath = SaveImage(othersBase64, absFolder, relFolder, "others", "jpg"),
            };
        }

        // ─────────────────────────────────────────────────────────────────────
        /// <summary>
        /// Saves ONE base64 image for an existing buy record (used by Edit).
        /// Returns the web-relative path, e.g. /uploads/buyrecords/GBUY0001/others.jpg
        ///
        /// FIX: recordId is now normalised with ToFolderName() so the folder
        ///      path matches the one created by SaveBuyImages during Create.
        /// </summary>
        public string SaveSingleBuyImage(string recordId, string slotName, string base64Data)
        {
            // Strip data-URL prefix if present  (e.g. "data:image/jpeg;base64,...")
            var comma = base64Data.IndexOf(',');
            var raw = comma >= 0 ? base64Data[(comma + 1)..] : base64Data;

            // Determine extension from MIME type (default jpeg)
            string ext = "jpg";
            if (comma >= 0)
            {
                var mime = base64Data[..comma];
                if (mime.Contains("png")) ext = "png";
                if (mime.Contains("webp")) ext = "webp";
            }

            // FIX: use the same normalised folder name as SaveBuyImages
            var folderName = ToFolderName(recordId);
            var folder = Path.Combine(_env.WebRootPath, "uploads", "buyrecords", folderName);
            Directory.CreateDirectory(folder);

            var fileName = $"{slotName}.{ext}";
            File.WriteAllBytes(Path.Combine(folder, fileName), Convert.FromBase64String(raw));

            // FIX: return path using the normalised folderName
            return $"/uploads/buyrecords/{folderName}/{fileName}";
        }

        // ─────────────────────────────────────────────────────────────────────
        /// <summary>
        /// Saves the identity-proof slot, which can hold SEVERAL images.
        ///
        /// <paramref name="entries"/> is the ordered list shown in the UI. Each entry is
        /// either a data-URL (a newly captured image) or an already-saved web path
        /// (an image the user kept). New images are written as aadhaar.jpg /
        /// aadhaar_2.jpg / aadhaar_3.jpg … reusing only indexes that are free, so a
        /// kept image is never overwritten.
        ///
        /// Returns the paths joined with commas for the single AadhaarPath column,
        /// or null when there are no images.
        /// </summary>
        public string? SaveIdentityImages(string recordId, IEnumerable<string> entries)
        {
            var list = entries
                .Where(e => !string.IsNullOrWhiteSpace(e))
                .Take(MaxIdentityImages)
                .ToList();

            if (list.Count == 0)
                return null;

            var folderName = ToFolderName(recordId);
            var relFolder = $"uploads/buyrecords/{folderName}";
            var absFolder = Path.Combine(_env.WebRootPath, "uploads", "buyrecords", folderName);
            Directory.CreateDirectory(absFolder);

            // Indexes already taken by the images the user chose to keep.
            var usedIndexes = new HashSet<int>(
                list.Where(e => !IsDataUrl(e)).Select(IdentityIndexOf).Where(i => i > 0));

            var saved = new List<string>();
            int nextIndex = 1;

            foreach (var entry in list)
            {
                if (!IsDataUrl(entry))
                {
                    saved.Add(entry);
                    continue;
                }

                while (usedIndexes.Contains(nextIndex)) nextIndex++;
                usedIndexes.Add(nextIndex);

                var comma = entry.IndexOf(',');
                var mime = comma >= 0 ? entry[..comma] : "";
                var ext = mime.Contains("png") ? "png" : mime.Contains("webp") ? "webp" : "jpg";
                var fileName = (nextIndex == 1 ? "aadhaar" : $"aadhaar_{nextIndex}") + "." + ext;

                try
                {
                    var bytes = Convert.FromBase64String(comma >= 0 ? entry[(comma + 1)..] : entry);
                    File.WriteAllBytes(Path.Combine(absFolder, fileName), bytes);
                    saved.Add($"/{relFolder}/{fileName}");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[ImageService] Failed to save {fileName}: {ex.Message}");
                }
            }

            if (saved.Count == 0)
                return null;

            // AadhaarPath is NVARCHAR(300) — drop trailing paths that would not fit.
            while (saved.Count > 1 && string.Join(",", saved).Length > AadhaarPathMaxLength)
                saved.RemoveAt(saved.Count - 1);

            var result = string.Join(",", saved);
            return result.Length > AadhaarPathMaxLength ? result[..AadhaarPathMaxLength] : result;
        }

        /// <summary>Upper bound on identity images, chosen so the joined paths fit AadhaarPath.</summary>
        public const int MaxIdentityImages = 6;

        private const int AadhaarPathMaxLength = 300;

        private static bool IsDataUrl(string value) =>
            value.StartsWith("data:", StringComparison.OrdinalIgnoreCase);

        /// <summary>"…/aadhaar.jpg" → 1, "…/aadhaar_3.png" → 3, anything else → 0.</summary>
        private static int IdentityIndexOf(string path)
        {
            var name = Path.GetFileNameWithoutExtension(path);
            if (string.Equals(name, "aadhaar", StringComparison.OrdinalIgnoreCase)) return 1;

            var underscore = name.LastIndexOf('_');
            return underscore >= 0 && int.TryParse(name[(underscore + 1)..], out var n) ? n : 0;
        }

        // ─────────────────────────────────────────────────────────────────────
        /// <summary>
        /// Deletes the entire image folder for a buy record.
        /// Called when the record is deleted.
        /// </summary>
        public void DeleteBuyImages(string recordId)
        {
            try
            {
                var absFolder = Path.Combine(
                    _env.WebRootPath, "uploads", "buyrecords", ToFolderName(recordId));

                if (Directory.Exists(absFolder))
                    Directory.Delete(absFolder, recursive: true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ImageService] Failed to delete folder: {ex.Message}");
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // Private helper — converts one Base64 string to a file on disk.
        // Returns the web-relative path or null if base64 is empty/invalid.
        // ─────────────────────────────────────────────────────────────────────
        private static string? SaveImage(
            string? base64,
            string absFolder,
            string relFolder,
            string fileName,
            string ext)
        {
            if (string.IsNullOrWhiteSpace(base64))
                return null;

            try
            {
                // Strip data:image/xxx;base64, prefix if present
                var data = base64;
                if (data.Contains(','))
                    data = data[(data.IndexOf(',') + 1)..];

                var bytes = Convert.FromBase64String(data);
                var absPath = Path.Combine(absFolder, $"{fileName}.{ext}");
                File.WriteAllBytes(absPath, bytes);

                // Forward slashes for browser
                return $"/{relFolder.Replace("\\", "/")}/{fileName}.{ext}";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ImageService] Failed to save {fileName}: {ex.Message}");
                return null;
            }
        }
    }

    /// <summary>Holds all six saved image paths for a buy record.</summary>
    public class BuyImagePaths
    {
        public string? PhotoPath { get; set; }
        public string? AadhaarPath { get; set; }
        public string? JewelryPath { get; set; }
        public string? SigPhotoPath { get; set; }
        public string? SignaturePath { get; set; }
        public string? OthersPath { get; set; }
    }
}