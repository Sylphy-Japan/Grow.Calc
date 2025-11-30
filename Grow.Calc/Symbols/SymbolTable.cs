using Grow.Calc.Core.Abstractions;
using Grow.Calc.Core.Evaluation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Symbols
{
    /// <summary>
    /// メモリ内で完結するシンプルなシンボルテーブル実装。
    /// </summary>
    public sealed class SymbolTable : ISymbolTable
    {
        private readonly Dictionary<string, IValue> _values =
            new(StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, ExpressionFunction> _functions =
            new(StringComparer.OrdinalIgnoreCase);

        // ======== 公開 API（登録用） ========

        public void AddConstant(string name, IValue value)
        {
            _values[name] = value;
        }

        public void AddNumberConstant(string name, double number)
        {
            _values[name] = Value.FromNumber(number);
        }

        public void AddBooleanConstant(string name, bool flag)
        {
            _values[name] = Value.FromBoolean(flag);
        }

        public void AddStringConstant(string name, string text)
        {
            _values[name] = Value.FromString(text);
        }

        public void AddFunction(string name, ExpressionFunction function)
        {
            _functions[name] = function;
        }

        // ======== ISymbolTable 実装 ========

        public bool TryResolveValue(string name, out IValue value)
            => _values.TryGetValue(name, out value!);

        public bool TryResolveFunction(string name, out ExpressionFunction function)
            => _functions.TryGetValue(name, out function!);
    }
}
