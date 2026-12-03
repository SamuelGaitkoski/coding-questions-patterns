namespace CodingPatterns.HackerRank.Math.ExtraLongFactorials;

using System.Collections.Generic;
using System.Numerics;
using System.Text;

// HackerRank — Extra Long Factorials
// Return n! as a decimal string for 1 <= n <= 100. 25! already overflows a
// 64-bit integer, so big-number arithmetic is required.
public class Solution
{
    // Basic: let the framework do it — System.Numerics.BigInteger grows as needed.
    // O(n · d) digit work overall (d = digits of n!), O(d) space.
    public string ExtraLongFactorialsBigInteger(int n)
    {
        BigInteger result = BigInteger.One;
        for (int i = 2; i <= n; i++)
            result *= i;
        return result.ToString();
    }

    // Optimal / no library: schoolbook multiplication on an array of "limbs",
    // each holding 9 decimal digits (base 10^9), least significant first.
    // Multiplying by a small int is one pass with a carry, and base 10^9 makes the
    // array ~9× shorter than one digit per slot. 10^9 · 100 + carry fits in a long.
    // O(n · d / 9) time, O(d / 9) space.
    public string ExtraLongFactorialsLimbs(int n)
    {
        const long Base = 1_000_000_000;
        var limbs = new List<long> { 1 };

        for (int factor = 2; factor <= n; factor++)
        {
            long carry = 0;
            for (int i = 0; i < limbs.Count; i++)
            {
                long product = limbs[i] * factor + carry;
                limbs[i] = product % Base;
                carry = product / Base;
            }
            while (carry > 0)                         // the number grew: add limbs
            {
                limbs.Add(carry % Base);
                carry /= Base;
            }
        }

        // The top limb prints as-is; every lower limb must be zero-padded to 9
        // digits, or a limb like 5 (really "000000005") would lose its zeros.
        var sb = new StringBuilder(limbs[^1].ToString());
        for (int i = limbs.Count - 2; i >= 0; i--)
            sb.Append(limbs[i].ToString("D9"));
        return sb.ToString();
    }
}
