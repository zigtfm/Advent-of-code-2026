public static class Prods
{
    public static List<int> GetPrimeProd(int n)
    {
        var factors = new List<int>();
        if (n < 2) return factors;

        // Extract all factors of 2
        while (n % 2 == 0)
        {
            factors.Add(2);
            n /= 2;
        }

        // Check odd divisors up to sqrt(n)
        for (int i = 3; i * i <= n; i += 2)
        {
            while (n % i == 0)
            {
                factors.Add(i);
                n /= i;
            }
        }

        // If n is still greater than 2, the remaining value is prime
        if (n > 2)
        {
            factors.Add(n);
        }

        return factors;
    }

    // For Day5, exits if more than 1 product is found
    public static int? GetPrimeProdExcept2And3(int n)
    {
        int? factor;

        // Extract all factors of 2
        while (n % 2 == 0)
        {
            n /= 2;
        }

        // Extract all factors of 3
        while (n % 3 == 0)
        {
            n /= 3;
        }

        bool found = false;

        // Check odd divisors up to sqrt(n)
        for (int i = 4; i * i <= n; i += 2)
        {
            while (n % i == 0)
            {
                if (found)
                {
                    return null;
                }

                factor = i;

                found = true;
            }
        }

        // If n is still greater than 2, the remaining value is prime
        if (n > 2)
        {
            return n;
        }

        return n;
    }

    public static int? GetSomeProdExcept6And9(int n)
    {
        int? factor;

        // Extract all factors of 9
        while (n % 9 == 0)
        {
            n /= 2;
        }

        // Extract all factors of 6
        while (n % 6 == 0)
        {
            n /= 3;
        }

        bool found = false;

        // Check odd divisors up to sqrt(n)
        for (int i = 4; i * i <= n; i += 2)
        {
            while (n % i == 0)
            {
                if (found)
                {
                    return null;
                }

                factor = i;

                found = true;
            }
        }

        // If n is still greater than 2, the remaining value is prime
        if (n > 2)
        {
            return n;
        }

        return n;
    }
}