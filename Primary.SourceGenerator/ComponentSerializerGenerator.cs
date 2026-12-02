using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;
using CommunityToolkit.HighPerformance;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Primary.SourceGenerator.Utility;

namespace Primary.SourceGenerator
{
    [Generator]
    public sealed class ComponentSerializerGenerator : IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            IncrementalValuesProvider<ComponentSource?> valueProvider = context.SyntaxProvider
               .ForAttributeWithMetadataName(
                   "Primary.Components.ComponentAttribute",
                   predicate: static (s, _) => true,
                   transform: static (ctx, _) => ResolveComponents(ctx.SemanticModel, ctx.TargetNode))
               .Where(static m => m is not null);

            context.RegisterSourceOutput(valueProvider, WriteOutput);
        }

        private static void WriteOutput(SourceProductionContext context, ComponentSource? source)
        {
            if (source is { } value)
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("using System.ComponentModel;");
                sb.AppendLine("using System.Runtime.CompilerServices;");
                sb.AppendLine("using System.Text.Json;");
                sb.AppendLine("using Arch.Core.Extensions;");
                sb.AppendLine("using CommunityToolkit.HighPerformance;");
                sb.AppendLine("using Primary.Components;");
                sb.AppendLine("using Primary.Scenes;");
                sb.AppendLine();

                sb.Append("namespace ");
                sb.Append(value.OwningNamespace);
                sb.AppendLine(";");
                sb.AppendLine();

                sb.AppendLine("[CompilerGenerated]");
                sb.AppendLine("[EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]");
                sb.Append("[ComponentSerializer(typeof(");
                sb.Append(value.FullTypeName);
                sb.AppendLine("))]");
                sb.Append("public sealed class ");
                sb.Append(value.ComponentName);
                sb.Append("_Serializer : IComponentSerializer<");
                sb.Append(value.FullTypeName);
                if (value.IsConstructable)
                {
                    sb.Append(">, IComponentFactory<");
                    sb.Append(value.FullTypeName);
                }
                sb.AppendLine(">");
                sb.AppendLine("{");

                sb.Append("    private ");
                sb.Append(value.ComponentName);
                sb.AppendLine("_Serializer()");
                sb.AppendLine("    {");
                sb.AppendLine("    }");
                sb.AppendLine();


                sb.AppendLine("    public void TryDeserialize(ISceneSerializer serializer, JsonElement element, SceneEntity entity)");
                sb.AppendLine("    {");

                sb.Append("        ref ");
                sb.Append(value.ComponentName);
                sb.Append(" rawData = ref entity.GetComponent<");
                sb.Append(value.ComponentName);
                sb.AppendLine(">();");

                if (value.IsConstructable)
                {
                    sb.AppendLine("        rawData = new();");
                    sb.AppendLine();
                }

                sb.AppendLine("        foreach (JsonProperty property in element.EnumerateObject())");
                sb.AppendLine("        {");

                sb.AppendLine("            int djb2 = property.Name.GetDjb2HashCode();");
                sb.AppendLine("            JsonElement propertyValue = property.Value;");
                sb.AppendLine("            switch (djb2)");
                sb.AppendLine("            {");

                WriteSwitchCase(sb, ref value, "                ");

                sb.AppendLine("            }");
                sb.AppendLine("        }");
                sb.AppendLine("    }");
                sb.AppendLine();

                sb.Append("    public void TryDeserialize(ISceneSerializer serializer, int djb2, JsonElement propertyValue, SceneEntity entity, ref ");
                sb.Append(value.FullTypeName);
                sb.AppendLine(" rawData)");
                sb.AppendLine("    {");

                sb.AppendLine("        switch (djb2)");
                sb.AppendLine("        {");

                WriteSwitchCase(sb, ref value, "            ");

                sb.AppendLine("        }");
                sb.AppendLine("    }");
                sb.AppendLine();

                sb.AppendLine("    public void TrySerialize(ISceneSerializer serializer, Utf8JsonWriter writer, object obj)");
                sb.AppendLine("    {");

                sb.Append("        ");
                sb.Append(value.FullTypeName);
                sb.Append(" rawData = (");
                sb.Append(value.FullTypeName);
                sb.AppendLine(")obj;");
                sb.AppendLine("        TrySerialize(serializer, writer, ref rawData);");

                sb.AppendLine("    }");
                sb.AppendLine();

                sb.Append("    public void TrySerialize(ISceneSerializer serializer, Utf8JsonWriter writer, ref ");
                sb.Append(value.FullTypeName);
                sb.AppendLine(" rawData)");
                sb.AppendLine("    {");

                foreach (ComponentField field in value.Fields)
                {
                    sb.Append("        writer.WritePropertyName(\"");
                    sb.Append(field.PublicName);
                    sb.AppendLine("\"u8);");
                    sb.Append("        serializer.SerializeValue(writer, ");

                    if (field.IsPublic)
                    {
                        sb.Append("rawData.");
                        sb.Append(field.PublicName);
                    }
                    else
                    {
                        if (field.IsProperty)
                        {
                            sb.Append("property_");
                            sb.Append(field.PublicName);
                            sb.AppendLine("_get(ref rawData);");
                        }
                        else
                        {
                            sb.Append("        field_");
                            sb.Append(field.PublicName);
                            sb.AppendLine("();");
                        }
                    }

                    sb.AppendLine(");");
                }

                sb.AppendLine("    }");
                sb.AppendLine();

                if (value.IsConstructable)
                {
                    sb.AppendLine("    public object TryCreateBoxed(ISceneSerializer serializer, SceneEntity entity)");
                    sb.AppendLine("    {");

                    sb.AppendLine("        return (object)TryCreate(serializer, entity);");

                    sb.AppendLine("    }");
                    sb.AppendLine();

                    sb.Append("    public ref ");
                    sb.Append(value.FullTypeName);
                    sb.AppendLine(" TryCreate(ISceneSerializer serializer, SceneEntity entity)");
                    sb.AppendLine("    {");

                    sb.Append("        ref ");
                    sb.Append(value.FullTypeName);
                    sb.Append(" rawData = ref entity.WrappedEntity.TryGetRef<");
                    sb.Append(value.FullTypeName);
                    sb.AppendLine(">(out bool exists);");

                    sb.AppendLine("        if (!exists)");
                    sb.Append("            rawData = ref entity.WrappedEntity.AddOrGet<");
                    sb.Append(value.FullTypeName);
                    sb.AppendLine(">(new());");
                    sb.AppendLine("        return ref rawData;");

                    sb.AppendLine("    }");
                    sb.AppendLine();

                    sb.AppendLine("    public void TryInitialize(ISceneSerializer serializer, SceneEntity entity)");
                    sb.AppendLine("    {");

                    sb.Append("        entity.WrappedEntity.AddOrGet<");
                    sb.Append(value.FullTypeName);
                    sb.AppendLine(">() = new();");

                    sb.AppendLine("    }");
                    sb.AppendLine();
                }

                foreach (ComponentField field in value.Fields)
                {
                    if (!field.IsPublic)
                    {
                        if (field.IsProperty)
                        {
                            sb.Append("[UnsafeAccessor(UnsafeAccessorKind.Method, Name = \"");
                            sb.Append(field.PublicName);
                            sb.AppendLine("_get\")]");
                            sb.Append("    public static ");
                            sb.Append(field.FullTypeName);
                            sb.Append(" property_");
                            sb.Append(field.PublicName);
                            sb.Append("_get(ref ");
                            sb.Append(value.ComponentName);
                            sb.AppendLine(" x);");

                            sb.Append("[UnsafeAccessor(UnsafeAccessorKind.Method, Name = \"");
                            sb.Append(field.PublicName);
                            sb.AppendLine("_set\")]");
                            sb.Append("    public static void property_");
                            sb.Append(field.PublicName);
                            sb.Append("_set(ref ");
                            sb.Append(value.ComponentName);
                            sb.Append(" x, ");
                            sb.Append(field.FullTypeName);
                            sb.AppendLine(" value);");
                        }
                        else
                        {
                            sb.Append("[UnsafeAccessor(UnsafeAccessorKind.Method, Name = \"");
                            sb.Append(field.PublicName);
                            sb.AppendLine("\")]");
                            sb.Append("    public static ref ");
                            sb.Append(field.FullTypeName);
                            sb.Append(" field_");
                            sb.Append(field.PublicName);
                            sb.Append("(ref ");
                            sb.Append(value.ComponentName);
                            sb.AppendLine(" x);");
                        }
                    }
                }

                sb.AppendLine();
                sb.Append("    public static readonly ");
                sb.Append(value.ComponentName);
                sb.AppendLine("_Serializer Instance = new();");

                sb.AppendLine("}");
                sb.AppendLine();

                context.AddSource($"ComponentSerializer.{value.ComponentName}.g.cs", SourceText.From(sb.ToString(), Encoding.Unicode));
            }
        }

        private static void WriteSwitchCase(StringBuilder sb, ref ComponentSource value, string indentString)
        {
            foreach (ComponentField field in value.Fields)
            {
                sb.Append(indentString);
                sb.Append("case ");
                sb.Append(field.PublicName.GetDjb2HashCode());
                sb.AppendLine(":");

                sb.Append(indentString);
                sb.AppendLine("{");

                sb.Append(indentString);
                sb.Append("    if (serializer.TryDeserializeValue(propertyValue, ");
                sb.Append(field.CanBeNull ? "true" : "false");
                sb.Append(", out ");
                sb.Append(field.FullTypeName);
                if (field.IsNullable)
                    sb.Append('?');
                sb.AppendLine(" value))");

                if (field.IsPublic)
                {
                    sb.Append(indentString);
                    sb.Append("        rawData.");
                    sb.Append(field.PublicName);
                    sb.AppendLine(" = value;");
                }
                else
                {
                    if (field.IsProperty)
                    {
                        sb.Append(indentString);
                        sb.Append("        property_");
                        sb.Append(field.PublicName);
                        sb.AppendLine("_set(ref rawData, value);");
                    }
                    else
                    {
                        sb.Append(indentString);
                        sb.Append("        field_");
                        sb.Append(field.PublicName);
                        sb.AppendLine("() = value;");
                    }
                }

                sb.Append(indentString);
                sb.AppendLine("    break;");

                sb.Append(indentString);
                sb.AppendLine("}");
            }

            if (value.HasInheritance && value.BaseFullTypeName != null)
            {
                sb.Append(indentString);
                sb.Append("default: serializer.DeserializeBaseType(propertyValue, djb2, (");
                sb.Append(value.BaseFullTypeName);
                sb.AppendLine(")rawData); break;");
            }
        }

        private static ComponentSource? ResolveComponents(SemanticModel semanticModel, SyntaxNode componentDeclerationSyntax)
        {
            if (semanticModel.GetDeclaredSymbol(componentDeclerationSyntax) is not INamedTypeSymbol componentSymbol)
            {
                return null;
            }

            // INamedTypeSymbol? dontSerializeSymbol = semanticModel.Compilation.GetTypeByMetadataName("Primary.Components.DontSerializeComponentAttribute");
            // foreach (AttributeData attribute in componentSymbol.GetAttributes())
            // {
            //     if (SymbolEqualityComparer.Default.Equals(attribute.AttributeClass, dontSerializeSymbol))
            //     {
            //         return null;
            //     }
            // }

            bool inheritsFromComponent = false;
            {
                INamedTypeSymbol? currentType = componentSymbol;
                do
                {
                    foreach (INamedTypeSymbol typeSymbol in currentType.Interfaces)
                    {
                        if (typeSymbol.Name == "IComponent")
                        {
                            inheritsFromComponent = true;
                            break;
                        }
                    }
                } while (!inheritsFromComponent && (currentType = currentType.BaseType) != null);
            }

            if (!inheritsFromComponent)
            {
                return null;
            }

            using RentedList<ComponentField> fields = new RentedList<ComponentField>();

            ImmutableArray<ISymbol> componentMembers = componentSymbol.GetMembers();
            foreach (ISymbol symbol in componentMembers)
            {
                if (symbol is IFieldSymbol fieldSymbol)
                {
                    if (fieldSymbol.IsImplicitlyDeclared)
                        continue;

                    bool isPublic = fieldSymbol.DeclaredAccessibility == Accessibility.Public;
                    bool shouldSerialize = isPublic;

                    if (!isPublic)
                    {
                        foreach (AttributeData attributeData in fieldSymbol.GetAttributes())
                        {
                            if (attributeData.AttributeClass != null)
                            {
                                INamedTypeSymbol typeSymbol = attributeData.AttributeClass;
                                if (typeSymbol.Name == "ForceSerializeAttribute")
                                {
                                    shouldSerialize = true;
                                    break;
                                }
                            }
                        }
                    }

                    if (!shouldSerialize)
                        continue;

                    string fullTypeName = CRefExtensionGenerator.GetFullTypeName(fieldSymbol.Type);

                    bool isNullable = fieldSymbol.Type.TypeKind == TypeKind.Class || fieldSymbol.NullableAnnotation == NullableAnnotation.Annotated;
                    bool canBeNull = fieldSymbol.NullableAnnotation == NullableAnnotation.Annotated;

                    fields.Add(new ComponentField(fullTypeName, fieldSymbol.Name, isPublic, false, isNullable, canBeNull));
                }
                else if (symbol is IPropertySymbol propertySymbol)
                {
                    if (propertySymbol.IsImplicitlyDeclared)
                        continue;

                    IMethodSymbol? setMethod = propertySymbol.SetMethod;
                    IMethodSymbol? getMethod = propertySymbol.GetMethod;

                    if (setMethod == null || getMethod == null)
                        continue;

                    bool isPublic = setMethod.DeclaredAccessibility == Accessibility.Public &&
                                    getMethod.DeclaredAccessibility == Accessibility.Public;
                    bool shouldSerialize = isPublic;

                    if (!isPublic)
                    {
                        foreach (AttributeData attributeData in propertySymbol.GetAttributes())
                        {
                            if (attributeData.AttributeClass != null)
                            {
                                INamedTypeSymbol typeSymbol = attributeData.AttributeClass;
                                if (typeSymbol.Name == "ForceSerializeAttribute")
                                {
                                    shouldSerialize = true;
                                    break;
                                }
                            }
                        }
                    }

                    if (!shouldSerialize)
                        continue;

                    string fullTypeName = CRefExtensionGenerator.GetFullTypeName(propertySymbol.Type);

                    bool isNullable = propertySymbol.Type.TypeKind == TypeKind.Class || propertySymbol.NullableAnnotation == NullableAnnotation.Annotated;
                    bool canBeNull = propertySymbol.NullableAnnotation == NullableAnnotation.Annotated;

                    fields.Add(new ComponentField(fullTypeName, propertySymbol.Name, isPublic, true, isNullable, canBeNull));
                }
            }

            if (fields.IsEmpty)
                return null;

            bool hasInheritance = false;
            if (componentSymbol.BaseType != null)
            {
                INamedTypeSymbol? baseTypeSymbol = componentSymbol.BaseType;
                do
                {
                    foreach (INamedTypeSymbol typeSymbol in baseTypeSymbol.Interfaces)
                    {
                        if (typeSymbol.Name == "IComponent")
                        {
                            hasInheritance = true;
                            break;
                        }
                    }
                } while (!hasInheritance && (baseTypeSymbol = baseTypeSymbol.BaseType) != null);
            }

            string fullName = CRefExtensionGenerator.GetFullTypeName(componentSymbol);
            string? baseFullName = hasInheritance ? CRefExtensionGenerator.GetFullTypeName(componentSymbol.BaseType!) : null;
            return new ComponentSource(fullName, baseFullName, componentSymbol.ContainingNamespace.ToString(), componentSymbol.Name, hasInheritance, !componentSymbol.IsAbstract, [.. fields]);
        }

        private readonly record struct ComponentSource
        {
            public readonly string FullTypeName;
            public readonly string? BaseFullTypeName;
            public readonly string OwningNamespace;
            public readonly string ComponentName;
            public readonly bool HasInheritance;
            public readonly bool IsConstructable;
            public readonly ImmutableArray<ComponentField> Fields;

            public ComponentSource(string fullTypeName, string? baseFullTypeName, string owningNamespace, string componentName, bool hasInheritance, bool isConstructable, ImmutableArray<ComponentField> fields)
            {
                FullTypeName = fullTypeName;
                BaseFullTypeName = baseFullTypeName;
                OwningNamespace = owningNamespace;
                ComponentName = componentName;
                HasInheritance = hasInheritance;
                IsConstructable = isConstructable;
                Fields = fields;
            }
        }

        private readonly record struct ComponentField
        {
            public readonly string FullTypeName;
            public readonly string PublicName;
            public readonly bool IsPublic;
            public readonly bool IsProperty;
            public readonly bool IsNullable;
            public readonly bool CanBeNull;

            public ComponentField(string fullTypeName, string publicName, bool isPublic, bool isProperty, bool isNullable, bool canBeNull)
            {
                FullTypeName = fullTypeName;
                PublicName = publicName;
                IsPublic = isPublic;
                IsProperty = isProperty;
                IsNullable = isNullable;
                CanBeNull = canBeNull;
            }
        }
    }
}
