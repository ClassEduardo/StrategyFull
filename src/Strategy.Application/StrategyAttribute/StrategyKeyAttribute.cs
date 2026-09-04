using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Strategy.Application.StrategyAttribute;

[AttributeUsage(AttributeTargets.Class)]
public sealed class StrategyKeyAttribute(string key) : Attribute
{
    public string Key {get;} = key;
}