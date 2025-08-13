using Cryptography.Orchestration.Interface;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using System.Security.Cryptography;
using System.Runtime.Caching;
using Microsoft.IdentityModel.Tokens;

namespace Cryptography.Orchestration.Implementation
{
    public class Crypt : ICryptography
    {

        private IConfiguration _config;
        private string AES_cachekey_cryptkey = "key";
        private string AES_cachekey_IV = "IV"; 

        public Crypt(IConfiguration config)
        {
            _config = config;
        }

        public string Decrypt(string encryptedText)
        {
            //byte[] encrypted;

            string plaintext = "";

            using (Aes aesObj = Aes.Create())
            {
                aesObj.KeySize = 128;
                aesObj.Key = Encoding.UTF8.GetBytes(GetKey());
                aesObj.IV = Encoding.UTF8.GetBytes(GetIV());
                aesObj.Mode = CipherMode.ECB;
                aesObj.Padding = PaddingMode.PKCS7;
                



                ICryptoTransform cryptoTransform = aesObj.CreateDecryptor(aesObj.Key, aesObj.IV);

                using (MemoryStream memoryStream = new MemoryStream(Base64UrlEncoder.DecodeBytes(encryptedText)))
                {

                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Read))
                    {

                        using (StreamReader streamReader = new StreamReader(cryptoStream))
                        {

                            plaintext = streamReader.ReadToEnd();

                        }



                    }

                    

                }

            }


            return plaintext;
        }

        public string Encrypt(string plainText)
        {
            byte[] encrypted;

            using (Aes aesObj = Aes.Create()) {

                aesObj.KeySize = 128;
                aesObj.Key = Encoding.UTF8.GetBytes(GetKey());
                aesObj.IV = Encoding.UTF8.GetBytes(GetIV());
                aesObj.Mode = CipherMode.ECB;
                aesObj.Padding = PaddingMode.PKCS7;
                
                
                ICryptoTransform cryptoTransform = aesObj.CreateEncryptor(aesObj.Key,aesObj.IV);

                using (MemoryStream memoryStream = new MemoryStream()) {

                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream,cryptoTransform,CryptoStreamMode.Write)) {

                        using (StreamWriter streamWriter = new StreamWriter(cryptoStream)) { 
                        
                              streamWriter.Write(plainText);
                        
                        }
                    
                    
                    
                    }
                    
                    encrypted = memoryStream.ToArray();

                }
                 
            }
            

            //return Encoding.UTF8.GetString(encrypted);
            return Base64UrlEncoder.Encode(encrypted);
        }

        private string GetKey() { 
        
            MemoryCache cache = MemoryCache.Default;

            if (cache.Contains(AES_cachekey_cryptkey))
            {

                return (string)cache.Get(AES_cachekey_cryptkey);

            }
            else {


                using (SqlConnection con = new SqlConnection(_config.GetConnectionString("ConnectionStringAuthNZ")))
                {

                    List<string> key = con.Query<string>("SELECT KeyValue FROM SecurityKeys WHERE Application = 'CustomAuth' and KeyPurpose = 'Encryption Key for Authentication' ORDER BY ID ASC").ToList();

                    CacheItemPolicy policy = new CacheItemPolicy();
                    policy.AbsoluteExpiration = DateTimeOffset.Now.AddHours(1);

                    cache.Add(AES_cachekey_cryptkey, key[0],policy);




                    if (key.Count != 0)
                    {
                        return key[0];
                    }
                }



            }



                return "";
        
        }

        private string GetIV() {

            MemoryCache cache = MemoryCache.Default;

            if (cache.Contains(AES_cachekey_IV))
            {

                return (string)cache.Get(AES_cachekey_IV);

            }

            else {

                using (SqlConnection con = new SqlConnection(_config.GetConnectionString("ConnectionStringAuthNZ")))
                {

                    List<string> key = con.Query<string>("SELECT KeyValue FROM SecurityKeys WHERE Application = 'CustomAuth' and KeyPurpose = 'IV for Authentication' ORDER BY ID ASC").ToList();


                    CacheItemPolicy policy = new CacheItemPolicy();
                    policy.AbsoluteExpiration = DateTimeOffset.Now.AddHours(1);

                    cache.Add(AES_cachekey_IV, key[0], policy);



                    if (key.Count != 0)
                    {
                        return key[0];
                    }
                }



            }





            return "";


        }


    }
}
