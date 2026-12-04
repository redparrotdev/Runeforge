using System;
using System.Linq;

namespace Runeforge.Engine.Helpers;

public static class EntityNameRandomizer
{
    private static readonly Random _random = new();

    public static string GenerateRandomName(int length = 8)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        var sb = new char[length];
        foreach (var i in Enumerable.Range(0, length))
        {
            sb[i] = chars[_random.Next(chars.Length)];
        }
        var result = new string(sb);
        var interned = string.Intern(result);
        return interned;
    }
}
