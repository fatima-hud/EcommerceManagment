using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceManagment.Core.Enumeration
{
    public abstract class Enumeration<TEnum> : IEquatable<Enumeration<TEnum>>
    where TEnum : Enumeration<TEnum>
    {
        private static readonly Dictionary<int, TEnum> Enumerations = CreateEnumerations();

        protected Enumeration(int id, string name):this()
        {
            Id = id;
            Name = name;
        }

        protected Enumeration() => Name = string.Empty;

        public int Id { get; protected init; }

        public string Name { get; protected init; }

        public static TEnum? FromValue(int value)
        {
            return Enumerations.TryGetValue(
                value,
                out TEnum? enumeration) ?
                    enumeration :
                    default;
        }

        public static TEnum? FromName(string name)
        {
            return Enumerations
                .Values
                .SingleOrDefault(e => e.Name == name);
        }

        public bool Equals(Enumeration<TEnum>? other)
        {
            if (other is null)
            {
                return false;
            }

            return GetType() == other.GetType() &&
                   Id == other.Id;
        }

        public override bool Equals(object? obj)
        {
            return obj is Enumeration<TEnum> other &&
                   Equals(other);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public override string ToString()
        {
            return Name;
        }
        public static IReadOnlyCollection<TEnum> GetValues() => Enumerations.Values;

        private static Dictionary<int, TEnum> CreateEnumerations()
        {
            var enumerationType = typeof(TEnum);

            var fieldsForType = enumerationType
                .GetFields(
                    BindingFlags.Public |
                    BindingFlags.Static |
                    BindingFlags.FlattenHierarchy)
                .Where(fieldInfo =>
                    enumerationType.IsAssignableFrom(fieldInfo.FieldType))
                .Select(fieldInfo =>
                    (TEnum)fieldInfo.GetValue(default)!);

            return fieldsForType.ToDictionary(x => x.Id);
        }
    }
}
