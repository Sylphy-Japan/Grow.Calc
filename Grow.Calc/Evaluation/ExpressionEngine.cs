using Grow.Calc.Core.Abstractions;
using Grow.Calc.Core.Rpn;
using Grow.Calc.Core.Lexing;
using Grow.Calc.Core.Parsing;
using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Evaluation
{
    public sealed class ExpressionEngine : IExpressionEngine
    {
        private readonly ITokenizer _tokenizer;
        private readonly IParser _parser;
        private readonly IRpnGenerator _rpnGenerator;
        private readonly IExpressionEvaluator _evaluator;

        // ライブラリ利用者向けの標準コンストラクタ
        public ExpressionEngine()
    : this(
        new Tokenizer(),
        new Parser(),
        new RpnGenerator(ValueFromNumber),
        new ExpressionEvaluator(ValueFromNumber))
        {
        }

        private static IValue ValueFromNumber(double n) => Value.FromNumber(n);

        // テスト用 or DI 用
        internal ExpressionEngine(
            ITokenizer tokenizer,
            IParser parser,
            IRpnGenerator rpnGenerator,
            IExpressionEvaluator evaluator)
        {
            _tokenizer = tokenizer ?? throw new ArgumentNullException(nameof(tokenizer));
            _parser = parser ?? throw new ArgumentNullException(nameof(parser));
            _rpnGenerator = rpnGenerator ?? throw new ArgumentNullException(nameof(rpnGenerator));
            _evaluator = evaluator ?? throw new ArgumentNullException(nameof(evaluator));
        }

        public IValue Evaluate(string expression, ISymbolTable? symbols = null)
        {
            if (expression is null) throw new ArgumentNullException(nameof(expression));

            var tokens = _tokenizer.Tokenize(expression);
            var ast = _parser.Parse(tokens);
            var rpn = _rpnGenerator.Generate(ast);
            return _evaluator.Evaluate(rpn, symbols);
        }
    }
}
