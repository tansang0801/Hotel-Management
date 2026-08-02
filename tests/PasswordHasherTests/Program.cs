using System;
using Hotel_Management.Security;

namespace PasswordHasherTests
{
    internal static class Program
    {
        private static int Main()
        {
            try
            {
                const string password = "correct-horse-battery-staple";
                string hash = PasswordHasher.Hash(password);

                Assert(!string.Equals(password, hash, StringComparison.Ordinal), "Hash must not expose plaintext.");
                Assert(PasswordHasher.Verify(password, hash), "Hash must verify the original password.");
                Assert(!PasswordHasher.Verify("incorrect-password", hash), "Hash must reject a different password.");
                Assert(PasswordHasher.IsLegacyPlainText(password), "Plaintext legacy values must be detected.");
                Assert(!PasswordHasher.IsLegacyPlainText(hash), "PBKDF2 values must not be treated as legacy plaintext.");

                Console.WriteLine("PasswordHasher tests passed.");
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return 1;
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new InvalidOperationException(message);
            }
        }
    }
}
