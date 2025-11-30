using Grow.Calc.Core.Abstractions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Grow.Calc.Core.Evaluation
{
    /// <summary>
    /// 式評価エンジンがやり取りする1つの値。
    /// Kind で型を判別し、内部に object として実値を持つシンプルな実装。
    /// </summary>
    public readonly struct Value: IValue
    {
        private readonly object? _raw;

        public ValueKind Kind { get; }

        private Value(ValueKind kind, object? raw)
        {
            Kind = kind;
            _raw = raw;
        }

        // --------- ファクトリメソッド ---------

        public static Value FromNumber(double number)
            => new(ValueKind.Number, number);

        public static Value FromBoolean(bool value)
            => new(ValueKind.Boolean, value);

        public static Value FromString(string value)
            => new(ValueKind.String, value);

        // --------- 型ごとのアクセスメソッド ---------

        public double AsNumber()
            => Kind == ValueKind.Number
                ? (double)_raw!
                : throw new InvalidOperationException(
                    $"Value is not a number. Actual kind = {Kind}");

        public bool AsBoolean()
            => Kind == ValueKind.Boolean
                ? (bool)_raw!
                : throw new InvalidOperationException(
                    $"Value is not a boolean. Actual kind = {Kind}");

        public string AsString()
            => Kind switch
            {
                ValueKind.String => (string)_raw!,
                ValueKind.Number => AsNumber().ToString(CultureInfo.InvariantCulture),
                ValueKind.Boolean => AsBoolean() ? "true" : "false",
                _ => string.Empty,
            };

        // デバッグしやすいように ToString をオーバーライド
        public override string ToString() => AsString();
    }
}
