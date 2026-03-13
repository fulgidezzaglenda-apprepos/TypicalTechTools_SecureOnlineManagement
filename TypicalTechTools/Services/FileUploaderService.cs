using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Hosting;
using System.IO;

namespace TypicalTechTools.Services
{
    public class FileUploaderService
    {
        private readonly string _filePath;
        private readonly EncryptionService _encryptionService;
        public FileUploaderService(IWebHostEnvironment env, EncryptionService encryption)
        {
            _filePath = Path.Combine(env.WebRootPath, "Uploads");
            _encryptionService = encryption;
        }

        public void SaveFile(IFormFile file)
        {
            //Create variable to hold our file name
            string fileName = file.FileName;
            //Create variable to holdour file contents once converted to a byte array.
            byte[] fileContents;
            //Create a memory stream to convert the file contents to a byte array.
            using (MemoryStream memStream = new MemoryStream())
            {
                //Pass the file into the memory stream.
                file.CopyTo(memStream);
                //Get the file contents back out of the stream as a byte array.
                fileContents = memStream.ToArray();
            }

            //Pass the file contents to the encryption service to be encrypted and get back the encrypted data.
            byte[] encryptedData = _encryptionService.EncrypData(fileContents);

            //Create a memory array to manage the encrypted data for file writing.
            using (MemoryStream memStream = new MemoryStream(encryptedData))
            {
                //Combine the filepath and file name to get the complete file path.
                string fullFilePath = Path.Combine(_filePath, fileName);
                //Create a file stream to store the encrypted file in our directory back in the files format.
                using (FileStream fileStream = new FileStream(fullFilePath, FileMode.Create))
                {
                    //Pass the byte array of file data throigh from the memory stream and through the file
                    //stream to the specified location.
                    memStream.WriteTo(fileStream);
                }
            }
        }

        //This is for the downloadong the files in the homepage of the webpage   ----- Glenda ------
        private FileInfo LoadFile(string fileName)
        {
            //Gets the directory details up to the uploads folder.
            DirectoryInfo directoryInfo = new DirectoryInfo(_filePath);
            //Cycle through the directory to see if the fileName exists.
            if (directoryInfo.EnumerateFiles().Any(f => f.Name.Equals(fileName, StringComparison.OrdinalIgnoreCase)))
            {
                //Retrieve the file and return it to where the method was called from.
                return directoryInfo.EnumerateFiles().Where(f => f.Name.Equals(fileName, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
            }
            //Return null if it doesn't exist.
            return null;
        }

        private byte[] ReadFileIntoMemory (string filename)
        {
            //Getthe file details from the storage location.
            var file = LoadFile(filename);
            //If the file retrieval returned nothing, this method will return nothing.
            if (file == null)
            {
                return null;
            }
            //Open a memory stream to manage the data of the file.
            using (var memStream = new MemoryStream())
            {
                using (var fileStream = File.OpenRead(file.FullName))
                {
                    //Copy the file into the memory stream, this will break it down into bytes.
                    fileStream.CopyTo(memStream);
                    //Return the bytes from the memory stream as an array.
                    return memStream.ToArray();
                }
            }
        }

        public byte[] DownloadFile (string fileName)
        {
            //Get the selected file from the upload folder.
            var encryptedFile = ReadFileIntoMemory(fileName);
            //If the file didn't exist or it was empty.
            if (encryptedFile == null || encryptedFile.Length == 0)
            {
                return null;
            }

            //Pass the encrypted file to the encryption service to be decrypted.
            //This part need to be added to tech tools for decryting the file   ----- Glenda ------
            var decryptedData = _encryptionService.DecryptData(encryptedFile);
            //Return the file after it is decrypted.
            return decryptedData;
        }
    }
}
