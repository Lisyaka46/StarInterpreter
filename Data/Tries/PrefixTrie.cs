using StarInterpreter.Commands;
using StarInterpreter.Interfaices;

namespace StarInterpreter.Data.Tries
{
    /// <summary>
    /// Объект префиксного дерева
    /// </summary>
    /// <typeparam name="T">Тип данных хранящийся в нодах дерева</typeparam>
    internal class PrefixTrie<T> where T : IElementPrefixTrie
    {
        /// <summary>
        /// Начальная нода дерева
        /// </summary>
        private readonly PrefixTrieNode<T> RootNode;

        /// <summary>
        /// Инициализировать префиксное дерево
        /// </summary>
        internal PrefixTrie()
        {
            RootNode = new();
        }

        /// <summary>
        /// Добавить элемент в дерево
        /// </summary>
        public void Insert(T Element)
        {
            if (Element.Name.Length == 0)
                throw new ArgumentException("Элемент добавляемый в префиксное дерево не должен содержать пустое имя");
            PrefixTrieNode<T> CurrentNode = RootNode;
            foreach (char Symbol in Element.Name.ToLowerInvariant())
            {
                if (RootNode.Childs.TryGetValue(Symbol, out PrefixTrieNode<T>? NextNode))
                {
                    CurrentNode = NextNode;
                    continue;
                }
                else
                {
                    NextNode = new PrefixTrieNode<T>();
                    RootNode.Childs.Add(Symbol, NextNode);
                }
                CurrentNode = NextNode;
            }
            if (CurrentNode.Data is not null)
                throw new InvalidOperationException("Невозможно добавить элемент в дерево, так как такой же элемент уже содержится в дереве");
            CurrentNode.Data = Element;
        }

        /// <summary>
        /// Найти все элементы, начинающиеся с указанного префикса
        /// </summary>
        public IEnumerable<T> Search(string Prefix)
        {
            if (Prefix.Length == 0)
                return GetAllElements();
            PrefixTrieNode<T> CurrentNode = RootNode;

            foreach (char Symbol in Prefix.ToLowerInvariant())
            {
                if (CurrentNode.Childs.TryGetValue(Symbol, out PrefixTrieNode<T>? NextNode))
                    CurrentNode = NextNode;
                else
                    return [];
            }

            List<T> Result = [];
            CollectAll(CurrentNode, Result);
            return Result;
        }

        /// <summary>
        /// Рекурсивный сбор всех элементов из узла и его дочерних узлов
        /// </summary>
        private static void CollectAll(PrefixTrieNode<T> SourceNode, List<T> FromCollect)
        {
            if (SourceNode.IsEndNode && SourceNode.Data is not null)
                FromCollect.Add(SourceNode.Data);

            foreach (var child in SourceNode.Childs.Values)
                CollectAll(child, FromCollect);
        }

        /// <summary>
        /// Получить все элементы дерева
        /// </summary>
        private List<T> GetAllElements()
        {
            List<T> results = [];
            CollectAll(RootNode, results);
            return results;
        }
    }
}
