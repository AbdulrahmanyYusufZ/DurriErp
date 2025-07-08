using System;
using System.Security.Cryptography;
using System.Text;
using System.IO; // ⬅️ أضف هذا السطر

namespace BDMM_System
{
    public class ActivationValidator
    {
        private static string publicKey;

        static ActivationValidator()
        {

            publicKey = File.ReadAllText("publicKey.xml");
        }
        public static bool ValidateActivationCode(string macAddress, string activationCode)
        {
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(publicKey);

                byte[] dataBytes = Encoding.UTF8.GetBytes(macAddress);
                byte[] signatureBytes = Convert.FromBase64String(activationCode);

                return rsa.VerifyData(dataBytes, CryptoConfig.MapNameToOID("SHA256"), signatureBytes);
            }
        }
    }
}
