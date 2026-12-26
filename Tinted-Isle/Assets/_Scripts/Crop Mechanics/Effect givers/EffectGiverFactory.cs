using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

public static class EffectGiverFactory
{
    private static Dictionary<EffectCategory, Type> _giversByCategory;
    private static bool IsInitialized => _giversByCategory != null;

    private static void EnsureInitialization()
    {
        if (IsInitialized)
        {
            return;
        }

        var giverTypes = Assembly.GetAssembly(typeof(EffectGiver)).GetTypes()
            .Where(myType => !myType.IsAbstract && myType.IsSubclassOf(typeof(EffectGiver)));

        _giversByCategory = new();

        foreach (var type in giverTypes)
        {
            var temp = Activator.CreateInstance(type) as EffectGiver;
            _giversByCategory.Add(temp.Category, type);
        }
    }

    public static EffectGiver GetEffectGiver(EffectCategory category)
    {
        EnsureInitialization();

        if (_giversByCategory.ContainsKey(category))
        {
            Type type = _giversByCategory[category];
            var giver = Activator.CreateInstance(type) as EffectGiver;
            return giver;
        }
        return null;
    }
}
