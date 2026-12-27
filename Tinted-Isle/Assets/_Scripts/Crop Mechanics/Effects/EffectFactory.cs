using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

public static class EffectFactory
{
    private static Dictionary<EffectType, Type> _effectsByTypeEnum;
    private static bool IsInitialized => _effectsByTypeEnum != null;

    private static void EnsureInitialization()
    {
        if (IsInitialized)
        {
            return;
        }

        var effectTypes = Assembly.GetAssembly(typeof(Effect)).GetTypes()
            .Where(myType => !myType.IsAbstract && myType.IsSubclassOf(typeof(Effect)));

        _effectsByTypeEnum = new();

        foreach (var type in effectTypes)
        {
            var temp = Activator.CreateInstance(type) as Effect;
            _effectsByTypeEnum.Add(temp.Type, type);
        }
    }

    public static Effect GetEffect(EffectType effectType)
    {
        EnsureInitialization();

        if (_effectsByTypeEnum.ContainsKey(effectType))
        {
            Type type = _effectsByTypeEnum[effectType];
            var effect = Activator.CreateInstance(type) as Effect;
            return effect;
        }
        return null;
    }
}
