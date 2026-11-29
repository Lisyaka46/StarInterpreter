using System;
using System.Collections.Generic;
using System.Text;

namespace StarInterpreter.Interfaices
{
    /// <summary>
    /// Интерфейс реализации элемента префиксного дерева
    /// </summary>
    internal interface IElementPrefixTrie
    {
        /// <summary>
        /// Имя элемента, содержащиегося в префиксном дереве
        /// </summary>
        internal string Name { get; }
    }
}
