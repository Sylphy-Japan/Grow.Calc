using Grow.Calc.Core.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Tests
{
    internal sealed class TestValue : IValue
    {
        public ValueKind Kind { get; }

        private readonly object _value;

        private TestValue(object value, ValueKind kind)
        {
            _value = value;
            Kind = kind;
        }

        public static TestValue FromNumber(double v)
            => new TestValue(v, ValueKind.Number);

        public static TestValue FromString(string s)
            => new TestValue(s, ValueKind.String);

        public double AsNumber()
            => Kind == ValueKind.Number
                ? (double)_value
                : throw new InvalidOperationException("Not a number.");

        public bool AsBoolean()
            => throw new NotSupportedException();

        public string AsString()
            => Kind == ValueKind.String
                ? (string)_value
                : throw new InvalidOperationException("Not a string.");
    }
}
