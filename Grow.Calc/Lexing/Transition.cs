using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Lexing
{
    /// <summary>
    /// 状態＋文字クラスに対する1マス分の遷移情報。
    /// </summary>
    internal readonly struct Transition
    {
        public LexerState NextState { get; }
        public LexerAction Action { get; }

        public Transition(LexerState nextState, LexerAction action)
        {
            NextState = nextState;
            Action = action;
        }
    }
}
