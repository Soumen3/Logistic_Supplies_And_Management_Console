using SwiftShip.Utils;

namespace SwiftShip.Utilities
{
    public static class HashHelper
    {
        public static string ComputeSha256Hash(string input)
        {
            return Hasher.Sha256(input);
        }
    }
}
