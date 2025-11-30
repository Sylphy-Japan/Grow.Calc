using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Abstractions
{
    /// <summary>
    /// 抽象構文木(AST)ノードの最小限の契約。
    /// 実際のノード型（加算・リテラルなど）は Ast フォルダ側で実装する。
    /// </summary>
    public interface IAstNode
    {
        /// <summary>
        /// ソース中の位置（エラーメッセージ用）。
        /// </summary>
        int Position { get; }
    }
}
