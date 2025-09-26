using System.Numerics;
using System.Security.Cryptography;
using System.Text;

string folder = @"files directory";

var hashWithKey = new List<(BigInteger Key, string Hash)>();

foreach (var file in Directory.GetFiles(folder))
{
    using var sha3 = SHA3_256.Create();
    using var stream = File.OpenRead(file);
    byte[] hash = sha3.ComputeHash(stream);
    
    string hex = Convert.ToHexString(hash).ToLower();
    BigInteger hexKey = CalculateKey(hex);
    hashWithKey.Add((hexKey, hex));
}

var sortedHashes = hashWithKey.OrderBy(h => h.Key).Select(h => h.Hash);

var result = string.Concat(sortedHashes) + "email";

byte[] resultBytes = Encoding.UTF8.GetBytes(result);

using var sha3256Final = SHA3_256.Create();
byte[] newHash = sha3256Final.ComputeHash(resultBytes);

Console.WriteLine(Convert.ToHexString(newHash).ToLower());

static BigInteger CalculateKey(string hexHash)
{
    BigInteger product = BigInteger.One;
    foreach (char c in hexHash)
    {
        int value = Convert.ToInt32(c.ToString(), 16);
        product *= (value + 1);
    }
    return product;
}

