using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Abstractions
{

    /// <summary>
    /// 式評価エンジンが扱う値の「種類」。
    /// 必要になったら増やす。
    /// </summary>
    /// 
    public enum ValueKind
    {
        Number,   // 数値（double や decimal）
        Boolean,  // true / false
        String,   // 文字列
    }
}
