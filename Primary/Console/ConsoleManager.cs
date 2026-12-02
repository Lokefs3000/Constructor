using CommunityToolkit.HighPerformance;
using CommunityToolkit.HighPerformance.Enumerables;
using Primary.Collections;
using Primary.Collections.ReadOnly;
using Primary.Common;
using Primary.Console.Providers;
using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Primary.Console
{
    public sealed class ConsoleManager
    {
        private readonly Dictionary<string, List<CVarBase>> _namespaces;
        private readonly Dictionary<string, CVarBase> _cvars;

        private readonly Dictionary<Type, CVarBase[]> _objectCVars;

        private readonly Dictionary<string, List<CVarBase>>.AlternateLookup<ReadOnlySpan<char>> _namespaceSpanLookup;
        private readonly Dictionary<string, CVarBase>.AlternateLookup<ReadOnlySpan<char>> _cvarSpanLookup;

        internal ConsoleManager()
        {
            _namespaces = new Dictionary<string, List<CVarBase>>();
            _cvars = new Dictionary<string, CVarBase>();

            _objectCVars = new Dictionary<Type, CVarBase[]>();

            _namespaceSpanLookup = _namespaces.GetAlternateLookup<ReadOnlySpan<char>>();
            _cvarSpanLookup = _cvars.GetAlternateLookup<ReadOnlySpan<char>>();
        }

        private void RegisterObject<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.AllFields)] T>(T? target) where T : class
        {
            Type type = typeof(T);
            if (_objectCVars.ContainsKey(type))
            {
                EngLog.Console.Error("A class containing cvars with this type has already been registered '{t}'", type);
                return;
            }

            string localNamespace = type.GetCustomAttribute<ConsoleNameAttribute>()?.FullName ?? string.Empty;

            using RentedList<CVarBase> cvars = new RentedList<CVarBase>();

            {
                FieldInfo[] fields = type.GetFields((target == null ? BindingFlags.Static : BindingFlags.Instance) | BindingFlags.Public | BindingFlags.NonPublic);
                foreach (FieldInfo field in fields)
                {
                    ConsoleNameAttribute? consoleName = field.GetCustomAttribute<ConsoleNameAttribute>();
                    if (consoleName != null)
                    {
                        if (!s_typeProviders.TryGetValue(field.FieldType, out CVarTypeProvider? typeProvider))
                        {
                            EngLog.Console.Warning("CVar field '{n}' has an unsupported type '{t}'", $"{type.FullName}.{field.Name}", field.FieldType);
                            continue;
                        }

                        string fullName;
                        if (consoleName.InheritParent)
                        {
                            fullName = $"{localNamespace}.{consoleName.FullName}";
                        }
                        else
                        {
                            fullName = consoleName.FullName;
                        }

                        CVarData cvar = new CVarData(fullName, consoleName.InheritParent ? localNamespace : string.Empty, consoleName.Description, field, target, typeProvider);
                        cvars.Add(cvar);

                        if (!_cvars.TryAdd(cvar.FullName, cvar))
                        {
                            EngLog.Console.Warning("A cvar with the name '{n}' has already been added", cvar);
                        }
                        else
                        {
                            ref List<CVarBase>? namespaceCVarList = ref CollectionsMarshal.GetValueRefOrAddDefault(_namespaces, cvar.Namespace, out bool exists);
                            if (!exists || namespaceCVarList == null)
                            {
                                namespaceCVarList = [cvar];
                            }
                            else
                            {
                                namespaceCVarList.Add(cvar);
                            }
                        }
                    }
                }
            }

            {
                MethodInfo[] methodInfos = type.GetMethods((target == null ? BindingFlags.Static : BindingFlags.Instance) | BindingFlags.Public | BindingFlags.NonPublic);
                foreach (MethodInfo method in methodInfos)
                {
                    ConsoleNameAttribute? consoleName = method.GetCustomAttribute<ConsoleNameAttribute>();
                    if (consoleName != null)
                    {
                        CVarTypeProvider? typeProvider = null;
                        {
                            ParameterInfo[] parameters = method.GetParameters();
                            if (parameters.Length > 1)
                            {
                                EngLog.Console.Warning("CVar method '{n}' can only have up to one argument", $"{type.FullName}.{method.Name}");
                                continue;
                            }

                            if (parameters.Length > 0 && !s_typeProviders.TryGetValue(parameters[0].ParameterType, out typeProvider))
                            {
                                EngLog.Console.Warning("CVar method '{n}' has an unsupported argument type '{t}'", $"{type.FullName}.{method.Name}", parameters[0].ParameterType);
                                continue;
                            }
                        }

                        string fullName;
                        if (consoleName.InheritParent)
                        {
                            fullName = $"{localNamespace}.{consoleName.FullName}";
                        }
                        else
                        {
                            fullName = consoleName.FullName;
                        }

                        CVarFunc cvar = new CVarFunc(fullName, consoleName.InheritParent ? localNamespace : string.Empty, consoleName.Description, method, target, typeProvider);
                        cvars.Add(cvar);

                        if (!_cvars.TryAdd(cvar.FullName, cvar))
                        {
                            EngLog.Console.Warning("A cvar with the name '{n}' has already been added", cvar);
                        }
                        else
                        {
                            ref List<CVarBase>? namespaceCVarList = ref CollectionsMarshal.GetValueRefOrAddDefault(_namespaces, cvar.Namespace, out bool exists);
                            if (!exists || namespaceCVarList == null)
                            {
                                namespaceCVarList = [cvar];
                            }
                            else
                            {
                                namespaceCVarList.Add(cvar);
                            }
                        }
                    }
                }
            }

            _objectCVars.Add(type, [.. cvars]);
        }

        private void UnregisterObject<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.AllFields)] T>() where T : class
        {
            if (_objectCVars.Remove(typeof(T), out CVarBase[]? cvars))
            {
                foreach (CVarData cvar in cvars)
                {
                    ref List<CVarBase> namespaceCVarList = ref CollectionsMarshal.GetValueRefOrNullRef(_namespaces, cvar.Namespace);
                    if (!Unsafe.IsNullRef(in namespaceCVarList))
                    {
                        if (namespaceCVarList.Remove(cvar) && namespaceCVarList.Count == 0)
                        {
                            _namespaces.Remove(cvar.Namespace);
                        }
                    }

                    if (_cvars.TryGetValue(cvar.FullName, out CVarBase? cvarInDict) && cvarInDict == cvar)
                    {
                        _cvars.Remove(cvar.FullName);
                    }
                }
            }
        }

        private void ProcessLine(ReadOnlySpan<char> line)
        {
            line = line.Trim();

            int split = line.IndexOf(' ');
            if (split == -1)
            {
                if (_cvarSpanLookup.TryGetValue(line, out CVarBase? cvar))
                {
                    cvar.Execute();
                }
                else if (_namespaceSpanLookup.TryGetValue(line, out List<CVarBase>? cvars))
                {
                    EngLog.Console.Information("CVars in namespace '{n}':", line.ToString());
                    foreach (CVarBase cvarInNamespace in cvars)
                    {
                        if (cvarInNamespace is CVarData varData)
                            EngLog.Console.Information("    {cvar}: {type}", varData.FullName, varData.Field.FieldType);
                        else if (cvarInNamespace is CVarFunc varFunc)
                            EngLog.Console.Information("    {cvar}: {ret}({arg})", varFunc.FullName, varFunc.Method.ReturnType, varFunc.Method.GetParameters().FirstOrDefault()?.ParameterType);

                        if (cvarInNamespace.Description != null)
                        {
                            EngLog.Console.Information("        {desc}", cvarInNamespace.Description);
                        }
                    }
                }
                else
                {
                    EngLog.Console.Error("Unknown command line: '{line}'", line.ToString());
                }
            }
            else
            {
                ReadOnlySpan<char> cvarName = line[..split];
                ReadOnlySpan<char> cvarArg = line[(split + 1)..];

                if (_cvarSpanLookup.TryGetValue(cvarName, out CVarBase? cvar))
                {
                    cvar.Parse(cvarArg);
                }
                else
                {
                    EngLog.Console.Error("Unknown cvar name: '{line}'", cvarName.ToString());
                }
            }
        }

        public static void Register<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.AllFields)] T>(T? target) where T : class
        {
            ConsoleManager @this = Engine.GlobalSingleton.ConsoleManager;
            @this.RegisterObject(target);
        }

        public static void Unregister<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.AllFields)] T>() where T : class
        {
            ConsoleManager @this = Engine.GlobalSingleton.ConsoleManager;
            @this.UnregisterObject<T>();
        }

        public static bool TryGetCVarsInNamespace(string @namespace, out ROList<CVarBase> cvars)
        {
            ConsoleManager @this = Engine.GlobalSingleton.ConsoleManager;
            if (@this._namespaces.TryGetValue(@namespace, out List<CVarBase>? list))
            {
                cvars = list;
                return true;
            }

            cvars = ROList<CVarBase>.Empty;
            return false;
        }

        public static bool Send(ReadOnlySpan<char> line)
        {
            if (line.IsEmpty)
                return false;

            ConsoleManager @this = Engine.GlobalSingleton.ConsoleManager;
            try
            {
                @this.ProcessLine(line);
                return true;
            }
            catch (Exception ex)
            {
                EngLog.Console.Error(ex, "Failed to send command line: '{line}'", line.ToString());
            }

            return false;
        }

        public static RODictionary<string, CVarBase> CVars => Engine.GlobalSingleton.ConsoleManager._cvars;

        private static readonly FrozenDictionary<Type, CVarTypeProvider> s_typeProviders = new Dictionary<Type, CVarTypeProvider>
        {
            { typeof(bool), new BooleanTypeProvider() }
        }.ToFrozenDictionary();
    }
}
