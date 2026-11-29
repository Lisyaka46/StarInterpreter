using StarInterpreter.Interfaices;

namespace StarInterpreter.Data.Tries
{
    /// <summary>
    /// Объект ноды для префиксного дерева
    /// </summary>
    /// <typeparam name="T">Тип данных содержащийся в ноде</typeparam>
    internal class PrefixTrieNode<T> where T : IElementPrefixTrie
    {
        /// <summary>
        /// Дочерние ноды доступные по символу строки
        /// </summary>
        public Dictionary<char, PrefixTrieNode<T>> Childs { get; }

        /// <summary>
        /// Данные, содержащейся на ноде
        /// </summary>
        public T? Data;

        /// <summary>
        /// Состояние указывающее что текущая нода является самой нижней в дереве
        /// </summary>
        public bool IsLeaf => Childs.Count == 0;

        /// <summary>
        /// Инициализировать ноду для дерева
        /// </summary>
        internal PrefixTrieNode()
        {
            Childs = [];
            Data = default;
        }
    }
}
