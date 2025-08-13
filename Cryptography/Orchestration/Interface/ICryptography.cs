using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cryptography.Orchestration.Interface
{
    public interface ICryptography
    {
        public string Encrypt(string plainText);

        public string Decrypt(string encryptedText);

    }
}
