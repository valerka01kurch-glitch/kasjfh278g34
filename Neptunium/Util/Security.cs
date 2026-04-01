using System.Diagnostics;
using System.IO;
using System.Net;

namespace Neptunium.Util
{
    public static class Security
    {
        public static string EncodePassword(string password, string key)
        {
            using (Process process = new Process
            {
                StartInfo =
                {
                    FileName = "php",
                    UseShellExecute = false,
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                }
            })
            {
                process.Start();

                var reader = process.StandardOutput;
                var writer = process.StandardInput;
                writer.WriteLine(File.ReadAllText(@"D:\Development\TimeZero\encryptor.php") +
                                 "<?php echo Encryptor::encrypt(\"" + password + "\", \"" + key + "\"); ?>");

                return reader.ReadToEnd();
            }
        }
    }
}